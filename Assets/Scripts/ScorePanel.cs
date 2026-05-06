using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using System.Collections;

public class ScorePanel : MonoBehaviour
{
    [Header("UI References")]
    public Transform scoreListContainer;
    public Button closeButton;
    public GameObject menuPanel;
    public TextMeshProUGUI titleText;

    [Header("Settings")]
    private string apiUrl = "http://localhost:5000/api/menu/scores";

    // Couleurs YAMBO
    private Color gold = new Color(1f, 0.84f, 0f, 1f);
    private Color silver = new Color(0.75f, 0.75f, 0.75f, 1f);
    private Color bronze = new Color(0.8f, 0.5f, 0.2f, 1f);
    private Color bgDark = new Color(0.04f, 0.07f, 0.14f, 1f); // alpha 1 pas 0.97
    private Color bgRow1 = new Color(0.08f, 0.12f, 0.24f, 1f);
    private Color bgRow2 = new Color(0.06f, 0.09f, 0.19f, 1f);
    private Color bgHeader = new Color(0.10f, 0.15f, 0.32f, 1f);
    private Color bgGold = new Color(0.20f, 0.16f, 0.02f, 1f);
    private Color accentLine = new Color(0.96f, 0.77f, 0.08f, 1f);
    private Color textWhite = new Color(0.88f, 0.92f, 1f, 1f);
    private Color textMuted = new Color(0.45f, 0.55f, 0.75f, 1f);

    void Awake()
    {
        // Forcer le fond du panel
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

            // Style du bouton Close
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

        // Titre
        if (titleText != null)
        {
            titleText.text = "🏆 CLASSEMENT TOP 10";
            titleText.color = gold;
            titleText.fontStyle = FontStyles.Bold;
        }
    }

    void OnEnable()
    {
        StartCoroutine(LoadScores());
    }

    IEnumerator LoadScores()
    {
        // Vider la liste
        foreach (Transform child in scoreListContainer)
            Destroy(child.gameObject);

        // Message de chargement
        CreateLoadingRow();

        UnityWebRequest request = UnityWebRequest.Get(apiUrl);
        request.timeout = 10;
        yield return request.SendWebRequest();

        // Vider à nouveau après réponse
        foreach (Transform child in scoreListContainer)
            Destroy(child.gameObject);

        if (request.result == UnityWebRequest.Result.Success)
        {
            string json = request.downloadHandler.text;
            Debug.Log("Scores reçus: " + json);

            string wrapped = "{\"items\":" + json + "}";
            ScoreListWrapper wrapper = JsonUtility.FromJson<ScoreListWrapper>(wrapped);

            if (wrapper != null && wrapper.items != null && wrapper.items.Length > 0)
            {
                CreateHeader();
                CreateSeparator(accentLine, 2f);

                int rank = 1;
                foreach (ScoreEntry e in wrapper.items)
                {
                    CreateRow(rank, e.playerName, e.bestScore);
                    rank++;
                    if (rank > 10) break;
                }
            }
            else
            {
                CreateEmptyRow("Aucun score disponible");
            }
        }
        else
        {
            Debug.LogError("Erreur API: " + request.error);
            CreateEmptyRow("Impossible de charger les scores");
        }
    }

    // ─── Ligne de chargement ───────────────────────────────────────────────
    void CreateLoadingRow()
    {
        GameObject row = MakeRow(bgRow1, 60);
        MakeCell(row, "Chargement...", 0, textMuted, TextAlignmentOptions.Center, false, true);
    }

    void CreateEmptyRow(string msg)
    {
        GameObject row = MakeRow(bgRow1, 60);
        MakeCell(row, msg, 0, new Color(0.9f, 0.3f, 0.3f, 1f), TextAlignmentOptions.Center, false, true);
    }

    // ─── En-tête ──────────────────────────────────────────────────────────
    void CreateHeader()
    {
        GameObject row = MakeRow(bgHeader, 42);
        AddLeftAccent(row, accentLine);
        MakeCell(row, "#", 55, gold, TextAlignmentOptions.Center, true);
        MakeCell(row, "PLAYER", 0, gold, TextAlignmentOptions.Left, true, true);
        MakeCell(row, "BEST SCORE", 175, gold, TextAlignmentOptions.Right, true);
    }
    // ─── Ligne joueur ─────────────────────────────────────────────────────
    void CreateRow(int rank, string name, int score)
    {
        bool isTop3 = rank <= 3;
        Color bg = rank == 1 ? bgGold : rank % 2 == 0 ? bgRow2 : bgRow1;
        GameObject row = MakeRow(bg, isTop3 ? 60 : 52);

        if (rank == 1) AddLeftAccent(row, gold);
        else if (rank == 2) AddLeftAccent(row, silver);
        else if (rank == 3) AddLeftAccent(row, bronze);

        Color rankColor = rank == 1 ? gold : rank == 2 ? silver : rank == 3 ? bronze : textMuted;

        // Pas d'emojis — texte simple uniquement
        string rankStr = rank == 1 ? "1ST" : rank == 2 ? "2ND" : rank == 3 ? "3RD" : rank + ".";
        Color txtCol = isTop3 ? textWhite : new Color(0.78f, 0.85f, 0.95f, 1f);
        int fsize = isTop3 ? 20 : 17;

        MakeCell(row, rankStr, 55, rankColor, TextAlignmentOptions.Center, isTop3, false, fsize);
        MakeCell(row, name, 0, txtCol, TextAlignmentOptions.Left, isTop3, true, fsize);
        MakeCell(row, FormatScore(score), 175, rankColor, TextAlignmentOptions.Right, isTop3, false, fsize);
    }

    // ─── Séparateur ───────────────────────────────────────────────────────
    void CreateSeparator(Color color, float height)
    {
        GameObject sep = new GameObject("Separator");
        sep.transform.SetParent(scoreListContainer, false);

        RectTransform rt = sep.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0, height);

        Image img = sep.AddComponent<Image>();
        img.color = color;

        LayoutElement le = sep.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.flexibleWidth = 1;
    }

    // ─── Accent vertical gauche ───────────────────────────────────────────
    void AddLeftAccent(GameObject row, Color color)
    {
        GameObject accent = new GameObject("Accent");
        accent.transform.SetParent(row.transform, false);

        RectTransform rt = accent.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(4, 0);

        Image img = accent.AddComponent<Image>();
        img.color = color;

        LayoutElement le = accent.AddComponent<LayoutElement>();
        le.preferredWidth = 4;
        le.minWidth = 4;
        le.flexibleHeight = 1;
    }

    // ─── Fabrique une ligne ───────────────────────────────────────────────
    GameObject MakeRow(Color color, float height)
    {
        GameObject row = new GameObject("Row");
        row.transform.SetParent(scoreListContainer, false);

        RectTransform rt = row.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0, height);

        Image img = row.AddComponent<Image>();
        img.color = color;

        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(8, 15, 4, 4);
        hlg.spacing = 8;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;

        LayoutElement le = row.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.flexibleWidth = 1;

        return row;
    }

    // ─── Fabrique une cellule texte ───────────────────────────────────────
    void MakeCell(GameObject parent, string text, float width, Color color,
               TextAlignmentOptions align, bool bold,
               bool flexible = false, int fontSize = 18)
    {
        GameObject obj = new GameObject(text == "" ? "Cell" : text);
        obj.transform.SetParent(parent.transform, false);

        LayoutElement le = obj.AddComponent<LayoutElement>();
        if (flexible) { le.flexibleWidth = 1; }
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
        yield return null; // 2 frames pour être sûr
        if (txt != null)
        {
            txt.color = new Color(color.r, color.g, color.b, 1f);
            txt.faceColor = new Color32(
                (byte)(color.r * 255),
                (byte)(color.g * 255),
                (byte)(color.b * 255),
                255);
        }
    }

    // ─── Formatage score ──────────────────────────────────────────────────
    string FormatScore(int score)
    {
        if (score >= 1000000) return (score / 1000000f).ToString("0.#") + "M";
        if (score >= 1000) return (score / 1000f).ToString("0.#") + "K";
        return score.ToString();
    }

    // ─── Modèles JSON ─────────────────────────────────────────────────────
    [System.Serializable]
    public class ScoreEntry
    {
        public string playerName;
        public int bestScore;
    }

    [System.Serializable]
    public class ScoreListWrapper
    {
        public ScoreEntry[] items;
    }
}