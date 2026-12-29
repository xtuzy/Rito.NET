## rito编译的二进制文件
到[Rito](https://github.com/xtuzy/Rito/actions)下载

## 生成绑定代码
- 安装ClangSharpPInvokeGenerator
```
dotnet tool install ClangSharpPInvokeGenerator
```
- 安装LLVM
- 在PowerShell里运行ClangSharpPInvokeGenerator生成函数绑定
```
ClangSharpPInvokeGenerator --file rito_ffi.h --output RitoFfi.g.cs --namespace Rito.Bindings --method-class-name RitoFfi --library-path rito_ffi --config codegen=compatible --generate file-scoped-namespaces --generate funcs-with-body=false --include-directory "C:\Program Files\LLVM\lib\clang\21\include"
```
- 运行sync_rito_bindings_extras.py生成常量和注释
- 使用AI生成RitoFfi.g.cs对应的RitoFfi.Browser.cs
