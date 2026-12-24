using System.Reflection;
using System.Text.RegularExpressions;
using OBB.Core;
using OBB.Core.Modules.Video;

namespace OBB.Tests;

public sealed class CoreIndependenceTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [Fact]
    public void Core_types_do_not_reference_module_types()
    {
        var core = typeof(Subject).Assembly.GetTypes().Where(t => t.Namespace == "OBB.Core").ToList();

        Assert.Contains(typeof(Subject), core);
        Assert.Empty(core.SelectMany(type => ModuleReferences(type).Select(used => $"{type.Name} -> {used.Name}")));
    }

#pragma warning disable CS0649, CS0169 // поля нужны только отражению
    private sealed class LeaksThroughField
    {
        private List<CastRole[]>? _roles;
    }
#pragma warning restore CS0649, CS0169

    private sealed class LeaksThroughSignature
    {
        public static void Use(Dictionary<int, VideoPart?> parts) => parts.Clear();
    }

    private sealed class LeaksThroughConstraint<T> where T : CastRole;

    private sealed class LeaksThroughLocal
    {
        public static string Use()
        {
            object video = new VideoPart();
            var typed = (VideoPart)video;
            return $"{typed.Width}x{typed.Height}";
        }
    }

    [Theory]
    [InlineData(typeof(LeaksThroughField), typeof(CastRole))]
    [InlineData(typeof(LeaksThroughSignature), typeof(VideoPart))]
    [InlineData(typeof(LeaksThroughConstraint<>), typeof(CastRole))]
    [InlineData(typeof(LeaksThroughLocal), typeof(VideoPart))]
    public void Reference_checker_catches_violations(Type leaking, Type expected) =>
        Assert.Contains(expected, ModuleReferences(leaking));

    [Theory]
    [InlineData("OBB.Core")]
    [InlineData("OBB.DAL")]
    public void Core_sources_do_not_mention_modules(string project)
    {
        var folder = Path.Combine(RepositoryRoot(), project, "Core");
        var files = Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories);

        Assert.NotEmpty(files);
        Assert.DoesNotContain(files, f => Regex.IsMatch(File.ReadAllText(f), @"\bModules\."));
    }

    [Fact]
    public void Core_assembly_does_not_reference_EF_Core()
    {
        var references = typeof(Subject).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(references, a => a.Name!.StartsWith("Microsoft.EntityFrameworkCore"));
    }

    private static IEnumerable<Type> ModuleReferences(Type type)
    {
        var used = new List<Type?> { type.BaseType };
        used.AddRange(type.GetInterfaces());
        used.AddRange(type.GetGenericArguments().Where(a => a.IsGenericParameter)
            .SelectMany(a => a.GetGenericParameterConstraints()));
        used.AddRange(type.GetFields(Declared).Select(f => f.FieldType));
        used.AddRange(type.GetProperties(Declared).Select(p => p.PropertyType));

        foreach (var method in type.GetMethods(Declared).Cast<MethodBase>().Concat(type.GetConstructors(Declared)))
        {
            used.AddRange(method.GetParameters().Select(p => p.ParameterType));
            used.AddRange(method.GetMethodBody()?.LocalVariables.Select(v => v.LocalType) ?? []);
            if (method is MethodInfo info)
            {
                used.Add(info.ReturnType);
                used.AddRange(info.GetGenericArguments().Where(a => a.IsGenericParameter)
                    .SelectMany(a => a.GetGenericParameterConstraints()));
            }
        }

        return used.SelectMany(Unwrap)
            .Where(t => t.Namespace?.StartsWith("OBB.Core.Modules") == true)
            .Distinct();
    }

    private static IEnumerable<Type> Unwrap(Type? type)
    {
        if (type is null)
            return [];

        if (type.HasElementType)
            return Unwrap(type.GetElementType());

        return type.IsGenericType ? type.GetGenericArguments().SelectMany(Unwrap).Prepend(type) : [type];
    }

    private static string RepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "OBB.slnx")))
            folder = folder.Parent;

        return folder?.FullName ?? throw new InvalidOperationException("OBB.slnx not found.");
    }
}
