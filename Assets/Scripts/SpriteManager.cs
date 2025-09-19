using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Sprite Manager", fileName = "SpriteManager")]
public class SpriteManager : ScriptableObject
{
    public enum SpriteId
    {
        LoadVehicle,
        UnloadVehicle,
        ExtendedTab,
        ShortenedTab,
        ButtonFrame,
        WhiteBox,
    }

    [System.Serializable]
    public struct SpriteEntry
    {
        public SpriteId id;
        public Sprite sprite;
    }

    public SpriteEntry[] sprites;
    private Dictionary<SpriteId, Sprite> dict;

    public void Init()
    {
        if (dict != null) return;

        dict = new Dictionary<SpriteId, Sprite>();
        foreach (var entry in sprites)
        {
            dict[entry.id] = entry.sprite;
        }
    }

    public Sprite Get(SpriteId id)
    {
        Init();
        return dict.ContainsKey(id) ? dict[id] : null;
    }

    /// <summary>
    /// Zwraca Color na podstawie hexa (np. "#FFAA33" lub "#FFAA33CC")
    /// </summary>
    public Color Hex(string hex, Color fallback = default)
    {
        if (ColorUtility.TryParseHtmlString(hex, out var color))
        {
            return color;
        }
        return fallback == default ? Color.magenta : fallback;
        // jak hex jest z³y to da ró¿ (³atwo zauwa¿yæ b³¹d)
    }

    /// <summary>
    /// Zwraca Color z wartoœci HEX (0xRRGGBB).
    /// </summary>
    public Color FromRGB(uint hex, byte alpha = 255)
    {
        byte r = (byte)((hex >> 16) & 0xFF);
        byte g = (byte)((hex >> 8) & 0xFF);
        byte b = (byte)(hex & 0xFF);
        return new Color32(r, g, b, alpha);
    }
}
