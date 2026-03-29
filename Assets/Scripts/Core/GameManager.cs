using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int currentLevel = 0;
    private bool[] completedLevels = new bool[6];
    private int[] starRatings = new int[6];
    private List<LevelBase> levels = new List<LevelBase>();
    private RectTransform contentArea;

    private readonly string[] slogans = new string[]
    {
        "\u0425\u04AF\u0447\u0442\u044D\u0439 \u043D\u0443\u0443\u0446 \u04AF\u0433 \u0431\u043E\u043B \u0430\u044E\u0443\u043B\u0433\u04AF\u0439 \u0431\u0430\u0439\u0434\u043B\u044B\u043D \u04AF\u043D\u0434\u044D\u0441!",
        "\u0425\u043E\u0440\u0442\u043E\u0439 \u0445\u04AF\u043C\u04AF\u04AF\u0441\u0438\u0439\u0433 \u0431\u043B\u043E\u043A\u043B\u043E\u0436 \u043C\u044D\u0434\u044D\u0433\u0434\u044D\u044D\u0440\u044D\u0439!",
        "\u0425\u0443\u0432\u0438\u0439\u043D \u043C\u044D\u0434\u044D\u044D\u043B\u043B\u044D\u044D \u0445\u0430\u043C\u0433\u0430\u0430\u043B\u0430\u0430\u0440\u0430\u0439!",
        "\u0420\u043E\u0431\u043E\u0442 \u0431\u0438\u0448 \u0433\u044D\u0434\u0433\u044D\u044D \u0431\u0430\u0442\u0430\u043B\u0433\u0430\u0430\u0436\u0443\u0443\u043B\u0430\u0430\u0440\u0430\u0439!",
        "\u0414\u0438\u0436\u0438\u0442\u0430\u043B \u043D\u0443\u0443\u0446\u043B\u0430\u043B\u0430\u0430 \u0445\u0430\u043C\u0433\u0430\u0430\u043B\u0430\u0430\u0440\u0430\u0439!",
        "\u0414\u0430\u0440\u0430\u0430\u043B\u043B\u044B\u0433 \u0441\u0430\u0439\u043D \u0441\u0430\u043D\u0430\u0430\u0440\u0430\u0439!"
    };

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Initialize(RectTransform content)
    {
        contentArea = content;
        CreateLevels();
    }

    private void CreateLevels()
    {
        levels.Add(CreateLevel<Level1_PasswordCreator>("Level1_PasswordCreator"));
        levels.Add(CreateLevel<Level2_WordSearch>("Level2_WordSearch"));
        levels.Add(CreateLevel<Level3_MemoryTest>("Level3_MemoryTest"));
        levels.Add(CreateLevel<Level4_CaptchaIdentify>("Level4_CaptchaIdentify"));
        levels.Add(CreateLevel<Level5_JigsawPuzzle>("Level5_JigsawPuzzle"));
        levels.Add(CreateLevel<Level6_SequenceMatch>("Level6_SequenceMatch"));
    }

    private T CreateLevel<T>(string name) where T : LevelBase
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        T level = go.AddComponent<T>();
        level.Initialize(contentArea);
        go.SetActive(false);
        return level;
    }

    public void StartGame()
    {
        currentLevel = 0;
        StartLevel(0);
    }

    public void StartLevel(int index)
    {
        if (index < 0 || index >= levels.Count) return;

        // Cleanup previous level
        foreach (var level in levels)
        {
            if (level.gameObject.activeSelf)
            {
                level.Cleanup();
                level.gameObject.SetActive(false);
            }
        }

        // Clear content area
        foreach (Transform child in contentArea)
            Destroy(child.gameObject);

        currentLevel = index;
        levels[index].gameObject.SetActive(true);
        levels[index].Setup();
    }

    public void CompleteLevel(int stars)
    {
        completedLevels[currentLevel] = true;
        starRatings[currentLevel] = Mathf.Max(starRatings[currentLevel], stars);

        UIManager.Instance.FillLeaf(currentLevel);
        AudioManager.Instance.PlaySlogan(currentLevel);
        UIManager.Instance.ShowWinPopup(stars, slogans[currentLevel]);
    }

    public void ReplayLevel()
    {
        StartLevel(currentLevel);
    }

    public void NextLevel()
    {
        if (currentLevel < levels.Count - 1)
        {
            StartLevel(currentLevel + 1);
        }
        else
        {
            UIManager.Instance.SetInstruction("\u0411\u04AF\u0445 \u0442\u04AF\u0432\u0448\u0438\u043D\u0433 \u0434\u0443\u0443\u0441\u0433\u0430\u043B\u0430\u0430! \u0411\u0430\u044F\u0440 \u0445\u04AF\u0440\u0433\u044D\u044E!");
        }
    }

    public int CurrentLevel => currentLevel;
    public bool[] CompletedLevels => completedLevels;
    public int[] StarRatings => starRatings;
}
