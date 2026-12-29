using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Rito.Bindings;

/// <summary>
/// 配合 ClangSharpPInvokeGenerator 自动生成的 RitoFfi.g.cs 使用：
/// 不修改自动生成文件，统一处理跨平台原生库解析（含 iOS/MacCatalyst 静态链接 __Internal）。
/// </summary>
public static partial class RitoFfi
{
    private const string NativeLibName = "rito_ffi";

    [ModuleInitializer]
    internal static void InitializeResolver()
    {
        if (OperatingSystem.IsIOS() || OperatingSystem.IsMacCatalyst())
        {
            NativeLibrary.SetDllImportResolver(typeof(RitoFfi).Assembly, ResolveLibrary);
        }
    }

    private static IntPtr ResolveLibrary(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (!string.Equals(libraryName, NativeLibName, StringComparison.Ordinal))
            return IntPtr.Zero;

        if (OperatingSystem.IsIOS() || OperatingSystem.IsMacCatalyst())
        {
            // iOS / MacCatalyst 静态链接 RitoFfi.xcframework 时，从主程序符号表解析
            if (NativeLibrary.TryLoad("__Internal", out var internalHandle))
                return internalHandle;
        }

        // 优先走默认搜索路径（NuGet runtimes/{rid}/native 自动复制目录）
        if (NativeLibrary.TryLoad(libraryName, assembly, searchPath, out var defaultHandle))
            return defaultHandle;

        return IntPtr.Zero;
    }
}