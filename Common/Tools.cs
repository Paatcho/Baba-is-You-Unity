using System.Collections.Generic;
using UnityEngine;

public static class Tools
{
    private const float PixelsPerUnit = 24f;
    
    public static readonly Dictionary<Vector2Int, int> DirectionDict = new()
    {
        { Vector2Int.up, 1 },
        { Vector2Int.down, 3 },
        { Vector2Int.left, 2 },
        { Vector2Int.right, 0 }
    };
    
    public static int PosMod(int n, int mod)
    {
        return (n % mod + mod) % mod;
    }

    // Returns a Vector2 equivalent to its size in pixel.
    public static Vector2 Pixel2ToVector2(int pixelX, int pixelY)
    {
        return new Vector2(pixelX , pixelY) / PixelsPerUnit;
    }

    public static int DirectionToIndex(Vector2Int direction)
    {
        return DirectionDict.GetValueOrDefault(direction, -1);
    }

    public static Vector2Int IndexToDirection(int index)
    {
        foreach (var keyValuePair in DirectionDict)
        {
            if (keyValuePair.Value == index)
            {
                return keyValuePair.Key;
            }
        }
        
        return Vector2Int.zero;
    }
    
    public static void DrawDebugBounds(RectInt bounds)
    {
        DrawDebugLine(bounds.min, new Vector2(bounds.xMax, bounds.yMin));
        DrawDebugLine(bounds.min, new Vector2(bounds.xMin, bounds.yMax));
        DrawDebugLine(bounds.max, new Vector2(bounds.xMax, bounds.yMin));
        DrawDebugLine(bounds.max, new Vector2(bounds.xMin, bounds.yMax));
    }

    private static void DrawDebugLine(Vector2 start, Vector2 end)
    {
        Debug.DrawLine(start - Vector2.one * 0.5f, end - Vector2.one * 0.5f, Color.green, 2f);
    }
}