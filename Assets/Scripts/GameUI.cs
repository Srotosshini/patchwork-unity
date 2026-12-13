using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// @role every menu, button and line of text
// @tune textPopSeconds:float:0.1-1:how quickly a card pops up
// Builds the menus from code. GameManager decides what is shown and what the buttons do.
public class GameUI : MonoBehaviour
{
    [SerializeField] float textPopSeconds = 0.25f;

    public Font font;

    static readonly Color Paper = new Color32(0xFD, 0xF4, 0xE1, 245);
    static readonly Color Ink = new Color32(0x54, 0x40, 0x2F, 255);
    static readonly Color Pink = new Color32(0xE8, 0xBD, 0xB5, 255);
    static readonly Color Blue = new Color32(0xB3, 0xCA, 0xD8, 255);
    static readonly Color Sage = new Color32(0xB9, 0xC9, 0xA0, 255);

    RectTransform canvas, title, hud, card;
    Text objective, hint, caption, cardTitle, cardText;
    Button[] cardButtons;
    Image captionBack;
    Sprite rounded;
    float cardShownAt;

    void Awake()
    {
        rounded = RoundedSprite();
        var root = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform);
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvas = (RectTransform)root.transform;
        if (FindFirstObjectByType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        hud = Area("HUD");
        objective = Label(Panel(hud, new Vector2(0, 1), new Vector2(40, -40), new Vector2(760, 84), Paper), "", 40);
        Label(Panel(hud, new Vector2(0, 0), new Vector2(40, 40), new Vector2(760, 64), Paper), "WASD: move    Z: undo    R: restart    Esc: menu", 32);
        hint = Label(Panel(hud, new Vector2(1, 1), new Vector2(-40, -40), new Vector2(760, 84), Blue), "", 34);

        captionBack = Panel(canvas, new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(1240, 100), Paper).GetComponent<Image>();
        caption = Label(captionBack.rectTransform, "", 46);
        title = Area("Title");

        card = Panel(canvas, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820, 470), Paper);
        cardTitle = Label(card, "", 84, new Vector2(0, 135), new Vector2(780, 110));
        cardText = Label(card, "", 42, new Vector2(0, 20), new Vector2(740, 130));
        cardButtons = new[] { MakeButton(card, Sage, new Vector2(-195, -140)), MakeButton(card, Pink, new Vector2(195, -140)) };
        HideAll();
    }

    public void HideAll()
    {
        hud.gameObject.SetActive(false);
        title.gameObject.SetActive(false);
        card.gameObject.SetActive(false);
        ShowCaption("");
    }

    public void ShowTitle(int levelsDone, int levelCount, Action play, Action<int> pickLevel)
    {
        HideAll();
        title.gameObject.SetActive(true);
        foreach (Transform old in title) Destroy(old.gameObject);
        Button playButton = MakeButton(title, Sage, new Vector2(0, -130));
        SetButton(playButton, levelsDone == 0 || levelsDone == levelCount ? "Play" : "Continue", play);
        Label(Panel(title, new Vector2(0.5f, 0.5f), new Vector2(0, 130), new Vector2(900, 64), new Color(1, 1, 1, 0)),
            "Find lost craft objects and wake them up as friends", 42);
        for (int i = 0; i < Mathf.Min(levelsDone + 1, levelCount) && levelsDone > 0; i++)
        {
            int level = i; // each button remembers its own level
            float x = (i - (Mathf.Min(levelsDone + 1, levelCount) - 1) / 2f) * 92f;
            Button button = MakeButton(title, Blue, new Vector2(x, -240), new Vector2(76, 76));
            SetButton(button, (i + 1).ToString(), () => pickLevel(level));
        }
        Label(Panel(title, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(620, 54), Paper), "by Maliha Nahiyan Srotosshini", 30);
    }

    public void ShowHud(int level, Level info)
    {
        HideAll();
        hud.gameObject.SetActive(true);
        hint.text = info.hint;
        SetObjective(level, info, false);
    }

    public void SetObjective(int level, Level info, bool hasItem)
    {
        objective.text = hasItem
            ? $"Level {level + 1}:  bring the {info.itemName} to the Creation Spot"
            : $"Level {level + 1}:  find the {info.itemName}";
    }

    public void ShowCard(string heading, string words, string first, Action onFirst, string second, Action onSecond)
    {
        card.gameObject.SetActive(true);
        cardShownAt = Time.unscaledTime;
        cardTitle.text = heading;
        cardText.text = words;
        SetButton(cardButtons[0], first, onFirst);
        SetButton(cardButtons[1], second, onSecond);
    }

    public void ShowCaption(string words)
    {
        caption.text = words;
        captionBack.gameObject.SetActive(words != "");
    }

    void Update()
    {
        float t = Mathf.Clamp01((Time.unscaledTime - cardShownAt) / textPopSeconds);
        card.localScale = Vector3.one * Mathf.SmoothStep(0.7f, 1f, t);
    }

    // ---------- Small builders ----------

    RectTransform Area(string name)
    {
        var area = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        area.SetParent(canvas, false);
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = area.offsetMax = Vector2.zero;
        return area;
    }

    // "corner" is both where it's attached and its own corner: (0, 1) is the top left.
    RectTransform Panel(RectTransform parent, Vector2 corner, Vector2 position, Vector2 size, Color color)
    {
        var image = new GameObject("Panel", typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.sprite = rounded;
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;
        RectTransform rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = corner;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    Text Label(RectTransform parent, string words, int size, Vector2 position = default, Vector2 area = default)
    {
        var text = new GameObject("Text", typeof(Text)).GetComponent<Text>();
        text.transform.SetParent(parent, false);
        text.font = font;
        text.fontSize = size;
        text.color = Ink;
        text.text = words;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        text.resizeTextForBestFit = true; // long lines get smaller instead of spilling out
        text.resizeTextMaxSize = size;
        text.resizeTextMinSize = 16;
        text.rectTransform.anchoredPosition = position;
        text.rectTransform.sizeDelta = area == default ? parent.sizeDelta - new Vector2(36, 10) : area;
        return text;
    }

    Button MakeButton(RectTransform parent, Color color, Vector2 position, Vector2? size = null)
    {
        RectTransform rect = Panel(parent, new Vector2(0.5f, 0.5f), position, size ?? new Vector2(350, 100), color);
        rect.GetComponent<Image>().raycastTarget = true;
        Label(rect, "", 48);
        return rect.gameObject.AddComponent<Button>();
    }

    static void SetButton(Button button, string words, Action onClick)
    {
        button.GetComponentInChildren<Text>().text = words;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());
    }

    // A white square with round corners, stretched to make every card and button.
    static Sprite RoundedSprite()
    {
        const int size = 64, radius = 26;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius), 0f);
                float dy = Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius), 0f);
                texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f)));
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one / 2f, 100, 0, SpriteMeshType.FullRect, Vector4.one * (radius + 2));
    }
}
