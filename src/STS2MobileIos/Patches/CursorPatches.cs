using Godot;

namespace STS2MobileIos.Patches;

// The iOS display server emulates pointer input but has no desktop cursor.
// Unsupported cursor calls otherwise generate a C# backtrace on each press/release.
public static class CursorPatches
{
    public static void SetCustomMouseCursor(Resource image, Input.CursorShape shape, Vector2? hotspot)
    {
        if (DisplayServer.HasFeature(DisplayServer.Feature.CustomCursorShape))
            Input.SetCustomMouseCursor(image, shape, hotspot);
    }

    public static void SetMouseMode(Input.MouseModeEnum mode)
    {
        if (DisplayServer.HasFeature(DisplayServer.Feature.Mouse))
            Input.MouseMode = mode;
    }
}
