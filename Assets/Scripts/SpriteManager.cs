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
    }

    [System.Serializable]
    public struct SpriteEntry
    {
        public SpriteId id;
        public Sprite sprite;
    }

    [SerializeField] private SpriteEntry[] sprites;
    private Dictionary<SpriteId, Sprite> dict;

    private static SpriteManager _instance;
    public static SpriteManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Resources.Load<SpriteManager>("SpriteManager"); 
                _instance.Init();
            }
            return _instance;
        }
    }

    private void Init()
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
        return dict.ContainsKey(id) ? dict[id] : null;
    }
}
