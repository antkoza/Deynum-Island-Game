using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    Text healthText;
    Text ammoText;

    void Awake()
    {
        var canvas = new GameObject("HUD").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.gameObject.AddComponent<CanvasScaler>();
        canvas.gameObject.AddComponent<GraphicRaycaster>();

        healthText = MakeText(canvas.transform, "health", TextAnchor.LowerLeft,
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(200, 50), new Vector2(20, 20));

        ammoText = MakeText(canvas.transform, "ammo", TextAnchor.LowerRight,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(200, 50), new Vector2(-20, 20));
    }

    void Update()
    {
        if (PlayerStats.Instance == null) return;
        healthText.text = "HP  " + PlayerStats.Instance.health + " / " + PlayerStats.Instance.maxHealth;
        ammoText.text = PlayerStats.Instance.ammo + " / " + PlayerStats.Instance.maxAmmo + "  AMMO";
    }

    Text MakeText(Transform parent, string name, TextAnchor anchor,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Vector2 offset)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = anchorMin;
        rect.sizeDelta = size;
        rect.anchoredPosition = offset;
        var text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 22;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = anchor;
        return text;
    }
}