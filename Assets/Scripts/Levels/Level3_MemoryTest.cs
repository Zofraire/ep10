using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Level3_MemoryTest : LevelBase
{
    private const string PHONE_NUMBER = "+976 88994519";
    private const float DISPLAY_TIME = 5f;

    private Text numberDisplay;
    private Text countdownText;
    private InputField answerInput;
    private Button submitButton;
    private GameObject inputGroup;

    public override void Setup()
    {
        SetInstruction("Ji: \u0414\u0443\u0433\u0430\u0430\u0440\u044B\u0433 \u0441\u0430\u043D\u0430\u0430\u0440\u0430\u0439!");

        // Title
        Text title = UIFactory.CreateText(contentArea, "\u0421\u0430\u043D\u0430\u0445 \u0448\u0430\u043B\u0433\u0430\u043B\u0442", 34, new Color(0.1f, 0.3f, 0.1f));
        RectTransform titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.1f, 0.85f);
        titleRt.anchorMax = new Vector2(0.9f, 0.95f);
        titleRt.offsetMin = Vector2.zero;
        titleRt.offsetMax = Vector2.zero;

        // Phone number display
        numberDisplay = UIFactory.CreateText(contentArea, PHONE_NUMBER, 60, new Color(0.1f, 0.1f, 0.6f));
        RectTransform numRt = numberDisplay.GetComponent<RectTransform>();
        numRt.anchorMin = new Vector2(0.1f, 0.55f);
        numRt.anchorMax = new Vector2(0.9f, 0.75f);
        numRt.offsetMin = Vector2.zero;
        numRt.offsetMax = Vector2.zero;
        numberDisplay.fontStyle = FontStyle.Bold;

        // Countdown
        countdownText = UIFactory.CreateText(contentArea, "5", 48, new Color(0.8f, 0.2f, 0.2f));
        RectTransform cdRt = countdownText.GetComponent<RectTransform>();
        cdRt.anchorMin = new Vector2(0.4f, 0.4f);
        cdRt.anchorMax = new Vector2(0.6f, 0.55f);
        cdRt.offsetMin = Vector2.zero;
        cdRt.offsetMax = Vector2.zero;

        // Input group (hidden initially)
        inputGroup = new GameObject("InputGroup", typeof(RectTransform));
        inputGroup.transform.SetParent(contentArea, false);
        RectTransform igRt = inputGroup.GetComponent<RectTransform>();
        igRt.anchorMin = Vector2.zero;
        igRt.anchorMax = Vector2.one;
        igRt.offsetMin = Vector2.zero;
        igRt.offsetMax = Vector2.zero;

        Text prompt = UIFactory.CreateText(inputGroup.transform, "\u0414\u0443\u0433\u0430\u0430\u0440\u044B\u0433 \u0431\u0438\u0447\u043D\u044D \u04AF\u04AF:",
            30, new Color(0.2f, 0.2f, 0.2f));
        RectTransform promptRt = prompt.GetComponent<RectTransform>();
        promptRt.anchorMin = new Vector2(0.1f, 0.6f);
        promptRt.anchorMax = new Vector2(0.9f, 0.75f);
        promptRt.offsetMin = Vector2.zero;
        promptRt.offsetMax = Vector2.zero;

        answerInput = UIFactory.CreateInputField(inputGroup.transform, "+976 ...", new Vector2(400f, 55f));
        RectTransform aiRt = answerInput.GetComponent<RectTransform>();
        aiRt.anchorMin = new Vector2(0.5f, 0.48f);
        aiRt.anchorMax = new Vector2(0.5f, 0.48f);
        aiRt.pivot = new Vector2(0.5f, 0.5f);

        submitButton = UIFactory.CreateButton(inputGroup.transform, "\u0428\u0430\u043B\u0433\u0430\u0445",
            OnSubmit, new Vector2(200f, 50f));
        RectTransform sbRt = submitButton.GetComponent<RectTransform>();
        sbRt.anchorMin = new Vector2(0.5f, 0.32f);
        sbRt.anchorMax = new Vector2(0.5f, 0.32f);
        sbRt.pivot = new Vector2(0.5f, 0.5f);

        inputGroup.SetActive(false);

        StartCoroutine(DisplayPhase());
    }

    private IEnumerator DisplayPhase()
    {
        float remaining = DISPLAY_TIME;
        while (remaining > 0)
        {
            countdownText.text = Mathf.CeilToInt(remaining).ToString();
            yield return new WaitForSeconds(1f);
            remaining -= 1f;
        }

        // Hide number, show input
        numberDisplay.gameObject.SetActive(false);
        countdownText.gameObject.SetActive(false);
        inputGroup.SetActive(true);
        SetInstruction("Ji: \u0414\u0443\u0433\u0430\u0430\u0440\u044B\u0433 \u0441\u0430\u043D\u0430\u0436 \u0431\u0438\u0447\u043D\u044D \u04AF\u04AF!");
    }

    private void OnSubmit()
    {
        string answer = answerInput.text.Trim().Replace(" ", "").Replace("-", "");
        string correct = PHONE_NUMBER.Replace(" ", "").Replace("-", "");

        int wrongDigits = 0;
        int minLen = Mathf.Min(answer.Length, correct.Length);
        for (int i = 0; i < minLen; i++)
        {
            if (answer[i] != correct[i])
                wrongDigits++;
        }
        wrongDigits += Mathf.Abs(answer.Length - correct.Length);

        int stars;
        if (wrongDigits == 0)
            stars = 3;
        else if (wrongDigits <= 2)
            stars = 2;
        else if (wrongDigits <= 4)
            stars = 1;
        else
        {
            // Too many wrong - show feedback and let retry
            SetInstruction("Ji: \u0411\u0443\u0440\u0443\u0443 \u0431\u0430\u0439\u043D\u0430, \u0434\u0430\u0445\u0438\u043D \u043E\u0440\u043E\u043B\u0434\u043E\u043E\u0440\u043E\u0439!");
            answerInput.text = "";
            return;
        }

        Complete(stars);
    }

    public override void Cleanup()
    {
        StopAllCoroutines();
    }
}
