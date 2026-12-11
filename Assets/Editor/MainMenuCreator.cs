#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Events;

/// <summary>
/// Editor tool: builds the whole main menu as normal objects in your scene.
/// Put this file in a folder named "Editor" (Assets/Editor/MainMenuCreator.cs).
/// Then use the top menu:  Tools > Create Main Menu
/// </summary>
public static class MainMenuCreator
{
    [MenuItem("Tools/Create Main Menu")]
    public static void Create()
    {
        // ----- Canvas -----
        GameObject canvasGO = new GameObject("MainMenuCanvas", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(canvasGO, "Create Main Menu");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // Script with the button actions
        MainMenu menu = canvasGO.AddComponent<MainMenu>();

        // ----- Background -----
        GameObject bg = NewUI("Background", canvasGO.transform);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.08f, 0.09f, 0.14f, 1f);
        Stretch(bg.GetComponent<RectTransform>());

        // ----- Title -----
        GameObject title = NewUI("Title", canvasGO.transform);
        Text titleText = title.AddComponent<Text>();
        SetupText(titleText, "MY GAME", 90, Color.white);
        titleText.fontStyle = FontStyle.Bold;
        Place(title.GetComponent<RectTransform>(), new Vector2(1000, 150), new Vector2(0, 220));

        // ----- Buttons -----
        Button newGame = NewButton("NewGameButton", "New Game", new Vector2(0, 30), canvasGO.transform);
        Button exit = NewButton("ExitButton", "Exit", new Vector2(0, -80), canvasGO.transform);

        // Wire clicks so they are saved in the scene (visible in the Inspector)
        UnityEventTools.AddPersistentListener(newGame.onClick, menu.NewGame);
        UnityEventTools.AddPersistentListener(exit.onClick, menu.ExitGame);

        // ----- EventSystem (needed for clicks) -----
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
        }

        Selection.activeGameObject = canvasGO;
    }

    // ---------- helpers ----------

    static Button NewButton(string name, string label, Vector2 pos, Transform parent)
    {
        GameObject go = NewUI(name, parent);
        Place(go.GetComponent<RectTransform>(), new Vector2(320, 70), pos);

        Image img = go.AddComponent<Image>();
        img.color = Color.white;

        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock c = btn.colors;
        c.normalColor = new Color(0.20f, 0.45f, 0.90f, 1f);
        c.highlightedColor = new Color(0.30f, 0.55f, 1f, 1f);
        c.pressedColor = new Color(0.12f, 0.30f, 0.70f, 1f);
        c.selectedColor = c.highlightedColor;
        btn.colors = c;

        GameObject textGO = NewUI("Text", go.transform);
        Text t = textGO.AddComponent<Text>();
        SetupText(t, label, 32, Color.white);
        Stretch(textGO.GetComponent<RectTransform>());
        return btn;
    }

    static GameObject NewUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    static void Place(RectTransform r, Vector2 size, Vector2 pos)
    {
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.sizeDelta = size;
        r.anchoredPosition = pos;
    }

    static void SetupText(Text t, string content, int size, Color color)
    {
        t.text = content;
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.raycastTarget = false;
    }
}
#endif
