using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Level4_CaptchaIdentify : LevelBase
{
    private const int GRID_COLS = 3;
    private const int GRID_ROWS = 3;

    private bool[] isComputer;
    private bool[] playerSelected;
    private Image[] cellImages;
    private int totalCells;

    private readonly string[] itemLabels = new string[]
    {
        "\u041A\u043E\u043C\u043F\u044C\u044E\u0442\u0435\u0440", "\u041C\u0430\u0448\u0438\u043D", "\u041A\u043E\u043C\u043F\u044C\u044E\u0442\u0435\u0440",
        "\u041D\u043E\u043C", "\u041A\u043E\u043C\u043F\u044C\u044E\u0442\u0435\u0440", "\u0426\u044D\u0446\u044D\u0433",
        "\u041C\u043E\u0434", "\u041D\u043E\u043C", "\u041A\u043E\u043C\u043F\u044C\u044E\u0442\u0435\u0440"
    };

    private readonly Color[] itemColors = new Color[]
    {
        new Color(0.3f, 0.5f, 0.8f), new Color(0.8f, 0.3f, 0.3f), new Color(0.3f, 0.5f, 0.8f),
        new Color(0.6f, 0.4f, 0.2f), new Color(0.3f, 0.5f, 0.8f), new Color(0.8f, 0.6f, 0.8f),
        new Color(0.4f, 0.7f, 0.4f), new Color(0.6f, 0.4f, 0.2f), new Color(0.3f, 0.5f, 0.8f)
    };

    public override void Setup()
    {
        SetInstruction("Ji: \u0417\u04E9\u0432\u0445\u04E9\u043D \u043A\u043E\u043C\u043F\u044C\u044E\u0442\u0435\u0440 \u0430\u0433\u0443\u0443\u043B\u0441\u0430\u043D \u0437\u0443\u0440\u0430\u0433\u043D\u0443\u0443\u0434 \u0434\u044D\u044D\u0440 \u0434\u0430\u0440\u043D\u0430 \u0443\u0443!");

        totalCells = GRID_COLS * GRID_ROWS;
        isComputer = new bool[totalCells];
        playerSelected = new bool[totalCells];
        cellImages = new Image[totalCells];

        for (int i = 0; i < totalCells; i++)
            isComputer[i] = itemLabels[i] == "\u041A\u043E\u043C\u043F\u044C\u044E\u0442\u0435\u0440";

        // Title
        Text title = UIFactory.CreateText(contentArea, "\u041A\u043E\u043C\u043F\u044C\u044E\u0442\u0435\u0440 \u0430\u0433\u0443\u0443\u043B\u0441\u0430\u043D \u0437\u0443\u0440\u0433\u0438\u0439\u0433 \u0441\u043E\u043D\u0433\u043E\u043D\u043E \u0443\u0443",
            30, new Color(0.1f, 0.3f, 0.1f));
        RectTransform titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.1f, 0.87f);
        titleRt.anchorMax = new Vector2(0.9f, 0.97f);
        titleRt.offsetMin = Vector2.zero;
        titleRt.offsetMax = Vector2.zero;

        // Grid
        GridLayoutGroup gridLayout = UIFactory.CreateGrid(contentArea, GRID_COLS,
            new Vector2(150f, 150f), new Vector2(10f, 10f));
        RectTransform gridRt = gridLayout.GetComponent<RectTransform>();
        gridRt.anchorMin = new Vector2(0.5f, 0.5f);
        gridRt.anchorMax = new Vector2(0.5f, 0.5f);
        gridRt.pivot = new Vector2(0.5f, 0.5f);

        for (int i = 0; i < totalCells; i++)
        {
            int index = i;
            Button btn = UIFactory.CreateButton(gridLayout.transform, "", () => OnCellClicked(index),
                new Vector2(150f, 150f), itemColors[i]);

            // Add item label
            Text label = UIFactory.CreateText(btn.transform, itemLabels[i], 18, Color.white);
            RectTransform lblRt = label.GetComponent<RectTransform>();
            lblRt.anchorMin = Vector2.zero;
            lblRt.anchorMax = Vector2.one;
            lblRt.offsetMin = Vector2.zero;
            lblRt.offsetMax = Vector2.zero;

            cellImages[i] = btn.GetComponent<Image>();
        }

        // Submit button
        Button submitBtn = UIFactory.CreateButton(contentArea, "\u0411\u0430\u0442\u0430\u043B\u0433\u0430\u0430\u0436\u0443\u0443\u043B\u0430\u0445",
            OnSubmit, new Vector2(250f, 50f));
        RectTransform sbRt = submitBtn.GetComponent<RectTransform>();
        sbRt.anchorMin = new Vector2(0.5f, 0.05f);
        sbRt.anchorMax = new Vector2(0.5f, 0.05f);
        sbRt.pivot = new Vector2(0.5f, 0.5f);
    }

    private void OnCellClicked(int index)
    {
        playerSelected[index] = !playerSelected[index];

        // Toggle selection border effect
        if (playerSelected[index])
        {
            cellImages[index].color = new Color(
                itemColors[index].r * 0.7f,
                itemColors[index].g * 0.7f,
                itemColors[index].b * 0.7f,
                1f);

            // Add border outline by creating a child frame
            Transform existing = cellImages[index].transform.Find("SelectFrame");
            if (existing == null)
            {
                Image frame = UIFactory.CreateImage(cellImages[index].transform,
                    new Color(0f, 1f, 0f, 0.5f), new Vector2(150f, 150f));
                frame.gameObject.name = "SelectFrame";
                frame.raycastTarget = false;
                RectTransform frt = frame.GetComponent<RectTransform>();
                frt.anchorMin = Vector2.zero;
                frt.anchorMax = Vector2.one;
                frt.offsetMin = Vector2.zero;
                frt.offsetMax = Vector2.zero;
            }
        }
        else
        {
            cellImages[index].color = itemColors[index];
            Transform existing = cellImages[index].transform.Find("SelectFrame");
            if (existing != null)
                Destroy(existing.gameObject);
        }
    }

    private void OnSubmit()
    {
        int correct = 0;
        int wrong = 0;

        for (int i = 0; i < totalCells; i++)
        {
            if (isComputer[i] && playerSelected[i])
                correct++;
            else if (!isComputer[i] && playerSelected[i])
                wrong++;
        }

        int totalComputers = 0;
        for (int i = 0; i < totalCells; i++)
            if (isComputer[i]) totalComputers++;

        if (correct == totalComputers && wrong == 0)
            Complete(3);
        else if (correct == totalComputers && wrong <= 1)
            Complete(2);
        else if (correct >= totalComputers - 1)
            Complete(1);
        else
        {
            SetInstruction("Ji: \u0411\u0443\u0440\u0443\u0443 \u0431\u0430\u0439\u043D\u0430, \u0434\u0430\u0445\u0438\u043D \u043E\u0440\u043E\u043B\u0434\u043E\u043E\u0440\u043E\u0439!");
            // Reset selections
            for (int i = 0; i < totalCells; i++)
            {
                playerSelected[i] = false;
                cellImages[i].color = itemColors[i];
                Transform frame = cellImages[i].transform.Find("SelectFrame");
                if (frame != null) Destroy(frame.gameObject);
            }
        }
    }

    public override void Cleanup() { }
}
