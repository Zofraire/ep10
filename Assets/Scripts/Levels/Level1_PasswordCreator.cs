using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class Level1_PasswordCreator : LevelBase
{
    private InputField passwordInput;
    private Text[] ruleTexts = new Text[5];
    private bool[] rulesPassed = new bool[5];
    private Button submitButton;
    private int attempts = 0;

    private readonly string[] ruleLabels = new string[]
    {
        "\u2022 8-\u0430\u0430\u0441 \u0434\u044D\u044D\u0448 \u0442\u044D\u043C\u0434\u044D\u0433\u0442",
        "\u2022 \u0422\u043E\u043C \u04AF\u0441\u044D\u0433 \u0430\u0433\u0443\u0443\u043B\u0441\u0430\u043D",
        "\u2022 \u0416\u0438\u0436\u0438\u0433 \u04AF\u0441\u044D\u0433 \u0430\u0433\u0443\u0443\u043B\u0441\u0430\u043D",
        "\u2022 \u0422\u043E\u043E \u0430\u0433\u0443\u0443\u043B\u0441\u0430\u043D",
        "\u2022 \u0422\u0443\u0441\u0433\u0430\u0439 \u0442\u044D\u043C\u0434\u044D\u0433\u0442 (!@#$)"
    };

    public override void Setup()
    {
        SetInstruction("Ji: \u0425\u04AF\u0447\u0442\u044D\u0439 \u043D\u0443\u0443\u0446 \u04AF\u0433 \u0437\u043E\u0445\u0438\u043E\u0433\u043E\u043E\u0440\u043E\u0439!");
        attempts = 0;

        // Title
        Text title = UIFactory.CreateText(contentArea, "\u041D\u0443\u0443\u0446 \u04AF\u0433 \u0437\u043E\u0445\u0438\u043E\u0445", 36, new Color(0.1f, 0.3f, 0.1f));
        RectTransform titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.1f, 0.82f);
        titleRt.anchorMax = new Vector2(0.9f, 0.95f);
        titleRt.offsetMin = Vector2.zero;
        titleRt.offsetMax = Vector2.zero;

        // Password input
        passwordInput = UIFactory.CreateInputField(contentArea, "\u041D\u0443\u0443\u0446 \u04AF\u0433\u044D\u044D \u0431\u0438\u0447\u043D\u044D \u04AF\u04AF...",
            new Vector2(500f, 55f));
        RectTransform inputRt = passwordInput.GetComponent<RectTransform>();
        inputRt.anchorMin = new Vector2(0.5f, 0.68f);
        inputRt.anchorMax = new Vector2(0.5f, 0.68f);
        inputRt.pivot = new Vector2(0.5f, 0.5f);
        passwordInput.contentType = InputField.ContentType.Password;
        passwordInput.onValueChanged.AddListener(OnPasswordChanged);

        // Rules checklist
        for (int i = 0; i < 5; i++)
        {
            ruleTexts[i] = UIFactory.CreateText(contentArea, ruleLabels[i], 24, Color.red, TextAnchor.MiddleLeft);
            RectTransform ruleRt = ruleTexts[i].GetComponent<RectTransform>();
            float yPos = 0.55f - (i * 0.08f);
            ruleRt.anchorMin = new Vector2(0.25f, yPos);
            ruleRt.anchorMax = new Vector2(0.75f, yPos + 0.07f);
            ruleRt.offsetMin = Vector2.zero;
            ruleRt.offsetMax = Vector2.zero;
        }

        // Submit button
        submitButton = UIFactory.CreateButton(contentArea, "\u0411\u0430\u0442\u0430\u043B\u0433\u0430\u0430\u0436\u0443\u0443\u043B\u0430\u0445",
            OnSubmit, new Vector2(250f, 55f));
        RectTransform btnRt = submitButton.GetComponent<RectTransform>();
        btnRt.anchorMin = new Vector2(0.5f, 0.08f);
        btnRt.anchorMax = new Vector2(0.5f, 0.08f);
        btnRt.pivot = new Vector2(0.5f, 0.5f);
        submitButton.interactable = false;
    }

    private void OnPasswordChanged(string password)
    {
        rulesPassed[0] = password.Length >= 8;
        rulesPassed[1] = password.Any(char.IsUpper);
        rulesPassed[2] = password.Any(char.IsLower);
        rulesPassed[3] = password.Any(char.IsDigit);
        rulesPassed[4] = password.Any(c => "!@#$%^&*()-_=+[]{}|;:',.<>?/`~".Contains(c));

        for (int i = 0; i < 5; i++)
        {
            ruleTexts[i].color = rulesPassed[i] ? new Color(0.1f, 0.7f, 0.1f) : Color.red;
            string prefix = rulesPassed[i] ? "\u2713 " : "\u2022 ";
            ruleTexts[i].text = prefix + ruleLabels[i].Substring(2);
        }

        submitButton.interactable = rulesPassed.All(r => r);
    }

    private void OnSubmit()
    {
        attempts++;
        int stars = attempts <= 1 ? 3 : (attempts <= 3 ? 2 : 1);
        Complete(stars);
    }

    public override void Cleanup()
    {
        if (passwordInput != null)
            passwordInput.onValueChanged.RemoveAllListeners();
    }
}
