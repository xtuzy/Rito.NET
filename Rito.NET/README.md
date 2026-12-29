# Rito.SkiaSharp 解决方案

`Rito.SkiaSharp` 是可直接被 MAUI / Avalonia / 控制台项目引用的核心封装库；`Rito.SmokeTest` 是直接引用它的测试程序。

## 运行测试

把编译好的 `rito_ffi.dll`（或 `librito_ffi.so` / `librito_ffi.dylib`）放到输出目录或系统库路径中，然后运行：

```bash
dotnet run --project Rito.SmokeTest -- "book.epub" "font.ttf" "rito_page_0.png"
```
