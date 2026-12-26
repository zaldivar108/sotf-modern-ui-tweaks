using Minimap;
using UnityEngine;
using UnityEngine.UI;

namespace ModernUiTweaks;

/// <summary>The game's map as a picture behind one of Modern UI's map views.</summary>
internal sealed class MapLayer
{
    // The picture covers the whole world: 4000 m a side, centred on 0,0, north up.
    private const float WorldMetres = 4000f;

    // Background colour of the GPS tracker's screen, which is also the sea colour in the picture.
    private static readonly Color Sea = new(0.6235f, 0.7294f, 0.8431f, 1f);

    private readonly GameObject _root;
    private readonly RawImage _map;
    private readonly RawImage _fog;

    public MapLayer(Transform parent)
    {
        RawImage sea = Picture("GameMap", parent, Sea);
        Stretch(sea.rectTransform);
        sea.transform.SetSiblingIndex(0);
        _root = sea.gameObject;
        _map = Picture("Cartography", sea.transform, Color.white);
        _fog = Picture("Fog", _map.transform, Color.white);
        Stretch(_fog.rectTransform);
        _root.SetActive(false);
    }

    public void Hide()
    {
        if (_root != null)
        {
            _root.SetActive(false);
        }
    }

    public void Show(Vector2 centre, float yaw, float unitsPerMetre)
    {
        if (_root == null)
        {
            return;
        }

        _root.SetActive(true);
        _map.texture = Cartography.Texture;
        RectTransform map = _map.rectTransform;
        (float x, float y) = TweakLogic.MapOffset(centre.x, centre.y, yaw, unitsPerMetre);
        map.sizeDelta = Vector2.one * (WorldMetres * unitsPerMetre);
        map.anchoredPosition = new Vector2(x, y);
        map.localEulerAngles = new Vector3(0f, 0f, yaw);

        bool foggy = !Fog.Off && FogPicture.Texture != null;
        _fog.gameObject.SetActive(foggy);
        if (foggy)
        {
            _fog.texture = FogPicture.Texture;
        }
    }

    private static RawImage Picture(string name, Transform parent, Color color)
    {
        var picture = new GameObject(name).AddComponent<RawImage>();
        picture.transform.SetParent(parent, false);
        picture.raycastTarget = false;
        picture.color = color;
        return picture;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
