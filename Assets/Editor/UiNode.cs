using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal static class UiNode
{
    public const float LabelLineHeight = 1.6f;
    public const float BackdropAlpha = 0.25f;
    public const float BackdropInset = 6f;
    public const float LineWidth = 4f;

    private static readonly Vector2 CenterAnchor = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 CenterPivot = new Vector2(0.5f, 0.5f);
    private static readonly Color BackdropColor = new Color(0f, 0f, 0f, BackdropAlpha);

    private static TMP_FontAsset _font;

    public static void UseFont(TMP_FontAsset font)
    {
        _font = font;
    }

    public static GameObject CreatePlain(string name, Transform parent)
    {
        GameObject plain = new GameObject(name, typeof(RectTransform));
        plain.transform.SetParent(parent, false);
        return plain;
    }

    public static GameObject CreateArea(GameObject parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject area = CreatePlain(name, parent.transform);
        SetRect(area, anchor, anchor, position, size);
        return area;
    }

    public static GameObject CreateImage(GameObject parent, string name, Sprite sprite, Color color, Image.Type type)
    {
        GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent.transform, false);

        Image image = imageObject.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.type = type;
        image.raycastTarget = false;
        return imageObject;
    }

    public static GameObject CreatePanel(GameObject parent, string name, Sprite sprite, bool raycast)
    {
        GameObject panel = CreateImage(parent, name, sprite, Color.white, Image.Type.Sliced);
        panel.GetComponent<Image>().raycastTarget = raycast;
        return panel;
    }

    public static GameObject CreateSolidPanel(GameObject parent, string name, Color color, bool raycast)
    {
        GameObject panel = CreateImage(parent, name, null, color, Image.Type.Simple);
        panel.GetComponent<Image>().raycastTarget = raycast;
        return panel;
    }

    public static GameObject CreateBackdrop(GameObject target, float inset)
    {
        GameObject backdrop = CreateImage(target, "Backdrop", null, BackdropColor, Image.Type.Simple);
        Stretch(backdrop, -inset, -inset);
        backdrop.transform.SetAsFirstSibling();
        return backdrop;
    }

    public static GameObject CreateIcon(GameObject parent, string name, Sprite sprite, float size, Vector2 anchor, Vector2 position)
    {
        GameObject icon = CreateImage(parent, name, sprite, sprite == null ? Color.clear : Color.white, Image.Type.Simple);
        icon.GetComponent<Image>().preserveAspect = true;
        SetRect(icon, anchor, anchor, position, new Vector2(size, size));
        return icon;
    }

    public static GameObject CreateLabel(GameObject parent, string name, string text, float fontSize, Vector2 size, Vector2 position)
    {
        return CreateLabel(parent, name, text, fontSize, size, position, CenterAnchor, CenterAnchor);
    }

    public static GameObject CreateLabel(GameObject parent, string name, string text, float fontSize, Vector2 size,
        Vector2 position, Vector2 anchor, Vector2 pivot)
    {
        GameObject labelObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(parent.transform, false);

        TextMeshProUGUI textComponent = labelObject.GetComponent<TextMeshProUGUI>();
        textComponent.font = _font;
        textComponent.text = text;
        textComponent.fontSize = fontSize;
        textComponent.enableAutoSizing = false;
        textComponent.enableWordWrapping = true;
        textComponent.alignment = TextAlignmentOptions.Center;
        textComponent.color = Color.white;
        textComponent.raycastTarget = false;

        SetRect(labelObject, anchor, pivot, position, size);
        CreateBackdrop(labelObject, BackdropInset);
        return labelObject;
    }

    public static GameObject CreateButton(GameObject parent, string name, Sprite sprite, Vector2 size, Vector2 anchor,
        Vector2 position, Vector2 pivot)
    {
        GameObject button = CreateImage(parent, name, sprite, Color.white, Image.Type.Sliced);
        button.GetComponent<Image>().raycastTarget = true;
        SetRect(button, anchor, pivot, position, size);

        Button component = button.AddComponent<Button>();
        component.targetGraphic = button.GetComponent<Image>();
        component.transition = Selectable.Transition.ColorTint;
        return button;
    }

    public static GameObject CreateTextButton(GameObject parent, string name, string text, Sprite icon, float fontSize,
        Vector2 size, Vector2 anchor, Vector2 position)
    {
        GameObject button = CreateButton(parent, name, LoadButtonSprite(), size, anchor, position, anchor);
        CreateIcon(button, "Icon", icon, size.y * 0.6f, new Vector2(0f, 0.5f), new Vector2(size.y * 0.2f, 0f));
        CreateLabel(button, "Label", text, fontSize, new Vector2(size.x * 0.65f, size.y * 0.8f),
            new Vector2(size.y * 0.3f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
        return button;
    }

    public static GameObject CreateResourceSlot(GameObject parent, string name, Sprite icon, float width, float height)
    {
        GameObject slot = CreatePlain(name, parent.transform);
        SetRect(slot, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(width, height));
        CreateBackdrop(slot, BackdropInset);
        CreateIcon(slot, "Icon", icon, height * 0.8f, new Vector2(0f, 0.5f), new Vector2(height * 0.1f, 0f));
        CreateLabel(slot, "Value", "0", height * 0.6f, new Vector2(width - height, height * 0.8f),
            new Vector2(height * 0.1f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
        return slot;
    }

    public static GameObject CreateLine(GameObject parent, string name, float width, float thickness, Vector2 anchor, Vector2 position)
    {
        GameObject line = CreateSolidPanel(parent, name, Color.white, false);
        SetRect(line, anchor, anchor, position, new Vector2(width, thickness));
        return line;
    }

    public static void SetRect(GameObject target, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        RectTransform rect = target.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    public static void SetAnchored(GameObject target, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector4 offsets)
    {
        RectTransform rect = target.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = new Vector2(offsets.x, offsets.y);
        rect.sizeDelta = new Vector2(offsets.z, offsets.w);
    }

    public static void Stretch(GameObject target, float horizontalInset, float verticalInset)
    {
        SetAnchored(target, Vector2.zero, Vector2.one, CenterPivot, new Vector4(0f, 0f, -horizontalInset, -verticalInset));
    }

    public static void Stretch(GameObject target, float inset)
    {
        Stretch(target, inset, inset);
    }

    public static void Stretch(GameObject target)
    {
        Stretch(target, 0f, 0f);
    }

    public static void SetField(Object component, string fieldName, Object value)
    {
        FieldInfo field = component.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

        if (field == null)
            throw new System.InvalidOperationException("UiNode: у " + component.GetType().Name + " нет поля " + fieldName);

        field.SetValue(component, value);
    }

    public static void SetField(Object component, string fieldName, Object[] values)
    {
        FieldInfo field = component.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

        if (field == null)
            throw new System.InvalidOperationException("UiNode: у " + component.GetType().Name + " нет поля " + fieldName);

        field.SetValue(component, values);
    }

    public static T EnsureComponent<T>(GameObject target) where T : Component
    {
        T component = target.GetComponent<T>();

        if (component == null)
            component = target.AddComponent<T>();

        return component;
    }

    private static Sprite LoadButtonSprite()
    {
        return UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/Long Square Back.png");
    }
}
