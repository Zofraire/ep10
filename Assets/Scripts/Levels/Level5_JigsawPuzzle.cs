using UnityEngine;
using UnityEngine.UI;

public class Level5_JigsawPuzzle : LevelBase
{
    private DragHandler[] pieces = new DragHandler[3];
    private int snappedCount = 0;

    private readonly Color[] pieceColors = new Color[]
    {
        new Color(0.3f, 0.6f, 0.9f, 1f),
        new Color(0.9f, 0.5f, 0.3f, 1f),
        new Color(0.4f, 0.8f, 0.4f, 1f)
    };

    private readonly string[] pieceLabels = new string[]
    {
        "1: \u041D\u0443\u0443\u0446\u043B\u0430\u043B",
        "2: \u0425\u0430\u043C\u0433\u0430\u0430\u043B\u0430\u043B\u0442",
        "3: \u0410\u044E\u0443\u043B\u0433\u04AF\u0439"
    };

    public override void Setup()
    {
        SetInstruction("Ji: \u0417\u0443\u0440\u0433\u0438\u0439\u0433 \u0442\u043E\u0445\u0438\u0440\u0443\u0443\u043B\u0430\u0430\u0440\u0430\u0439!");
        snappedCount = 0;

        // Title
        Text title = UIFactory.CreateText(contentArea, "\u0414\u0438\u0436\u0438\u0442\u0430\u043B \u043D\u0443\u0443\u0446\u043B\u0430\u043B\u044B\u043D \u043F\u0430\u0437\u0437\u043B",
            34, new Color(0.1f, 0.3f, 0.1f));
        RectTransform titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.1f, 0.88f);
        titleRt.anchorMax = new Vector2(0.9f, 0.98f);
        titleRt.offsetMin = Vector2.zero;
        titleRt.offsetMax = Vector2.zero;

        // Target slots (right side)
        Text slotsLabel = UIFactory.CreateText(contentArea, "\u0417\u043E\u0440\u0438\u043B\u0442\u043E\u0442 \u0431\u0430\u0439\u0440\u043B\u0430\u043B:",
            22, new Color(0.3f, 0.3f, 0.3f));
        RectTransform slRt = slotsLabel.GetComponent<RectTransform>();
        slRt.anchorMin = new Vector2(0.55f, 0.78f);
        slRt.anchorMax = new Vector2(0.95f, 0.87f);
        slRt.offsetMin = Vector2.zero;
        slRt.offsetMax = Vector2.zero;

        RectTransform[] slots = new RectTransform[3];
        for (int i = 0; i < 3; i++)
        {
            // Target slot (outlined)
            Image slotBg = UIFactory.CreateImage(contentArea, new Color(0.85f, 0.85f, 0.85f, 1f),
                new Vector2(200f, 100f));
            RectTransform slotRt = slotBg.GetComponent<RectTransform>();
            slotRt.anchorMin = new Vector2(0.72f, 0.55f - i * 0.22f);
            slotRt.anchorMax = new Vector2(0.72f, 0.55f - i * 0.22f);
            slotRt.pivot = new Vector2(0.5f, 0.5f);
            slotBg.gameObject.name = $"Slot_{i + 1}";

            // Slot label
            Text slotText = UIFactory.CreateText(slotBg.transform, (i + 1).ToString(), 24,
                new Color(0.6f, 0.6f, 0.6f));
            RectTransform stRt = slotText.GetComponent<RectTransform>();
            stRt.anchorMin = Vector2.zero;
            stRt.anchorMax = Vector2.one;
            stRt.offsetMin = Vector2.zero;
            stRt.offsetMax = Vector2.zero;

            // Add outline
            Outline outline = slotBg.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.3f, 0.3f, 0.3f, 1f);
            outline.effectDistance = new Vector2(3f, -3f);

            slots[i] = slotRt;
        }

        // Draggable pieces (left side, scrambled)
        float[] startYPositions = new float[] { 0.25f, 0.55f, 0.1f };
        float[] startXPositions = new float[] { 0.2f, 0.25f, 0.15f };

        for (int i = 0; i < 3; i++)
        {
            int index = i;
            Image piece = UIFactory.CreateImage(contentArea, pieceColors[i], new Vector2(200f, 100f));
            RectTransform pieceRt = piece.GetComponent<RectTransform>();
            pieceRt.anchorMin = new Vector2(startXPositions[i], startYPositions[i]);
            pieceRt.anchorMax = new Vector2(startXPositions[i], startYPositions[i]);
            pieceRt.pivot = new Vector2(0.5f, 0.5f);
            piece.gameObject.name = $"Piece_{i + 1}";

            Text pieceText = UIFactory.CreateText(piece.transform, pieceLabels[i], 20, Color.white);
            RectTransform ptRt = pieceText.GetComponent<RectTransform>();
            ptRt.anchorMin = Vector2.zero;
            ptRt.anchorMax = Vector2.one;
            ptRt.offsetMin = new Vector2(5f, 5f);
            ptRt.offsetMax = new Vector2(-5f, -5f);

            DragHandler drag = piece.gameObject.AddComponent<DragHandler>();
            drag.targetSlot = slots[i];
            drag.snapDistance = 100f;
            drag.OnSnapped.AddListener(() => OnPieceSnapped(index));

            pieces[i] = drag;
        }
    }

    private void OnPieceSnapped(int pieceIndex)
    {
        snappedCount++;
        if (snappedCount >= 3)
        {
            Complete(3);
        }
    }

    public override void Cleanup()
    {
        snappedCount = 0;
    }
}
