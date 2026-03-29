using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Level2_WordSearch : LevelBase
{
    private const int GRID_SIZE = 10;
    private char[,] grid = new char[GRID_SIZE, GRID_SIZE];
    private Button[,] cellButtons = new Button[GRID_SIZE, GRID_SIZE];
    private bool[,] selected = new bool[GRID_SIZE, GRID_SIZE];
    private HashSet<string> targetCells = new HashSet<string>();
    private HashSet<string> selectedTargetCells = new HashSet<string>();
    private int totalTargetCells;

    private readonly string[] words = new string[] { "BLOCK", "REPORT" };

    public override void Setup()
    {
        SetInstruction("Ji: BLOCK \u0431\u043E\u043B\u043E\u043D REPORT \u0433\u044D\u0441\u044D\u043D \u04AF\u0433\u0438\u0439\u0433 \u043E\u043B\u043E\u043E\u0440\u043E\u0439!");

        // Title
        Text title = UIFactory.CreateText(contentArea, "\u04AE\u0433 \u0445\u0430\u0439\u0445", 34, new Color(0.1f, 0.3f, 0.1f));
        RectTransform titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.1f, 0.88f);
        titleRt.anchorMax = new Vector2(0.9f, 0.98f);
        titleRt.offsetMin = Vector2.zero;
        titleRt.offsetMax = Vector2.zero;

        // Hint text
        Text hint = UIFactory.CreateText(contentArea, "\u041E\u043B\u043E\u0445 \u04AF\u0433\u0441: BLOCK, REPORT", 22, new Color(0.3f, 0.3f, 0.3f));
        RectTransform hintRt = hint.GetComponent<RectTransform>();
        hintRt.anchorMin = new Vector2(0.1f, 0.82f);
        hintRt.anchorMax = new Vector2(0.9f, 0.88f);
        hintRt.offsetMin = Vector2.zero;
        hintRt.offsetMax = Vector2.zero;

        GenerateGrid();
        BuildGridUI();
    }

    private void GenerateGrid()
    {
        // Initialize with random letters
        for (int r = 0; r < GRID_SIZE; r++)
            for (int c = 0; c < GRID_SIZE; c++)
                grid[r, c] = (char)('A' + Random.Range(0, 26));

        targetCells.Clear();

        // Place BLOCK horizontally at row 2, col 1
        PlaceWord("BLOCK", 2, 1, 0, 1);

        // Place REPORT vertically at row 3, col 7
        PlaceWord("REPORT", 3, 7, 1, 0);

        totalTargetCells = targetCells.Count;
    }

    private void PlaceWord(string word, int startRow, int startCol, int dRow, int dCol)
    {
        for (int i = 0; i < word.Length; i++)
        {
            int r = startRow + i * dRow;
            int c = startCol + i * dCol;
            grid[r, c] = word[i];
            targetCells.Add($"{r},{c}");
        }
    }

    private void BuildGridUI()
    {
        GridLayoutGroup gridLayout = UIFactory.CreateGrid(contentArea, GRID_SIZE,
            new Vector2(55f, 55f), new Vector2(3f, 3f), new Color(0.85f, 0.9f, 0.85f));
        RectTransform gridRt = gridLayout.GetComponent<RectTransform>();
        gridRt.anchorMin = new Vector2(0.5f, 0.45f);
        gridRt.anchorMax = new Vector2(0.5f, 0.45f);
        gridRt.pivot = new Vector2(0.5f, 0.5f);

        for (int r = 0; r < GRID_SIZE; r++)
        {
            for (int c = 0; c < GRID_SIZE; c++)
            {
                int row = r;
                int col = c;
                string letter = grid[r, c].ToString();

                Button btn = UIFactory.CreateButton(gridLayout.transform, letter,
                    () => OnCellClicked(row, col),
                    new Vector2(55f, 55f), new Color(1f, 1f, 1f, 1f));

                // Make text dark
                Text btnText = btn.GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    btnText.color = new Color(0.1f, 0.1f, 0.1f);
                    btnText.fontSize = 24;
                    btnText.fontStyle = FontStyle.Bold;
                }

                cellButtons[r, c] = btn;
                selected[r, c] = false;
            }
        }
    }

    private void OnCellClicked(int row, int col)
    {
        selected[row, col] = !selected[row, col];
        string key = $"{row},{col}";

        Image img = cellButtons[row, col].GetComponent<Image>();

        if (selected[row, col])
        {
            img.color = new Color(0.4f, 0.8f, 0.4f, 1f);
            if (targetCells.Contains(key))
                selectedTargetCells.Add(key);
        }
        else
        {
            img.color = Color.white;
            selectedTargetCells.Remove(key);
        }

        // Check if all target cells are selected
        if (selectedTargetCells.Count == totalTargetCells)
        {
            // Count wrong selections
            int wrongSelections = 0;
            for (int r = 0; r < GRID_SIZE; r++)
                for (int c = 0; c < GRID_SIZE; c++)
                    if (selected[r, c] && !targetCells.Contains($"{r},{c}"))
                        wrongSelections++;

            int stars = wrongSelections == 0 ? 3 : (wrongSelections <= 3 ? 2 : 1);
            Complete(stars);
        }
    }

    public override void Cleanup()
    {
        selectedTargetCells.Clear();
        targetCells.Clear();
    }
}
