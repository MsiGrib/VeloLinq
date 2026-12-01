using System.Collections;
using System.Reflection;
using VeloLinq.Extensions;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Tests.OverloadCoverage;

/// <summary>
/// Guards operator-family and overload-signature coverage against the target framework's Enumerable API.
/// </summary>
public sealed class EnumerableOperatorFamilyCoverageTests
{
    [Fact]
    public void EveryNet11EnumerableOperatorFamilyIsRepresented()
    {
        var systemOperatorNames = typeof(Enumerable)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Select(static method => method.Name)
            .ToHashSet(StringComparer.Ordinal);

        var veloOperatorNames = typeof(VeloExtensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Select(static method => method.Name)
            .ToHashSet(StringComparer.Ordinal);

        foreach (MethodInfo method in typeof(VeloSequence<,,>).GetMethods(
                     BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            veloOperatorNames.Add(method.Name);
        }

        string[] missing = systemOperatorNames
            .Except(veloOperatorNames, StringComparer.Ordinal)
            .OrderBy(static name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.True(missing.Length == 0,
            $"VeloLinq is missing LINQ operator families from System.Linq.Enumerable: {string.Join(", ", missing)}");
    }

    [Fact]
    public void EveryNet11EnumerableOverloadIsRepresented()
    {
        IEnumerable<IGrouping<string, MethodInfo>> sysMethods = typeof(Enumerable)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(static m => !m.IsSpecialName)
            .GroupBy(static m => m.Name);

        var veloMethods = typeof(VeloExtensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(static m => !m.IsSpecialName)
            .Concat(typeof(VeloSequence<,,>).GetMethods(
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .GroupBy(static m => m.Name)
            .ToDictionary(static g => g.Key, static g => g.ToList());

        List<string> unmatched = [];

        foreach (IGrouping<string, MethodInfo> group in sysMethods)
        {
            veloMethods.TryGetValue(group.Key, out List<MethodInfo>? vList);
            vList ??= [];

            var vNonSpan = vList.Where(static m =>
            {
                ParameterInfo[] ps = m.GetParameters();
                return ps.Length == 0 || !ps[0].ParameterType.Name.StartsWith("VeloSpanSequence");
            }).ToList();

            var vSigs = new HashSet<string>(StringComparer.Ordinal);
            foreach (MethodInfo? vm in vNonSpan)
            {
                ParameterInfo[] ps = vm.GetParameters();
                int minArity = ps.Count(static p => !p.IsOptional);
                bool isInstance = !vm.IsStatic;

                for (int a = minArity; a <= ps.Length; a++)
                {
                    List<string> parts = [];
                    if (isInstance)
                        parts.Add("SEQ<T>");

                    for (int i = 0; i < a; i++)
                        parts.Add(NormalizeType(ps[i].ParameterType, !isInstance && i == 0));

                    vSigs.Add(string.Join(", ", parts));
                }
            }

            foreach (MethodInfo? sm in group)
            {
                if (IsGenericNumericSubsumed(sm, vNonSpan))
                    continue;

                if ((group.Key is "Min" or "Max") && sm.ToString()!.Contains("Nullable"))
                    continue;

                if (group.Key == "Reverse" && sm.GetParameters()[0].ParameterType.IsArray)
                    continue;

                if (group.Key is "Cast" or "OfType"
                    && sm.GetParameters()[0].ParameterType == typeof(IEnumerable))
                {
                    // Covered via IEnumerable.AsVelo().Cast<TResult>() / OfType<TResult>()
                    continue;
                }

                ParameterInfo[] sps = sm.GetParameters();
                string sig = string.Join(", ", sps.Select(static (p, idx) => NormalizeType(p.ParameterType, idx == 0)));
                if (!vSigs.Contains(sig))
                    unmatched.Add($"{group.Key}({sig})");
            }
        }

        Assert.True(unmatched.Count == 0,
            $"Unmatched System.Linq.Enumerable overloads: {string.Join("; ", unmatched)}");
    }

    [Fact]
    public void NonGenericEnumerable_AsVelo_SupportsCastAndOfType()
    {
        ArrayList list = [1, "two", 3, "four"];

        Assert.Equal([1, 3], list.AsVelo().OfType<int>().ToArray());
        Assert.Equal(["two", "four"], list.AsVelo().OfType<string>().ToArray());

        ArrayList ints = [10, 20, 30];
        Assert.Equal([10, 20, 30], ints.AsVelo().Cast<int>().ToArray());
        Assert.Equal(3, ints.AsVelo().Count());
    }

    private static string NormalizeType(Type t, bool isFirstParam)
    {
        if (isFirstParam)
        {
            if (t.IsGenericType)
            {
                string def = t.GetGenericTypeDefinition().Name.Split('`')[0];
                if (def is "IEnumerable" or "IOrderedEnumerable" or "VeloSequence")
                {
                    Type arg = t.GetGenericArguments()[0];
                    if (arg.IsGenericType && arg.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
                        return "SEQ<KVP>";
                    if (arg.IsGenericType && arg.GetGenericTypeDefinition() == typeof(ValueTuple<,>))
                        return "SEQ<VT2>";
                    return arg.IsGenericParameter ? "SEQ<T>" : $"SEQ<{arg.Name}>";
                }
            }

            if (t == typeof(IEnumerable))
                return "SEQ_NONGENERIC";
            if (t.IsArray)
                return "ARRAY<T>";
        }

        if (t.IsByRef)
            return "out " + NormalizeType(t.GetElementType()!, false);
        if (t.IsGenericParameter)
            return "TGEN";
        if (!t.IsGenericType)
            return t.Name;

        string name = t.GetGenericTypeDefinition().Name.Split('`')[0];
        if (name == "VeloSequence")
        {
            Type arg = t.GetGenericArguments()[0];
            return arg.IsGenericParameter ? "SEQ<T>" : $"SEQ<{arg.Name}>";
        }

        if (name == "IEnumerable")
        {
            Type arg = t.GetGenericArguments()[0];
            return arg.IsGenericParameter ? "IEnum<T>" : $"IEnum<{arg.Name}>";
        }

        if (name == "Func")
        {
            Type[] args = t.GetGenericArguments();
            return $"Func<{args.Length - 1}->{NormalizeType(args[^1], false)}>";
        }

        if (name == "Nullable")
            return "Nullable<" + t.GetGenericArguments()[0].Name + ">";

        return name;
    }

    private static bool IsNumericConcrete(Type t)
    {
        if (t == typeof(int) || t == typeof(long) || t == typeof(float) || t == typeof(double) || t == typeof(decimal))
            return true;
        Type? u = Nullable.GetUnderlyingType(t);
        return u != null && IsNumericConcrete(u);
    }

    private static bool IsGenericNumericSubsumed(MethodInfo sm, List<MethodInfo> vList)
    {
        ParameterInfo[] sps = sm.GetParameters();
        if (sps.Length == 1 && sps[0].ParameterType.IsGenericType)
        {
            Type elem = sps[0].ParameterType.GetGenericArguments()[0];
            if (IsNumericConcrete(elem) && Nullable.GetUnderlyingType(elem) == null)
            {
                return vList.Any(static v => v.GetParameters().Length == 1
                    && v.GetGenericArguments().Any(static ga => ga.Name == "T"));
            }
        }

        if (sps.Length == 2 && sps[1].ParameterType.IsGenericType && sps[1].ParameterType.Name.StartsWith("Func`2"))
        {
            Type ret = sps[1].ParameterType.GetGenericArguments()[1];
            if (IsNumericConcrete(ret) && Nullable.GetUnderlyingType(ret) == null)
            {
                return vList.Any(static v => v.GetParameters().Length == 2
                    && v.GetParameters()[1].ParameterType.Name.StartsWith("Func`2")
                    && v.GetParameters()[1].ParameterType.GetGenericArguments()[1].IsGenericParameter);
            }
        }

        return false;
    }
}
