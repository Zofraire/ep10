using UnityEngine;
using UnityEngine.UI;

public class GameBootstrap : MonoBehaviour
{
    void Start()
    {
        // Create main Canvas
        GameObject canvasGo = new GameObject("MainCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<GraphicRaycaster>();

        // Ensure EventSystem exists
        if (UnityEngine.EventSystems.EventSystem.current == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();

        // Create managers
        GameObject audioMgrGo = new GameObject("AudioManager");
        AudioManager audioMgr = audioMgrGo.AddComponent<AudioManager>();

        GameObject uiMgrGo = new GameObject("UIManager");
        UIManager uiMgr = uiMgrGo.AddComponent<UIManager>();
        RectTransform contentArea = uiMgr.BuildUI(canvasRect);

        GameObject gameMgrGo = new GameObject("GameManager");
        GameManager gameMgr = gameMgrGo.AddComponent<GameManager>();
        gameMgr.Initialize(contentArea);

        // Start game
        gameMgr.StartGame();
    }
}
