using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public static class UIFactory
{
    public static Text CreateText(Transform parent, string content, int fontSize, Color color,
        TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Text text = go.AddComponent<Text>();
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    public static Button CreateButton(Transform parent, string label, UnityAction onClick,
        Vector2 size, Color? bgColor = null)
    {
        GameObject go = new GameObject("Button", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;

        Image img = go.AddComponent<Image>();
        img.color = bgColor ?? new Color(0.2f, 0.6f, 0.2f, 1f);

        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        if (onClick != null)
            btn.onClick.AddListener(onClick);

        Text text = CreateText(go.transform, label, 28, Color.white);
        RectTransform textRt = text.GetComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;

        return btn;
    }

    public static InputField CreateInputField(Transform parent, string placeholder, Vector2 size)
    {
        GameObject go = new GameObject("InputField", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;

        Image bg = go.AddComponent<Image>();
        bg.color = Color.white;

        // Text area
        GameObject textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(go.transform, false);
        RectTransform textRt = textGo.GetComponent<RectTransform>();
        textRt.anchorMin = new Vector2(0.05f, 0f);
        textRt.anchorMax = new Vector2(0.95f, 1f);
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;
        Text inputText = textGo.AddComponent<Text>();
        inputText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        inputText.fontSize = 28;
        inputText.color = Color.black;
        inputText.supportRichText = false;
        inputText.alignment = TextAnchor.MiddleLeft;

        // Placeholder
        GameObject phGo = new GameObject("Placeholder", typeof(RectTransform));
        phGo.transform.SetParent(go.transform, false);
        RectTransform phRt = phGo.GetComponent<RectTransform>();
        phRt.anchorMin = new Vector2(0.05f, 0f);
        phRt.anchorMax = new Vector2(0.95f, 1f);
        phRt.offsetMin = Vector2.zero;
        phRt.offsetMax = Vector2.zero;
        Text phText = phGo.AddComponent<Text>();
        phText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        phText.fontSize = 28;
        phText.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);
        phText.fontStyle = FontStyle.Italic;
        phText.text = placeholder;
        phText.alignment = TextAnchor.MiddleLeft;

        InputField inputField = go.AddComponent<InputField>();
        inputField.textComponent = inputText;
        inputField.placeholder = phText;

        return inputField;
    }

    public static Image CreateImage(Transform parent, Color color, Vector2 size)
    {
        GameObject go = new GameObject("Image", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;

        Image img = go.AddComponent<Image>();
        img.color = color;
        return img;
    }

    public static RectTransform CreatePanel(Transform parent, Color color, Vector2? size = null)
    {
        GameObject go = new GameObject("Panel", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        if (size.HasValue)
            rt.sizeDelta = size.Value;

        Image img = go.AddComponent<Image>();
        img.color = color;
        return rt;
    }

    public static GridLayoutGroup CreateGrid(Transform parent, int cols, Vector2 cellSize,
        Vector2 spacing, Color? bgColor = null)
    {
        GameObject go = new GameObject("Grid", typeof(RectTransform));
        go.transform.SetParent(parent, false);

        if (bgColor.HasValue)
        {
            Image img = go.AddComponent<Image>();
            img.color = bgColor.Value;
        }

        GridLayoutGroup grid = go.AddComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = cols;
        grid.cellSize = cellSize;
        grid.spacing = spacing;
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.padding = new RectOffset(10, 10, 10, 10);

        ContentSizeFitter fitter = go.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        return grid;
    }
}
