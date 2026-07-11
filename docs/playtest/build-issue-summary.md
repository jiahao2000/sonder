# Godot C# Build Issue Summary

**Date**: 2026-07-11  
**Status**: ❌ Build Failing

## Problem

Godot编辑器在构建时持续尝试编译test目录的C#文件，导致构建失败。

## Root Cause

尽管采取了多种措施，Godot.NET.Sdk仍会自动发现并尝试编译test目录中的.cs文件：
- `.gdignore` 文件不影响C#编译过程
- `EnableDefaultCompileItems=false` + `<Compile Include="src/**/*.cs" />` 仍无法阻止
- `EmbedAllSources=false` 和 `SourceLinkCreate=false` 未生效

## Attempted Solutions

1. ✅ 创建 `test/.gdignore` - 无效（只影响Godot资源系统）
2. ✅ 修改 `Sonder.csproj` 排除test - 部分有效（源码排除成功，但仍尝试嵌入obj文件）
3. ✅ 删除 `test/obj` 和 `test/bin` - 临时有效（但Godot会重新生成）
4. ✅ 重命名test目录为test_backup - 会破坏git跟踪

## Current Error

```
error CS0579: "System.Reflection.AssemblyCompanyAttribute"特性重复
error CS0246: 未能找到类型或命名空间名"Xunit"
```

编译器仍在命令行中包含：
```
test/csharp/Sonder.Tests/ContentLibraryTests.cs
test/csharp/Sonder.Tests/obj/Debug/net8.0/Sonder.Tests.AssemblyInfo.cs
```

## Workaround Options

### Option A: 使用独立的测试项目（推荐）
将test目录移到项目外部，作为独立的.NET项目运行：
```bash
mv test ../sonder-tests
cd ../sonder-tests/csharp/Sonder.Tests
dotnet test
```

### Option B: 禁用C#，仅用GDScript测试
保留test/unit/的GDScript测试，删除test/csharp/

### Option C: 接受构建错误，使用旧DLL
如果之前构建成功过，`.godot/mono/temp/bin/Debug/Sonder.dll` 可能已存在。
编辑器可以使用旧DLL运行游戏（但无法应用新的C#更改）。

## Next Steps

1. 检查是否存在可用的Sonder.dll
2. 如果存在，尝试直接运行游戏（点击播放按钮）
3. 如果游戏能运行，先验证3D功能
4. 之后再决定是否需要重构测试项目结构
