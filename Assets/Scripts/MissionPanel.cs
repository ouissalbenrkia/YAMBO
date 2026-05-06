using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using System.Collections;

public class MissionPanel : MonoBehaviour
{
    [Header("UI References")]
    public Transform missionListContainer;
    public Button closeButton;
    public GameObject menuPanel;

    private string apiUrl = "http://localhost:5000/api/missions";

    private Color bgDark = new Color(0.04f, 0.07f, 0.14f, 1f);
    private Color bgRow1 = new Color(0.08f, 0.12f, 0.24f, 1f);
    private Color bgRow2 = new Color(0.06f, 0.09f, 0.19f, 1f);
    private Color bgHeader = new Color(0.10f, 0.15f, 0.32f, 1f);
    private Color gold = new Color(1f, 0.84f, 0f, 1f);
    private Color accentLine = new Color(0.96f, 0.77f, 0.08f, 1f);
    private Color textWhite = new Color(0.88f, 0.92f, 1f, 1f);
    private Color textMuted = new Color(0.45f, 0.55f, 0.75f, 1f);

    // Couleurs par statut
    private Color colorAvailable = new Color(0.2f, 0.8f, 0.3f, 1f); // vert
    private Color colorCompleted = new Color(0.96f, 0.77f, 0.08f, 1f); // or
    private Color colorLocked = new Color(0.5f, 0.5f, 0.6f, 1f); // gris

    // Couleurs par type
    private Color colorCombat = new Color(0.9f, 0.3f, 0.3f, 1f); // rouge
    private Color colorExplore = new Color(0.3f, 0.7f, 0.9f, 1f); // bleu
    private Color colorCollect = new Color(0.6f, 0.9f, 0.3f, 1f); // vert

    void Awake()
    {
        Image panelBg = GetComponent<Image>();
        if (panelBg == null) panelBg = gameObject.AddComponent<Image>();
        panelBg.color = bgDark;

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
                if (menuPanel != null) menuPanel.SetActive(true);
            });

            Image btnImg = closeButton.GetComponent<Image>();
            if (btnImg != null) btnImg.color = new Color(0.7f, 0.1f, 0.1f, 1f);

            TextMeshProUGUI btnTxt = closeButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnTxt != null)
            {
                btnTxt.text = "CLOSE";
                btnTxt.color = Color.white;
                btnTxt.fontSize = 16;
                btnTxt.fontStyle = FontStyles.Bold;
            }
        }
    }

    void OnEnable()
    {
        StartCoroutine(LoadMissions());
    }

    IEnumerator LoadMissions()
    {
        foreach (Transform child in missionListContainer)
            Destroy(child.gameObject);

        CreateMessageRow("Loading...", textMuted);

        UnityWebRequest request = UnityWebRequest.Get(apiUrl);
        request.timeout = 10;
        yield return request.SendWebRequest();

        foreach (Transform child in missionListContainer)
            Destroy(child.gameObject);

        if (request.result == UnityWebRequest.Result.Success)
        {
            string json = request.downloadHandler.text;
            Debug.Log("Missions JSON recu: " + json);

            // Wrap pour JsonUtility qui ne gere pas les tableaux racine
            string wrapped = "{\"items\":" + json + "}";

            try
            {
                MissionListWrapper wrapper = JsonUtility.FromJson<MissionListWrapper>(wrapped);

                if (wrapper != null && wrapper.items != null && wrapper.items.Length > 0)
                {
                    Debug.Log("Nombre de missions: " + wrapper.items.Length);
                    foreach (MissionEntry m in wrapper.items)
                        CreateRow(m);
                }
                else
                {
                    Debug.LogWarning("Wrapper null ou vide. JSON recu: " + json);
                    CreateMessageRow("No missions available", textMuted);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Erreur parsing JSON: " + e.Message + " | JSON: " + json);
                CreateMessageRow("Erreur parsing donnees", new Color(0.9f, 0.3f, 0.3f, 1f));
            }
        }
        else
        {
            Debug.LogError("Mission API error: " + request.error + " | Code: " + request.responseCode);
            CreateMessageRow("Failed to load missions", new Color(0.9f, 0.3f, 0.3f, 1f));
        }
    }

    void CreateHeader()
    {
        GameObject row = MakeRow(bgHeader, 42);
        MakeCell(row, "TYPE", 80, gold, TextAlignmentOptions.Center, true);
        MakeCell(row, "MISSION", 0, gold, TextAlignmentOptions.Left, true, true);
        MakeCell(row, "REWARD", 90, gold, TextAlignmentOptions.Center, true);
        MakeCell(row, "STATUS", 110, gold, TextAlignmentOptions.Center, true);
    }

    void CreateRow(MissionEntry m)
    {
        // Carte principale
        GameObject card = new GameObject("Card_" + m.id);
        card.transform.SetParent(missionListContainer, false);

        RectTransform cardRt = card.AddComponent<RectTransform>();
        cardRt.sizeDelta = new Vector2(0, 100);

        Image cardImg = card.AddComponent<Image>();
        cardImg.color = m.id % 2 == 0 ? bgRow2 : bgRow1;

        LayoutElement cardLe = card.AddComponent<LayoutElement>();
        cardLe.preferredHeight = 100;
        cardLe.flexibleWidth = 1;

        // Accent gauche couleur type
        Color typeColor = m.type == "combat" ? colorCombat
                        : m.type == "explore" ? colorExplore
                        : colorCollect;

        GameObject accent = new GameObject("Accent");
        accent.transform.SetParent(card.transform, false);
        RectTransform acRt = accent.AddComponent<RectTransform>();
        acRt.anchorMin = new Vector2(0, 0);
        acRt.anchorMax = new Vector2(0, 1);
        acRt.offsetMin = new Vector2(0, 0);
        acRt.offsetMax = new Vector2(6, 0);
        Image acImg = accent.AddComponent<Image>();
        acImg.color = typeColor;

        // Contenu vertical (titre + description)
        GameObject content = new GameObject("Content");
        content.transform.SetParent(card.transform, false);
        RectTransform contRt = content.AddComponent<RectTransform>();
        contRt.anchorMin = new Vector2(0, 0);
        contRt.anchorMax = new Vector2(0.65f, 1);
        contRt.offsetMin = new Vector2(18, 8);
        contRt.offsetMax = new Vector2(0, -8);

        VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.MiddleLeft;
        vlg.childForceExpandWidth = false;
        vlg.childForceExpandHeight = false;
        vlg.spacing = 4;

        // Badge type
        GameObject badge = new GameObject("Badge");
        badge.transform.SetParent(content.transform, false);
        LayoutElement badgeLe = badge.AddComponent<LayoutElement>();
        badgeLe.preferredHeight = 20;
        badgeLe.preferredWidth = 80;
        badgeLe.flexibleWidth = 0;
        Image badgeImg = badge.AddComponent<Image>();
        badgeImg.color = new Color(typeColor.r, typeColor.g, typeColor.b, 0.25f);
        // Texte badge
        GameObject badgeTxt = new GameObject("BadgeText");
        badgeTxt.transform.SetParent(badge.transform, false);
        RectTransform bTxtRt = badgeTxt.AddComponent<RectTransform>();
        bTxtRt.anchorMin = Vector2.zero;
        bTxtRt.anchorMax = Vector2.one;
        bTxtRt.offsetMin = new Vector2(6, 0);
        bTxtRt.offsetMax = new Vector2(-6, 0);
        TextMeshProUGUI bTxt = badgeTxt.AddComponent<TextMeshProUGUI>();
        bTxt.text = m.type.ToUpper();
        bTxt.fontSize = 11;
        bTxt.fontStyle = FontStyles.Bold;
        bTxt.alignment = TextAlignmentOptions.MidlineLeft;
        bTxt.raycastTarget = false;
        StartCoroutine(ForceColor(bTxt, typeColor));

        // Titre mission
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(content.transform, false);
        LayoutElement titleLe = titleObj.AddComponent<LayoutElement>();
        titleLe.preferredHeight = 26;
        TextMeshProUGUI titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
        titleTmp.text = m.title;
        titleTmp.fontSize = 17;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.overflowMode = TextOverflowModes.Ellipsis;
        titleTmp.raycastTarget = false;
        StartCoroutine(ForceColor(titleTmp, textWhite));

        // Description
        GameObject descObj = new GameObject("Desc");
        descObj.transform.SetParent(content.transform, false);
        LayoutElement descLe = descObj.AddComponent<LayoutElement>();
        descLe.preferredHeight = 22;
        TextMeshProUGUI descTmp = descObj.AddComponent<TextMeshProUGUI>();
        descTmp.text = m.description;
        descTmp.fontSize = 12;
        descTmp.overflowMode = TextOverflowModes.Ellipsis;
        descTmp.raycastTarget = false;
        StartCoroutine(ForceColor(descTmp, textMuted));

        // Panel droit (reward + status)
        GameObject right = new GameObject("Right");
        right.transform.SetParent(card.transform, false);
        RectTransform rightRt = right.AddComponent<RectTransform>();
        rightRt.anchorMin = new Vector2(0.65f, 0);
        rightRt.anchorMax = new Vector2(1f, 1);
        rightRt.offsetMin = new Vector2(0, 8);
        rightRt.offsetMax = new Vector2(-12, -8);

        VerticalLayoutGroup rvlg = right.AddComponent<VerticalLayoutGroup>();
        rvlg.childAlignment = TextAnchor.MiddleCenter;
        rvlg.childForceExpandWidth = false;
        rvlg.childForceExpandHeight = false;
        rvlg.spacing = 6;

        // Reward
        Color statusColor = m.status == "completed" ? colorCompleted
                          : m.status == "locked" ? colorLocked
                          : colorAvailable;
        string statusLabel = m.status == "completed" ? "COMPLETED"
                           : m.status == "locked" ? "LOCKED"
                           : "ACTIVE";

        GameObject rewardObj = new GameObject("Reward");
        rewardObj.transform.SetParent(right.transform, false);
        LayoutElement rewLe = rewardObj.AddComponent<LayoutElement>();
        rewLe.preferredHeight = 30;
        TextMeshProUGUI rewTmp = rewardObj.AddComponent<TextMeshProUGUI>();
        rewTmp.text = "+" + m.reward + " pts";
        rewTmp.fontSize = 18;
        rewTmp.fontStyle = FontStyles.Bold;
        rewTmp.alignment = TextAlignmentOptions.Center;
        rewTmp.raycastTarget = false;
        StartCoroutine(ForceColor(rewTmp, gold));

        // Status badge
        GameObject statusObj = new GameObject("Status");
        statusObj.transform.SetParent(right.transform, false);
        LayoutElement statLe = statusObj.AddComponent<LayoutElement>();
        statLe.preferredHeight = 24;
        statLe.preferredWidth = 100;
        statLe.flexibleWidth = 0;
        Image statImg = statusObj.AddComponent<Image>();
        statImg.color = new Color(statusColor.r, statusColor.g, statusColor.b, 0.2f);

        GameObject statusTxtObj = new GameObject("StatusText");
        statusTxtObj.transform.SetParent(statusObj.transform, false);
        RectTransform sTxtRt = statusTxtObj.AddComponent<RectTransform>();
        sTxtRt.anchorMin = Vector2.zero;
        sTxtRt.anchorMax = Vector2.one;
        sTxtRt.offsetMin = Vector2.zero;
        sTxtRt.offsetMax = Vector2.zero;
        TextMeshProUGUI sTmp = statusTxtObj.AddComponent<TextMeshProUGUI>();
        sTmp.text = statusLabel;
        sTmp.fontSize = 12;
        sTmp.fontStyle = FontStyles.Bold;
        sTmp.alignment = TextAlignmentOptions.Center;
        sTmp.raycastTarget = false;
        StartCoroutine(ForceColor(sTmp, statusColor));
    }

    void CreateMessageRow(string msg, Color color)
    {
        GameObject row = MakeRow(bgRow1, 60);
        MakeCell(row, msg, 0, color, TextAlignmentOptions.Center, false, true);
    }

    void CreateSeparator(Color color, float height)
    {
        GameObject sep = new GameObject("Sep");
        sep.transform.SetParent(missionListContainer, false);
        RectTransform rt = sep.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0, height);
        Image img = sep.AddComponent<Image>();
        img.color = color;
        LayoutElement le = sep.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.flexibleWidth = 1;
    }

    GameObject MakeRow(Color color, float height)
    {
        GameObject row = new GameObject("Row");
        row.transform.SetParent(missionListContainer, false);
        RectTransform rt = row.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0, height);
        Image img = row.AddComponent<Image>();
        img.color = color;
        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(10, 15, 4, 4);
        hlg.spacing = 8;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.flexibleWidth = 1;
        return row;
    }

    void MakeCell(GameObject parent, string text, float width, Color color,
                  TextAlignmentOptions align, bool bold,
                  bool flexible = false, int fontSize = 16)
    {
        GameObject obj = new GameObject(text == "" ? "Cell" : text);
        obj.transform.SetParent(parent.transform, false);
        LayoutElement le = obj.AddComponent<LayoutElement>();
        if (flexible) le.flexibleWidth = 1;
        else { le.preferredWidth = width; le.minWidth = width; }
        TextMeshProUGUI txt = obj.AddComponent<TextMeshProUGUI>();
        txt.text = text;
        txt.fontSize = fontSize;
        txt.alignment = align;
        txt.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        txt.overflowMode = TextOverflowModes.Ellipsis;
        txt.raycastTarget = false;
        txt.enableVertexGradient = false;
        txt.colorGradientPreset = null;
        txt.color = new Color(color.r, color.g, color.b, 1f);
        StartCoroutine(ForceColor(txt, color));
    }

    IEnumerator ForceColor(TextMeshProUGUI txt, Color color)
    {
        yield return null;
        yield return null;
        if (txt != null)
        {
            txt.color = new Color(color.r, color.g, color.b, 1f);
            txt.faceColor = new Color32(
                (byte)(color.r * 255),
                (byte)(color.g * 255),
                (byte)(color.b * 255), 255);
        }
    }

    [System.Serializable]
    public class MissionEntry
    {
        public int id;
        public string title;
        public string description;
        public int reward;
        public string type;
        public string status;
    }

    [System.Serializable]
    public class MissionListWrapper
    {
        public MissionEntry[] items;
    }
}