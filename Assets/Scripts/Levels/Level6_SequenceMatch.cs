using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Level6_SequenceMatch : LevelBase
{
    private enum Shape { Circle, Square, Triangle }

    private Shape[] targetSequence;
    private List<Shape> playerSequence = new List<Shape>();
    private Text[] sequenceDisplay;
    private Image feedbackImage;
    private Text feedbackText;
    private int attempts = 0;

    private readonly Color circleColor = new Color(0.9f, 0.3f, 0.3f);
    private readonly Color squareColor = new Color(0.3f, 0.5f, 0.9f);
    private readonly Color triangleColor = new Color(0.3f, 0.8f, 0.3f);

    private readonly string[] shapeSymbols = new string[] { "\u25CF", "\u25A0", "\u25B2" };
    private readonly string[] shapeNames = new string[] { "\u0414\u0443\u0433\u0443\u0439", "\u0414\u04E9\u0440\u0432\u04E9\u043B\u0436\u0438\u043D", "\u0413\u0443\u0440\u0432\u0430\u043B\u0436\u0438\u043D" };

    public override void Setup()
    {
        SetInstruction("Ji: \u0414\u0430\u0440\u0430\u0430\u043B\u043B\u044B\u0433 \u0434\u0430\u0432\u0442\u0430\u0430\u0440\u0430\u0439!");
        attempts = 0;

        // Generate target sequence
        targetSequence = new Shape[]
        {
            Shape.Circle, Shape.Square, Shape.Triangle, Shape.Circle
        };

        // Title
        Text title = UIFactory.CreateText(contentArea, "\u0414\u0430\u0440\u0430\u0430\u043B\u0430\u043B \u0442\u0430\u0430\u0440\u0443\u0443\u043B\u0430\u0445",
            34, new Color(0.1f, 0.3f, 0.1f));
        RectTransform titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.1f, 0.88f);
        titleRt.anchorMax = new Vector2(0.9f, 0.98f);
        titleRt.offsetMin = Vector2.zero;
        titleRt.offsetMax = Vector2.zero;

        // Target sequence label
        Text seqLabel = UIFactory.CreateText(contentArea, "\u0414\u0430\u0440\u0430\u0430\u043B\u0430\u043B:",
            26, new Color(0.3f, 0.3f, 0.3f));
        RectTransform slRt = seqLabel.GetComponent<RectTransform>();
        slRt.anchorMin = new Vector2(0.1f, 0.76f);
        slRt.anchorMax = new Vector2(0.3f, 0.86f);
        slRt.offsetMin = Vector2.zero;
        slRt.offsetMax = Vector2.zero;

        // Display target sequence
        HorizontalLayoutGroup seqRow = new GameObject("SequenceRow", typeof(RectTransform)).AddComponent<HorizontalLayoutGroup>();
        seqRow.transform.SetParent(contentArea, false);
        RectTransform srRt = seqRow.GetComponent<RectTransform>();
        srRt.anchorMin = new Vector2(0.3f, 0.76f);
        srRt.anchorMax = new Vector2(0.9f, 0.86f);
        srRt.offsetMin = Vector2.zero;
        srRt.offsetMax = Vector2.zero;
        seqRow.spacing = 15f;
        seqRow.childAlignment = TextAnchor.MiddleLeft;
        seqRow.childControlWidth = false;
        seqRow.childControlHeight = false;

        sequenceDisplay = new Text[targetSequence.Length];
        for (int i = 0; i < targetSequence.Length; i++)
        {
            int shapeIndex = (int)targetSequence[i];
            Image bg = UIFactory.CreateImage(seqRow.transform, GetShapeColor(targetSequence[i]),
                new Vector2(70f, 70f));
            Text sym = UIFactory.CreateText(bg.transform, shapeSymbols[shapeIndex], 40, Color.white);
            RectTransform symRt = sym.GetComponent<RectTransform>();
            symRt.anchorMin = Vector2.zero;
            symRt.anchorMax = Vector2.one;
            symRt.offsetMin = Vector2.zero;
            symRt.offsetMax = Vector2.zero;
            sequenceDisplay[i] = sym;
        }

        // Arrow indicators between sequence items
        Text arrow1 = UIFactory.CreateText(seqRow.transform, "\u2192", 30, Color.gray);
        arrow1.GetComponent<RectTransform>().sizeDelta = new Vector2(30f, 70f);

        // Shape buttons
        Text btnLabel = UIFactory.CreateText(contentArea, "\u0414\u04AF\u0440\u0441\u04AF\u04AF\u0434\u0438\u0439\u0433 \u0434\u0430\u0440\u043D\u0430 \u0443\u0443:",
            26, new Color(0.3f, 0.3f, 0.3f));
        RectTransform blRt = btnLabel.GetComponent<RectTransform>();
        blRt.anchorMin = new Vector2(0.1f, 0.52f);
        blRt.anchorMax = new Vector2(0.9f, 0.6f);
        blRt.offsetMin = Vector2.zero;
        blRt.offsetMax = Vector2.zero;

        HorizontalLayoutGroup btnRow = new GameObject("ButtonRow", typeof(RectTransform)).AddComponent<HorizontalLayoutGroup>();
        btnRow.transform.SetParent(contentArea, false);
        RectTransform brRt = btnRow.GetComponent<RectTransform>();
        brRt.anchorMin = new Vector2(0.15f, 0.3f);
        brRt.anchorMax = new Vector2(0.85f, 0.52f);
        brRt.offsetMin = Vector2.zero;
        brRt.offsetMax = Vector2.zero;
        btnRow.spacing = 40f;
        btnRow.childAlignment = TextAnchor.MiddleCenter;
        btnRow.childControlWidth = false;
        btnRow.childControlHeight = false;

        for (int i = 0; i < 3; i++)
        {
            Shape shape = (Shape)i;
            Button btn = UIFactory.CreateButton(btnRow.transform,
                shapeSymbols[i] + "\n" + shapeNames[i],
                () => OnShapeClicked(shape),
                new Vector2(160f, 140f),
                GetShapeColor(shape));

            Text btnText = btn.GetComponentInChildren<Text>();
            if (btnText != null)
                btnText.fontSize = 22;
        }

        // Feedback area
        feedbackText = UIFactory.CreateText(contentArea, "", 28, new Color(0.2f, 0.2f, 0.2f));
        RectTransform ftRt = feedbackText.GetComponent<RectTransform>();
        ftRt.anchorMin = new Vector2(0.1f, 0.15f);
        ftRt.anchorMax = new Vector2(0.9f, 0.28f);
        ftRt.offsetMin = Vector2.zero;
        ftRt.offsetMax = Vector2.zero;

        // Reset button
        UIFactory.CreateButton(contentArea, "\u0414\u0430\u0445\u0438\u043D \u044D\u0445\u043B\u04AF\u04AF\u043B\u044D\u0445",
            ResetSequence, new Vector2(200f, 45f), new Color(0.6f, 0.3f, 0.3f));
        RectTransform rbRt = contentArea.GetChild(contentArea.childCount - 1).GetComponent<RectTransform>();
        rbRt.anchorMin = new Vector2(0.5f, 0.05f);
        rbRt.anchorMax = new Vector2(0.5f, 0.05f);
        rbRt.pivot = new Vector2(0.5f, 0.5f);

        UpdateFeedback();
    }

    private Color GetShapeColor(Shape shape)
    {
        switch (shape)
        {
            case Shape.Circle: return circleColor;
            case Shape.Square: return squareColor;
            case Shape.Triangle: return triangleColor;
            default: return Color.gray;
        }
    }

    private void OnShapeClicked(Shape shape)
    {
        int currentIndex = playerSequence.Count;

        if (currentIndex >= targetSequence.Length)
            return;

        playerSequence.Add(shape);

        if (shape != targetSequence[currentIndex])
        {
            // Wrong shape
            attempts++;
            feedbackText.text = "\u0411\u0443\u0440\u0443\u0443! \u0414\u0430\u0445\u0438\u043D \u043E\u0440\u043E\u043B\u0434\u043E\u043E\u0440\u043E\u0439.";
            feedbackText.color = Color.red;
            playerSequence.Clear();
            return;
        }

        UpdateFeedback();

        // Check if complete
        if (playerSequence.Count == targetSequence.Length)
        {
            int stars = attempts == 0 ? 3 : (attempts <= 2 ? 2 : 1);
            Complete(stars);
        }
    }

    private void ResetSequence()
    {
        playerSequence.Clear();
        UpdateFeedback();
    }

    private void UpdateFeedback()
    {
        string progress = "\u0422\u0430\u043D\u044B \u0434\u0430\u0440\u0430\u0430\u043B\u0430\u043B: ";
        for (int i = 0; i < playerSequence.Count; i++)
        {
            progress += shapeSymbols[(int)playerSequence[i]] + " ";
        }
        for (int i = playerSequence.Count; i < targetSequence.Length; i++)
        {
            progress += "? ";
        }
        feedbackText.text = progress;
        feedbackText.color = new Color(0.2f, 0.2f, 0.2f);
    }

    public override void Cleanup()
    {
        playerSequence.Clear();
    }
}
