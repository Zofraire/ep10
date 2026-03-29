using UnityEngine;

public abstract class LevelBase : MonoBehaviour
{
    protected RectTransform contentArea;

    public void Initialize(RectTransform content)
    {
        contentArea = content;
    }

    public abstract void Setup();

    public abstract void Cleanup();

    protected void Complete(int stars)
    {
        GameManager.Instance.CompleteLevel(stars);
    }

    protected void SetInstruction(string text)
    {
        UIManager.Instance.SetInstruction(text);
    }
}
