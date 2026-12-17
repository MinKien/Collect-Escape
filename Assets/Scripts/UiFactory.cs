using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Builds UI at runtime so every scene looks the same without hand-made canvases.
public static class UiFactory
{
    static TMP_FontAsset font;

    public static TMP_FontAsset Font
    {
        get
        {
            if (font == null) font = Resources.Load<TMP_FontAsset>("UIFont");
            return font;
        }
    }

    public static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;
        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        go.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    public static Transform CreateCanvas(string name)
    {
        GameObject go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return go.transform;
    }

    public static RectTransform Place(GameObject go, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    public static GameObject CreateGroup(Transform parent, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        return go;
    }

    public static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        go.GetComponent<Image>().color = color;
        return go;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    public static TextMeshProUGUI CreateText(Transform parent, string name, string text, float size, TextAlignmentOptions align,
        Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 sizeDelta, bool bold = true)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Place(go, anchor, pivot, pos, sizeDelta);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        if (Font != null) t.font = Font;
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }

    public static TextMeshProUGUI CreateLabel(Transform parent, string name, string key, float size, TextAlignmentOptions align,
        Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 sizeDelta, bool bold = true)
    {
        TextMeshProUGUI t = CreateText(parent, name, Loc.T(key), size, align, anchor, pivot, pos, sizeDelta, bold);
        LocalizedLabel l = t.gameObject.AddComponent<LocalizedLabel>();
        l.key = key;
        l.text = t;
        return t;
    }

    // key = localized label; if key is empty, fixedText is shown as is.
    public static Button CreateButton(Transform parent, string name, string key, string fixedText, Vector2 pos, Vector2 size,
        UnityAction onClick, float fontSize = 40f)
    {
        Vector2 c = new Vector2(0.5f, 0.5f);
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        Place(go, c, c, pos, size);
        Image img = go.GetComponent<Image>();
        img.color = Color.white;
        Button b = go.GetComponent<Button>();
        b.targetGraphic = img;
        SetButtonColor(b, new Color(0.2f, 0.22f, 0.3f, 1f));
        if (onClick != null) b.onClick.AddListener(onClick);

        GameObject labelGo = new GameObject("Label", typeof(RectTransform));
        labelGo.transform.SetParent(go.transform, false);
        Stretch(labelGo.GetComponent<RectTransform>());
        TextMeshProUGUI t = labelGo.AddComponent<TextMeshProUGUI>();
        if (Font != null) t.font = Font;
        t.fontSize = fontSize;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.raycastTarget = false;
        if (!string.IsNullOrEmpty(key))
        {
            t.text = Loc.T(key);
            LocalizedLabel l = labelGo.AddComponent<LocalizedLabel>();
            l.key = key;
            l.text = t;
        }
        else
        {
            t.text = fixedText;
        }
        return b;
    }

    public static void SetButtonColor(Button b, Color normal)
    {
        ColorBlock cb = b.colors;
        cb.normalColor = normal;
        cb.highlightedColor = Color.Lerp(normal, Color.white, 0.25f);
        cb.pressedColor = normal * 0.7f;
        cb.selectedColor = normal;
        cb.disabledColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.08f;
        b.colors = cb;
    }

    public static Slider CreateSlider(Transform parent, string name, Vector2 pos, Vector2 size, float value, UnityAction<float> onChanged)
    {
        Vector2 c = new Vector2(0.5f, 0.5f);
        GameObject root = new GameObject(name, typeof(RectTransform), typeof(Slider));
        root.transform.SetParent(parent, false);
        Place(root, c, c, pos, size);

        GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(root.transform, false);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0f, 0.25f); bgRt.anchorMax = new Vector2(1f, 0.75f);
        bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;
        bg.GetComponent<Image>().color = new Color(0.18f, 0.2f, 0.26f, 1f);

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(root.transform, false);
        RectTransform faRt = fillArea.GetComponent<RectTransform>();
        faRt.anchorMin = new Vector2(0f, 0.25f); faRt.anchorMax = new Vector2(1f, 0.75f);
        faRt.offsetMin = new Vector2(5f, 0f); faRt.offsetMax = new Vector2(-15f, 0f);

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(fillArea.transform, false);
        fill.GetComponent<Image>().color = new Color(1f, 0.8f, 0.2f, 1f);
        fill.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 0f);

        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(root.transform, false);
        RectTransform haRt = handleArea.GetComponent<RectTransform>();
        Stretch(haRt);
        haRt.offsetMin = new Vector2(10f, 0f); haRt.offsetMax = new Vector2(-10f, 0f);

        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(handleArea.transform, false);
        Image handleImg = handle.GetComponent<Image>();
        handleImg.color = Color.white;
        handle.GetComponent<RectTransform>().sizeDelta = new Vector2(26f, 0f);

        Slider s = root.GetComponent<Slider>();
        s.fillRect = fill.GetComponent<RectTransform>();
        s.handleRect = handle.GetComponent<RectTransform>();
        s.targetGraphic = handleImg;
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = 0f; s.maxValue = 1f;
        s.value = value;
        if (onChanged != null) s.onValueChanged.AddListener(onChanged);
        return s;
    }

    public static void CreateCrosshair(Transform parent)
    {
        Vector2 c = new Vector2(0.5f, 0.5f);
        GameObject go = new GameObject("Crosshair", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Place(go, c, c, Vector2.zero, new Vector2(6f, 6f));
        Image img = go.GetComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0.6f);
        img.raycastTarget = false;
    }
}
