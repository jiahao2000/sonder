#!/bin/bash
# Sonder 3D Playtest Launcher

PROJECT_PATH="/Users/marvinhjia/coding/sonder/.worktrees/3d-csharp-migration"

echo "🎮 Sonder 3D Playtest Launcher"
echo "================================"
echo ""
echo "Project: $PROJECT_PATH"
echo "Scene: res://scenes3d/main_3d.tscn"
echo ""

# Build C# project first
echo "📦 Building C# project..."
cd "$PROJECT_PATH"
dotnet build Sonder.csproj

if [ $? -ne 0 ]; then
    echo "❌ Build failed! Please fix build errors first."
    exit 1
fi

echo "✅ Build successful!"
echo ""
echo "🚀 Launching Godot Editor..."
echo ""
echo "Instructions:"
echo "1. Wait for editor to load"
echo "2. Press F5 or click the 'Run' button"
echo "3. The 3D scene will start"
echo ""
echo "Controls:"
echo "  WASD / Arrow Keys - Move"
echo "  Shift - Run"
echo "  E / Enter - Interact with strangers"
echo ""

open /Applications/Godot_mono.app --args -e --path "$PROJECT_PATH"

echo "✨ Editor launched! Close this window or press Ctrl+C"
