using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private Image[] leafIcons = new Image[6];
    private Text instructionText;
    private GameObject winPopup;
    private Image[] starImages = new Image[3];
    private RectTransform contentArea;

    private readonly Color leafEmpty = new Color(0.6f, 0.6f, 0.6f, 1f);
    private readonly Color leafFilled = new Color(0.2f, 0.8f, 0.2f, 1f);
    private readonly Color starEmpty = new Color(0.5f, 0.5f, 0.5f, 1f);
    private readonly Color starFilled = new Color(1f, 0.85f, 0f, 1f);

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public RectTransform BuildUI(RectTransform canvasRect)
    {
        BuildHeader(canvasRect);
        contentArea = BuildContentArea(canvasRect);
        BuildInstructionBox(canvasRect);
        BuildWinPopup(canvasRect);
        return contentArea;
    }

    private void BuildHeader(RectTransform canvasRect)
    {
        RectTransform header = UIFactory.CreatePanel(canvasRect, new Color(0.15f, 0.3f, 0.15f, 1f));
        header.anchorMin = new Vector2(0f, 0.9f);
        header.anchorMax = new Vector2(1f, 1f);
        header.offsetMin = Vector2.zero;
        header.offsetMax = Vector2.zero;
        header.gameObject.name = "Header";

        // Title
        Text title = UIFactory.CreateText(header, "КИБЕР АЮУЛГҮЙ БАЙДАЛ", 32, Color.white);
        RectTransform titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0f, 0f);
        titleRt.anchorMax = new Vector2(0.35f, 1f);
        titleRt.offsetMin = new Vector2(20f, 0f);
        titleRt.offsetMax = Vector2.zero;
        title.alignment = TextAnchor.MiddleLeft;

        // Leaf progress bar
        HorizontalLayoutGroup leafBar = new GameObject("LeafBar", typeof(RectTransform)).AddComponent<HorizontalLayoutGroup>();
        leafBar.transform.SetParent(header, false);
        RectTransform leafBarRt = leafBar.GetComponent<RectTransform>();
        leafBarRt.anchorMin = new Vector2(0.4f, 0.15f);
        leafBarRt.anchorMax = new Vector2(0.95f, 0.85f);
        leafBarRt.offsetMin = Vector2.zero;
        leafBarRt.offsetMax = Vector2.zero;
        leafBar.spacing = 15f;
        leafBar.childAlignment = TextAnchor.MiddleCenter;
        leafBar.childControlWidth = false;
        leafBar.childControlHeight = false;

        for (int i = 0; i < 6; i++)
        {
            Image leaf = UIFactory.CreateImage(leafBar.transform, leafEmpty, new Vector2(55f, 55f));
            leaf.gameObject.name = $"Leaf_{i + 1}";

            // Add leaf symbol text
            Text leafText = UIFactory.CreateText(leaf.transform, "\u2618", 30, Color.white);
            RectTransform ltRt = leafText.GetComponent<RectTransform>();
            ltRt.anchorMin = Vector2.zero;
            ltRt.anchorMax = Vector2.one;
            ltRt.offsetMin = Vector2.zero;
            ltRt.offsetMax = Vector2.zero;

            leafIcons[i] = leaf;
        }
    }

    private RectTransform BuildContentArea(RectTransform canvasRect)
    {
        RectTransform content = UIFactory.CreatePanel(canvasRect, new Color(0.95f, 0.97f, 0.95f, 1f));
        content.anchorMin = new Vector2(0f, 0.12f);
        content.anchorMax = new Vector2(1f, 0.9f);
        content.offsetMin = Vector2.zero;
        content.offsetMax = Vector2.zero;
        content.gameObject.name = "ContentArea";
        return content;
    }

    private void BuildInstructionBox(RectTransform canvasRect)
    {
        RectTransform box = UIFactory.CreatePanel(canvasRect, new Color(0.1f, 0.2f, 0.4f, 0.95f));
        box.anchorMin = new Vector2(0f, 0f);
        box.anchorMax = new Vector2(1f, 0.12f);
        box.offsetMin = Vector2.zero;
        box.offsetMax = Vector2.zero;
        box.gameObject.name = "InstructionBox";

        // Ji avatar placeholder
        Image avatar = UIFactory.CreateImage(box, new Color(0.3f, 0.7f, 0.9f, 1f), new Vector2(70f, 70f));
        RectTransform avRt = avatar.GetComponent<RectTransform>();
        avRt.anchorMin = new Vector2(0f, 0.5f);
        avRt.anchorMax = new Vector2(0f, 0.5f);
        avRt.pivot = new Vector2(0f, 0.5f);
        avRt.anchoredPosition = new Vector2(15f, 0f);
        Text avText = UIFactory.CreateText(avatar.transform, "Ji", 24, Color.white);
        RectTransform avTextRt = avText.GetComponent<RectTransform>();
        avTextRt.anchorMin = Vector2.zero;
        avTextRt.anchorMax = Vector2.one;
        avTextRt.offsetMin = Vector2.zero;
        avTextRt.offsetMax = Vector2.zero;

        instructionText = UIFactory.CreateText(box, "", 26, Color.white, TextAnchor.MiddleLeft);
        RectTransform instrRt = instructionText.GetComponent<RectTransform>();
        instrRt.anchorMin = new Vector2(0.07f, 0f);
        instrRt.anchorMax = new Vector2(0.98f, 1f);
        instrRt.offsetMin = Vector2.zero;
        instrRt.offsetMax = Vector2.zero;
    }

    private void BuildWinPopup(RectTransform canvasRect)
    {
        // Overlay
        winPopup = new GameObject("WinPopup", typeof(RectTransform));
        winPopup.transform.SetParent(canvasRect, false);
        RectTransform overlayRt = winPopup.GetComponent<RectTransform>();
        overlayRt.anchorMin = Vector2.zero;
        overlayRt.anchorMax = Vector2.one;
        overlayRt.offsetMin = Vector2.zero;
        overlayRt.offsetMax = Vector2.zero;
        Image overlay = winPopup.AddComponent<Image>();
        overlay.color = new Color(0f, 0f, 0f, 0.6f);

        // Popup panel
        RectTransform popup = UIFactory.CreatePanel(winPopup.transform, new Color(0.15f, 0.5f, 0.15f, 1f),
            new Vector2(500f, 400f));
        popup.gameObject.name = "PopupPanel";

        // Layout
        VerticalLayoutGroup layout = popup.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 20f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.padding = new RectOffset(20, 20, 30, 30);

        // Title
        Text winTitle = UIFactory.CreateText(popup, "\u0410\u041C\u0416\u0418\u041B\u0422\u0422\u0410\u0419", 42, Color.white);
        winTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(450f, 60f);

        // Stars row
        HorizontalLayoutGroup starsRow = new GameObject("Stars", typeof(RectTransform)).AddComponent<HorizontalLayoutGroup>();
        starsRow.transform.SetParent(popup, false);
        starsRow.GetComponent<RectTransform>().sizeDelta = new Vector2(300f, 80f);
        starsRow.spacing = 20f;
        starsRow.childAlignment = TextAnchor.MiddleCenter;
        starsRow.childControlWidth = false;
        starsRow.childControlHeight = false;

        for (int i = 0; i < 3; i++)
        {
            Image star = UIFactory.CreateImage(starsRow.transform, starEmpty, new Vector2(70f, 70f));
            star.gameObject.name = $"Star_{i + 1}";
            Text starText = UIFactory.CreateText(star.transform, "\u2605", 50, Color.white);
            RectTransform stRt = starText.GetComponent<RectTransform>();
            stRt.anchorMin = Vector2.zero;
            stRt.anchorMax = Vector2.one;
            stRt.offsetMin = Vector2.zero;
            stRt.offsetMax = Vector2.zero;
            starImages[i] = star;
        }

        // Slogan text placeholder
        Text sloganText = UIFactory.CreateText(popup, "", 24, new Color(0.9f, 1f, 0.9f));
        sloganText.GetComponent<RectTransform>().sizeDelta = new Vector2(450f, 40f);
        sloganText.gameObject.name = "SloganText";

        // Buttons row
        HorizontalLayoutGroup btnsRow = new GameObject("Buttons", typeof(RectTransform)).AddComponent<HorizontalLayoutGroup>();
        btnsRow.transform.SetParent(popup, false);
        btnsRow.GetComponent<RectTransform>().sizeDelta = new Vector2(400f, 60f);
        btnsRow.spacing = 30f;
        btnsRow.childAlignment = TextAnchor.MiddleCenter;
        btnsRow.childControlWidth = false;
        btnsRow.childControlHeight = false;

        UIFactory.CreateButton(btnsRow.transform, "\u0414\u0430\u0445\u0438\u043D \u0442\u043E\u0433\u043B\u043E\u0445",
            () => { HideWinPopup(); GameManager.Instance.ReplayLevel(); },
            new Vector2(180f, 50f), new Color(0.8f, 0.5f, 0.1f));

        UIFactory.CreateButton(btnsRow.transform, "\u0414\u0430\u0440\u0430\u0430\u0445",
            () => { HideWinPopup(); GameManager.Instance.NextLevel(); },
            new Vector2(180f, 50f), new Color(0.2f, 0.5f, 0.8f));

        winPopup.SetActive(false);
    }

    public void SetInstruction(string text)
    {
        if (instructionText != null)
            instructionText.text = text;
    }

    public void FillLeaf(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < leafIcons.Length)
            leafIcons[levelIndex].color = leafFilled;
    }

    public void ShowWinPopup(int stars, string slogan = "")
    {
        for (int i = 0; i < 3; i++)
            starImages[i].color = i < stars ? starFilled : starEmpty;

        Text sloganText = winPopup.transform.Find("PopupPanel/SloganText")?.GetComponent<Text>();
        if (sloganText != null)
            sloganText.text = slogan;

        winPopup.SetActive(true);
    }

    public void HideWinPopup()
    {
        winPopup.SetActive(false);
    }

    public RectTransform GetContentArea()
    {
        return contentArea;
    }
}
