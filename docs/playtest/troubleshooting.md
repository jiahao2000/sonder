# 3D Game Launch Troubleshooting Guide

## Issue: Game doesn't launch when pressing F5 in Godot editor

### Step-by-step debugging process:

## 1. Verify Editor is Opening Correct Project

**Check the editor title bar**:
- Should say: `Godot Engine - /Users/marvinhjia/coding/sonder/.worktrees/3d-csharp-migration`
- If it shows a different path, close and reopen with:
  ```bash
  open /Applications/Godot_mono.app --args -e --path /Users/marvinhjia/coding/sonder/.worktrees/3d-csharp-migration
  ```

## 2. Build C# Solution in Editor

**In Godot editor top menu**:
1. Click `Project` → `Tools` → `C#` → `Build Solution`
2. Wait for build to complete (check bottom panel)
3. Should see "Build succeeded" message

## 3. Check for Errors in Output Panel

**Bottom of editor**:
1. Click the `Output` tab
2. Click the `Debugger` tab
3. Look for RED error messages
4. Common errors:
   - `Assemblies not found` → Need to rebuild
   - `Could not load assembly` → DLL path issue
   - C# script errors → Code compilation failed

## 4. Try Running Scene Directly

Instead of F5, try:
1. In FileSystem panel (left side), navigate to `scenes3d/main_3d.tscn`
2. Double-click to open it
3. Press **F6** (Run Current Scene) instead of F5

## 5. Verify Main Scene Setting

**In editor top menu**:
1. Click `Project` → `Project Settings`
2. Under `Application` → `Run` → find `Main Scene`
3. Should be: `res://scenes3d/main_3d.tscn`
4. If not, click the folder icon and select it

## 6. If You See Black Screen

This means the game launched but something is wrong:
- Check Output/Debugger for runtime errors
- Main3D._Ready() might be failing
- Camera or lighting might be missing

## 7. Nuclear Option: Regenerate C# Project

In terminal:
```bash
cd /Users/marvinhjia/coding/sonder/.worktrees/3d-csharp-migration
rm -rf .godot/mono
dotnet build Sonder.csproj
```

Then reopen editor and try again.

## 8. Enable Verbose Output

In editor:
1. `Editor` → `Editor Settings`
2. Search for "verbose"
3. Enable verbose stdout
4. Restart editor
5. Try running again - more detailed errors will appear

## What to Tell Me

Please tell me:
1. Which step you're at
2. What you see in the Output/Debugger tabs (copy exact error messages)
3. Does the editor show any red text anywhere?
4. What happens when you press F5 - nothing? Black window? Error dialog?

This will help me give you the exact fix you need.
