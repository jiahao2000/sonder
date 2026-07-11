# Fix: "Assemblies not found" Error

## Problem

When running `godot res://scenes3d/*.tscn` from command line, you get:
```
ERROR: .NET: Assemblies not found
   at: initialize (modules/mono/mono_gd/gd_mono.cpp:650)
```

## Root Cause

Godot requires C# metadata to be generated through the editor before running scenes from command line. The DLL exists, but Godot doesn't know how to find it.

## Solution

### Quick Fix (Recommended)

**Always run 3D scenes through the Godot editor, not command line:**

1. Open Godot editor:
   ```bash
   open /Applications/Godot_mono.app --args -e --path /Users/marvinhjia/coding/sonder/.worktrees/3d-csharp-migration
   ```

2. In editor top menu: `Project` → `Tools` → `C#` → `Build Solution`

3. Click the **▶️ Play Project** button (or **Fn+F5**)

### Why Command Line Fails

The `godot` CLI command doesn't automatically regenerate C# metadata. It expects the editor to have already done this. This is a limitation of Godot's .NET integration.

### Workaround for CLI Testing

If you must use command line:

1. First open in editor once: let it generate metadata
2. Build in editor: `Project` → `Tools` → `C#` → `Build Solution`  
3. Close editor
4. Then CLI will work: `godot res://scenes3d/test_simple.tscn`

But this is fragile - any code change requires reopening the editor to rebuild.

## Best Practice

**For this project: Always use the editor to run 3D scenes.**

Use the `playtest.sh` script which opens the editor:
```bash
./playtest.sh
```

Then press the play button in the editor.

## References

- Godot Issue: https://github.com/godotengine/godot/issues/73939
- This is expected behavior for Godot .NET projects
