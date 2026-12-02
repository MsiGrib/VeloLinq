using System.Collections;
using System.Reflection;
using VeloLinq.Extensions;
using VeloLinq.Structures.Parallel.Abstractions;

namespace VeloLinq.Parallel.Tests.OverloadCoverage;

public sealed class ParallelOperatorFamilyCoverageTests
{
    [Fact]
    public void EveryNet11ParallelEnumerableOperatorFamilyIsRepresented()
    {
        var systemOperatorNames = typeof(ParallelEnumerable)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Select(static method => method.Name)
            .ToHashSet(StringComparer.Ordinal);

        var veloOperatorNames = typeof(VeloParallelExtensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Concat(typeof(VeloParallel).GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Select(static method => method.Name)
            .ToHashSet(StringComparer.Ordinal);

        foreach (MethodInfo method in typeof(VeloParallelSequence<,,>).GetMethods(
                     BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            veloOperatorNames.Add(method.Name);
        }

        string[] missing = systemOperatorNames
            .Except(veloOperatorNames, StringComparer.Ordinal)
            .OrderBy(static name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.True(missing.Length == 0,
            $"VeloLinq is missing PLINQ operator families from System.Linq.ParallelEnumerable: {string.Join(", ", missing)}");
    }

    [Fact]
    public void EveryNet11ParallelEnumerableOverloadIsRepresented()
    {
        IEnumerable<IGrouping<string, MethodInfo>> sysMethods = typeof(ParallelEnumerable)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(static m => !m.IsSpecialName)
            .GroupBy(static m => m.Name);

        var veloMethods = typeof(VeloParallelExtensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(static m => !m.IsSpecialName)
            .Concat(typeof(VeloParallel).GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Concat(typeof(VeloParallelSequence<,,>).GetMethods(
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .GroupBy(static m => m.Name)
            .ToDictionary(static g => g.Key, static g => g.ToList());

        List<string> unmatched = [];

        foreach (IGrouping<string, MethodInfo> group in sysMethods)
        {
            string lookupName = group.Key;
            veloMethods.TryGetValue(lookupName, out List<MethodInfo>? vList);
            vList ??= [];

            if (lookupName == "AsParallel" && veloMethods.TryGetValue("AsVeloParallel", out List<MethodInfo>? vpList))
                vList = [.. vList, .. vpList];

            var vSigs = new HashSet<string>(StringComparer.Ordinal);
            foreach (MethodInfo vm in vList)
            {
                ParameterInfo[] ps = vm.GetParameters();
                bool isInstance = !vm.IsStatic;

                List<string> parts = [];
                if (isInstance)
                    parts.Add("PSEQ<T>");

                for (int i = 0; i < ps.Length; i++)
                    parts.Add(NormalizeType(ps[i].ParameterType, !isInstance && i == 0));

                vSigs.Add(string.Join(", ", parts));
            }

            foreach (MethodInfo sm in group)
            {
                // Non-generic ParallelQuery overloads (AsOrdered(ParallelQuery), Cast(ParallelQuery), OfType(ParallelQuery))
                // are covered via IEnumerable.AsVeloParallel() -> VeloParallelSequence<object?, ...>.
                if (sm.GetParameters().Length > 0 && sm.GetParameters()[0].ParameterType == typeof(ParallelQuery))
                    continue;

                ParameterInfo[] sps = sm.GetParameters();
                string sig = string.Join(", ", sps.Select(static (p, idx) => NormalizeType(p.ParameterType, idx == 0)));
                if (!vSigs.Contains(sig))
                    unmatched.Add($"{group.Key}({sig})");
            }
        }

        Assert.True(unmatched.Count == 0,
            $"Unmatched System.Linq.ParallelEnumerable overloads: {string.Join("; ", unmatched)}");
    }

    private static string NormalizeType(Type t, bool isFirstParam)
    {
        if (isFirstParam)
        {
            if (t.IsGenericType)
            {
                string def = t.GetGenericTypeDefinition().Name.Split('`')[0];
                if (def is "ParallelQuery" or "OrderedParallelQuery" or "VeloParallelSequence")
                {
                    Type arg = t.GetGenericArguments()[0];
                    return arg.IsGenericParameter ? "PSEQ<T>" : $"PSEQ<{NormalizeSimpleType(arg)}>";
                }

                if (def == "Partitioner")
                    return "Partitioner<T>";
            }

            if (t == typeof(IEnumerable))
                return "IEnum_NONGENERIC";
        }

        if (t.IsGenericParameter)
            return "TGEN";

        if (!t.IsGenericType)
            return t.Name;

        string name = t.GetGenericTypeDefinition().Name.Split('`')[0];
        if (name is "ParallelQuery" or "OrderedParallelQuery" or "VeloParallelSequence")
        {
            Type arg = t.GetGenericArguments()[0];
            return arg.IsGenericParameter ? "PSEQ<T>" : $"PSEQ<{NormalizeSimpleType(arg)}>";
        }

        if (name == "IEnumerable")
        {
            Type arg = t.GetGenericArguments()[0];
            return arg.IsGenericParameter ? "IEnum<T>" : $"IEnum<{NormalizeSimpleType(arg)}>";
        }

        if (name == "Func")
        {
            Type[] args = t.GetGenericArguments();
            return $"Func<{args.Length - 1}->{NormalizeSimpleType(args[^1])}>";
        }

        if (name == "Action")
            return $"Action<{t.GetGenericArguments().Length}>";

        if (name == "Nullable")
            return "Nullable<" + t.GetGenericArguments()[0].Name + ">";

        return name;
    }

    private static string NormalizeSimpleType(Type t)
    {
        if (t.IsGenericParameter)
            return "TGEN";
        if (!t.IsGenericType)
            return t.Name;
        if (t.GetGenericTypeDefinition() == typeof(Nullable<>))
            return "Nullable<" + t.GetGenericArguments()[0].Name + ">";
        return t.GetGenericTypeDefinition().Name.Split('`')[0];
    }
}
