using PurrNet.Cheetah.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OnlineMenuUI : MonoBehaviour
{
    [Header("Optional Manual Wiring (auto-built from MainMenu style if null)")]
    [SerializeField] private GameObject onlinePanel;
    [SerializeField] private Button openOnlineButton;
    [SerializeField] private Button hostButton;
    [SerializeField] private Button joinButton;
    [SerializeField] private Button inviteButton;
    [SerializeField] private Button copyCodeButton;
    [SerializeField] private Button leaveButton;
    [SerializeField] private Button localButton;
    [SerializeField] private Button backButton;
    [SerializeField] private TMP_InputField codeInput;
    [SerializeField] private TMP_Text statusText;

    private GameObject mainMenuRef;
    private GameObject joinRow;
    private GameObject sessionActionsRow;
    private bool initialized;

    public bool IsOpen => onlinePanel != null && onlinePanel.activeSelf;

    public void SetOnlineButtonVisible(bool visible)
    {
        if (openOnlineButton != null)
            openOnlineButton.gameObject.SetActive(visible);
    }

    public void Initialize(GameObject mainMenu, GameObject buttonTemplate)
    {
        if (initialized) return;
        initialized = true;
        mainMenuRef = mainMenu;

        if (mainMenuRef == null)
        {
            Debug.LogWarning("[OnlineMenuUI] MainMenu reference is missing.");
            return;
        }

        SetupMainMenuButtonsLayout(buttonTemplate);
        SetupConfigMenuHorizontalLayouts();

        if (onlinePanel == null)
        {
            BuildFromExistingMenuStyle(buttonTemplate);
        }

        WireButtons();

        if (SteamLobbyManager.Instance != null)
            SteamLobbyManager.Instance.OnStateChanged += RefreshUI;

        RefreshUI();
    }

    private void OnDestroy()
    {
        if (SteamLobbyManager.Instance != null)
            SteamLobbyManager.Instance.OnStateChanged -= RefreshUI;
    }

    private void Update()
    {
        if (IsOpen)
            RefreshStatusText();
    }

    public void OpenOnlineMenu()
    {
        if (mainMenuRef != null) mainMenuRef.SetActive(false);
        if (onlinePanel != null) onlinePanel.SetActive(true);
        RefreshUI();
    }

    public void CloseOnlineMenu()
    {
        if (onlinePanel != null) onlinePanel.SetActive(false);
        if (mainMenuRef != null) mainMenuRef.SetActive(true);
    }

    private void SetupMainMenuButtonsLayout(GameObject buttonTemplate)
    {
        Transform existingCol = mainMenuRef.transform.Find("MenuButtonsColumn");
        GameObject columnObj;
        if (existingCol != null)
        {
            columnObj = existingCol.gameObject;
        }
        else
        {
            columnObj = new GameObject("MenuButtonsColumn", typeof(RectTransform), typeof(VerticalLayoutGroup));
            columnObj.transform.SetParent(mainMenuRef.transform, false);
        }

        var colRt = columnObj.GetComponent<RectTransform>();
        colRt.anchorMin = new Vector2(0.5f, 0.5f);
        colRt.anchorMax = new Vector2(0.5f, 0.5f);
        colRt.pivot = new Vector2(0.5f, 1f);
        colRt.anchoredPosition = new Vector2(-493f, 100f);
        colRt.sizeDelta = new Vector2(414.5f, 440f);

        var vlg = columnObj.GetComponent<VerticalLayoutGroup>();
        vlg.spacing = 18f;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        if (openOnlineButton == null && buttonTemplate != null)
        {
            Transform existingOnline = columnObj.transform.Find("OnlineButton") ?? mainMenuRef.transform.Find("OnlineButton");
            GameObject btnObj;
            if (existingOnline != null)
            {
                btnObj = existingOnline.gameObject;
            }
            else
            {
                btnObj = Instantiate(buttonTemplate, columnObj.transform);
                btnObj.name = "OnlineButton";
            }
            btnObj.SetActive(true);
            SetButtonLabel(btnObj, "ONLINE");
            openOnlineButton = btnObj.GetComponent<Button>();
            if (openOnlineButton != null)
                openOnlineButton.onClick = new Button.ButtonClickedEvent();
        }

        string[] order =
        {
            "OnlineButton",
            "EditorButton",
            "InGameButton",
            "ForceStop",
            "CreditButton",
            "QuitButton"
        };

        foreach (string btnName in order)
        {
            Transform found = columnObj.transform.Find(btnName) ?? mainMenuRef.transform.Find(btnName);
            if (found == null) continue;

            found.SetParent(columnObj.transform, false);
            found.SetAsLastSibling();
            found.localScale = Vector3.one;

            var le = found.GetComponent<LayoutElement>() ?? found.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 72.33f;
            le.minHeight = 64f;
        }
    }

    private void SetupConfigMenuHorizontalLayouts()
    {
        Transform grid = mainMenuRef.transform.Find("ConfigMenu/ParametersGridLayout");
        if (grid == null) return;

        for (int i = 0; i < grid.childCount; i++)
        {
            Transform child = grid.GetChild(i);
            if (!child.name.EndsWith("Container")) continue;
            if (child.GetComponent<HorizontalLayoutGroup>() != null) continue;

            var hlg = child.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
        }
    }

    private void WireButtons()
    {
        if (openOnlineButton != null)
        {
            openOnlineButton.onClick.RemoveAllListeners();
            openOnlineButton.onClick.AddListener(OpenOnlineMenu);
        }
        if (hostButton != null)
        {
            hostButton.onClick.RemoveAllListeners();
            hostButton.onClick.AddListener(() =>
            {
                EnsureLobbyManager();
                SteamLobbyManager.Instance.HostGame();
                RefreshUI();
            });
        }
        if (joinButton != null)
        {
            joinButton.onClick.RemoveAllListeners();
            joinButton.onClick.AddListener(() =>
            {
                EnsureLobbyManager();
                string code = codeInput != null ? codeInput.text : "";
                SteamLobbyManager.Instance.JoinByCode(code);
                RefreshUI();
            });
        }
        if (inviteButton != null)
        {
            inviteButton.onClick.RemoveAllListeners();
            inviteButton.onClick.AddListener(() =>
            {
                EnsureLobbyManager();
                SteamLobbyManager.Instance.OpenSteamInviteOverlay();
            });
        }
        if (copyCodeButton != null)
        {
            copyCodeButton.onClick.RemoveAllListeners();
            copyCodeButton.onClick.AddListener(() =>
            {
                EnsureLobbyManager();
                SteamLobbyManager.Instance.CopyRoomCode();
                RefreshUI();
            });
        }
        if (leaveButton != null)
        {
            leaveButton.onClick.RemoveAllListeners();
            leaveButton.onClick.AddListener(() =>
            {
                EnsureLobbyManager();
                SteamLobbyManager.Instance.LeaveGame();
                RefreshUI();
            });
        }
        if (localButton != null)
        {
            localButton.onClick.RemoveAllListeners();
            localButton.onClick.AddListener(() =>
            {
                EnsureLobbyManager();
                SteamLobbyManager.Instance.LeaveGame();
                CloseOnlineMenu();
                if (HUDManager.Instance != null && HUDManager.Instance.IsPaused)
                    HUDManager.Instance.TogglePause();
            });
        }
        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(CloseOnlineMenu);
        }
    }

    private void EnsureLobbyManager()
    {
        if (SteamManager.Instance == null)
        {
            var go = new GameObject("SteamManager");
            go.AddComponent<SteamManager>();
        }
        if (SteamLobbyManager.Instance == null)
        {
            var go = new GameObject("SteamLobbyManager");
            go.AddComponent<SteamLobbyManager>();
            SteamLobbyManager.Instance.OnStateChanged += RefreshUI;
        }
    }

    private void RefreshUI()
    {
        var lobby = SteamLobbyManager.Instance;
        bool isOnline = SteamLobbyManager.IsOnlineSession;
        bool hasRoom = (lobby != null && !string.IsNullOrEmpty(lobby.CurrentRoomCode))
            || (PurrRunner.current != null && !string.IsNullOrEmpty(PurrRunner.current.room));
        bool canInvite = isOnline && lobby != null && lobby.IsHosting && lobby.HasSteamLobby && SteamManager.Initialized;

        if (hostButton != null) hostButton.gameObject.SetActive(!isOnline);
        if (joinRow != null) joinRow.SetActive(!isOnline);
        else
        {
            if (joinButton != null) joinButton.gameObject.SetActive(!isOnline);
            if (codeInput != null) codeInput.gameObject.SetActive(!isOnline);
        }

        if (sessionActionsRow != null) sessionActionsRow.SetActive(canInvite || hasRoom);
        if (inviteButton != null) inviteButton.gameObject.SetActive(canInvite);
        if (copyCodeButton != null) copyCodeButton.gameObject.SetActive(hasRoom);
        if (leaveButton != null) leaveButton.gameObject.SetActive(isOnline);

        RefreshStatusText();
    }

    private void RefreshStatusText()
    {
        if (statusText == null) return;

        var runner = PurrRunner.current;
        var lobby = SteamLobbyManager.Instance;

        if (runner != null && runner.running && runner.state == PurrSessionState.Connected)
        {
            var s = runner.status;
            string room = !string.IsNullOrEmpty(runner.room) ? runner.room : (lobby != null ? lobby.CurrentRoomCode : "");
            if (s.server != 0 && s.open != 0)
                statusText.text = !string.IsNullOrEmpty(room) ? $"HOSTING | CODE: {room}" : "HOSTING...";
            else if (s.server == 0)
                statusText.text = $"IN MATCH ({s.pingMs} ms) | {room}";
            else
                statusText.text = lobby != null ? lobby.StatusMessage : "LOCAL MODE";
            return;
        }

        statusText.text = lobby != null ? lobby.StatusMessage : "LOCAL MODE";
    }

    private void BuildFromExistingMenuStyle(GameObject buttonTemplate)
    {
        TMP_FontAsset font = null;
        Sprite bgSprite = null;
        Color bgColor = new Color(0f, 0f, 0f, 0.85f);

        var mainBg = mainMenuRef.transform.Find("MainMenuBg");
        if (mainBg != null && mainBg.TryGetComponent<Image>(out var bgImg))
        {
            bgSprite = bgImg.sprite;
            bgColor = bgImg.color;
        }

        if (buttonTemplate != null)
        {
            var sampleTmp = buttonTemplate.GetComponentInChildren<TMP_Text>(true);
            if (sampleTmp != null) font = sampleTmp.font;
        }

        // Create OnlinePanel next to MainMenu under GlobalHUD canvas
        Transform parent = mainMenuRef.transform.parent;
        onlinePanel = new GameObject("OnlineMenu", typeof(RectTransform), typeof(Image));
        onlinePanel.transform.SetParent(parent, false);
        var panelRt = onlinePanel.GetComponent<RectTransform>();
        panelRt.anchorMin = Vector2.zero;
        panelRt.anchorMax = Vector2.one;
        panelRt.offsetMin = Vector2.zero;
        panelRt.offsetMax = Vector2.zero;

        var panelImg = onlinePanel.GetComponent<Image>();
        panelImg.sprite = bgSprite;
        panelImg.color = new Color(bgColor.r, bgColor.g, bgColor.b, 0.96f);

        // Vertical layout container
        var container = new GameObject("OnlineContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
        container.transform.SetParent(onlinePanel.transform, false);
        var cRt = container.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0.5f);
        cRt.anchorMax = new Vector2(0.5f, 0.5f);
        cRt.sizeDelta = new Vector2(620f, 620f);

        var vlg = container.GetComponent<VerticalLayoutGroup>();
        vlg.spacing = 20f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        // Title
        CreateLabel(container.transform, "ONLINE MULTIPLAYER", font, 42, FontStyles.Bold, Color.white, 60f);

        // Status
        statusText = CreateLabel(container.transform, "LOCAL MODE", font, 24, FontStyles.Normal, new Color(0.85f, 0.85f, 0.85f), 40f);

        // Host
        hostButton = CreateStyledButton(container.transform, buttonTemplate, "HostButton", "HOST (STEAM)", 72.33f);

        // Join row (Code input + Join button)
        joinRow = new GameObject("JoinRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        joinRow.transform.SetParent(container.transform, false);
        var joinHlg = joinRow.GetComponent<HorizontalLayoutGroup>();
        joinHlg.spacing = 16f;
        joinHlg.childAlignment = TextAnchor.MiddleCenter;
        joinHlg.childControlWidth = true;
        joinHlg.childControlHeight = true;
        joinHlg.childForceExpandWidth = false;
        joinHlg.childForceExpandHeight = true;
        joinRow.GetComponent<LayoutElement>().preferredHeight = 72.33f;

        codeInput = CreateInputField(joinRow.transform, buttonTemplate, font, "ROOM CODE...");
        var codeLe = codeInput.GetComponent<LayoutElement>() ?? codeInput.gameObject.AddComponent<LayoutElement>();
        codeLe.flexibleWidth = 1f;

        joinButton = CreateStyledButton(joinRow.transform, buttonTemplate, "JoinButton", "JOIN", 72.33f);
        var joinLe = joinButton.GetComponent<LayoutElement>() ?? joinButton.gameObject.AddComponent<LayoutElement>();
        joinLe.preferredWidth = 200f;
        joinLe.flexibleWidth = 0f;

        // Session actions row (Invite Friends + Copy Code)
        sessionActionsRow = new GameObject("SessionActionsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        sessionActionsRow.transform.SetParent(container.transform, false);
        var actionsHlg = sessionActionsRow.GetComponent<HorizontalLayoutGroup>();
        actionsHlg.spacing = 16f;
        actionsHlg.childAlignment = TextAnchor.MiddleCenter;
        actionsHlg.childControlWidth = true;
        actionsHlg.childControlHeight = true;
        actionsHlg.childForceExpandWidth = true;
        actionsHlg.childForceExpandHeight = true;
        sessionActionsRow.GetComponent<LayoutElement>().preferredHeight = 72.33f;

        inviteButton = CreateStyledButton(sessionActionsRow.transform, buttonTemplate, "InviteButton", "INVITE FRIENDS", 72.33f);
        copyCodeButton = CreateStyledButton(sessionActionsRow.transform, buttonTemplate, "CopyCodeButton", "COPY CODE", 72.33f);

        // Leave
        leaveButton = CreateStyledButton(container.transform, buttonTemplate, "LeaveButton", "LEAVE", 72.33f);

        // Local Play
        localButton = CreateStyledButton(container.transform, buttonTemplate, "LocalButton", "LOCAL PLAY", 72.33f);

        // Back
        backButton = CreateStyledButton(container.transform, buttonTemplate, "BackButton", "BACK", 72.33f);

        onlinePanel.SetActive(false);
    }

    private Button CreateStyledButton(Transform parent, GameObject template, string objName, string label, float height)
    {
        GameObject obj;
        if (template != null)
        {
            obj = Instantiate(template, parent);
            obj.name = objName;
            obj.SetActive(true);
            obj.transform.localScale = Vector3.one;
            SetButtonLabel(obj, label);
        }
        else
        {
            obj = new GameObject(objName, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            var img = obj.GetComponent<Image>();
            img.color = new Color(0.18f, 0.18f, 0.18f, 0.95f);
            CreateLabel(obj.transform, label, null, 24, FontStyles.Bold, Color.white, height);
        }

        var le = obj.GetComponent<LayoutElement>() ?? obj.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = 64f;

        var btn = obj.GetComponent<Button>();
        if (btn != null)
            btn.onClick = new Button.ButtonClickedEvent();
        return btn;
    }

    private void SetButtonLabel(GameObject buttonObj, string label)
    {
        var tmp = buttonObj.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null) tmp.text = label;
    }

    private TMP_Text CreateLabel(Transform parent, string text, TMP_FontAsset font, float size, FontStyles style, Color color, float height)
    {
        var obj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        var tmp = obj.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        if (font != null) tmp.font = font;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;

        var le = obj.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        return tmp;
    }

    private TMP_InputField CreateInputField(Transform parent, GameObject buttonTemplate, TMP_FontAsset font, string placeholderText)
    {
        var root = new GameObject("CodeInputField", typeof(RectTransform), typeof(Image), typeof(TMP_InputField), typeof(LayoutElement));
        root.transform.SetParent(parent, false);

        var img = root.GetComponent<Image>();
        if (buttonTemplate != null && buttonTemplate.TryGetComponent<Image>(out var btnImg) && btnImg.sprite != null)
        {
            img.sprite = btnImg.sprite;
            img.type = btnImg.type;
            img.color = new Color(0.12f, 0.12f, 0.12f, 0.95f);
        }
        else
        {
            img.color = new Color(0.12f, 0.12f, 0.12f, 0.95f);
        }

        var le = root.GetComponent<LayoutElement>();
        le.preferredHeight = 72.33f;

        var textArea = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
        textArea.transform.SetParent(root.transform, false);
        var taRt = textArea.GetComponent<RectTransform>();
        taRt.anchorMin = Vector2.zero;
        taRt.anchorMax = Vector2.one;
        taRt.offsetMin = new Vector2(16f, 6f);
        taRt.offsetMax = new Vector2(-16f, -6f);

        var placeholderObj = new GameObject("Placeholder", typeof(RectTransform), typeof(TextMeshProUGUI));
        placeholderObj.transform.SetParent(textArea.transform, false);
        var phTmp = placeholderObj.GetComponent<TextMeshProUGUI>();
        phTmp.text = placeholderText;
        if (font != null) phTmp.font = font;
        phTmp.fontSize = 24;
        phTmp.color = new Color(0.6f, 0.6f, 0.6f, 0.7f);
        phTmp.alignment = TextAlignmentOptions.Center;
        StretchFull(phTmp.rectTransform);

        var textObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(textArea.transform, false);
        var tTmp = textObj.GetComponent<TextMeshProUGUI>();
        if (font != null) tTmp.font = font;
        tTmp.fontSize = 26;
        tTmp.color = Color.white;
        tTmp.alignment = TextAlignmentOptions.Center;
        StretchFull(tTmp.rectTransform);

        var input = root.GetComponent<TMP_InputField>();
        input.textViewport = taRt;
        input.textComponent = tTmp;
        input.placeholder = phTmp;
        input.contentType = TMP_InputField.ContentType.Alphanumeric;
        input.characterLimit = 32;
        return input;
    }

    private void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
