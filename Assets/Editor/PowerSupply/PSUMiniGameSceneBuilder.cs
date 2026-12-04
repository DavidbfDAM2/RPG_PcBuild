using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Genera l'escena PowerSuply, la porta de Test2 i el badge de l'escena final.
// Menu: Tools > RPG-PC > Build Power Supply Minigame
public static class PSUMiniGameSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Power_Suply/PowerSuply.unity";
    private const string WorldScenePath = "Assets/Scenes/World/Test2.unity";
    private const string DoorPrefabPath = "Assets/Prefabs/Area Exit.prefab";
    private const string TierPrefabFolder = "Assets/Prefabs/PowerSupply";
    private const string TierPrefabPath = TierPrefabFolder + "/PSUTierBadge.prefab";

    private static readonly Color BackgroundColor = new Color(0.018f, 0.028f, 0.05f, 1f);
    private static readonly Color PanelColor = new Color(0.045f, 0.065f, 0.105f, 1f);
    private static readonly Color PanelColorLight = new Color(0.07f, 0.1f, 0.16f, 1f);
    private static readonly Color AccentColor = new Color(1f, 0.78f, 0.2f, 1f);
    private static readonly Color GreenColor = new Color(0.2f, 1f, 0.45f, 1f);
    private static readonly Color TextColor = new Color(0.9f, 0.94f, 1f, 1f);
    private static readonly Color MutedColor = new Color(0.55f, 0.62f, 0.72f, 1f);

    [MenuItem("Tools/RPG-PC/Build Power Supply Minigame")]
    public static void BuildAll()
    {
        BuildScene();
        AddWorldDoor();
        CreateTierBadgePrefab();
        AddSceneToBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Debug.Log("PSU minigame built. Scene: " + ScenePath);
    }

    [MenuItem("Tools/RPG-PC/Rebuild PSU Scene Only")]
    public static void BuildSceneOnly()
    {
        BuildScene();
        AddSceneToBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }

    [MenuItem("Tools/RPG-PC/Add PSU Door To Test2")]
    public static void AddDoorOnly()
    {
        AddWorldDoor();
        AssetDatabase.SaveAssets();
    }

    private static void BuildScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateCamera();

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

        CreateStretch("Background", canvas.transform, BackgroundColor, false);

        for (int i = 0; i < 8; i++)
        {
            CreateRect("GridV" + i, canvas.transform, new Vector2(-840f + i * 240f, 0f),
                new Vector2(2f, 1080f), new Color(1f, 1f, 1f, 0.025f), false);
            CreateRect("GridH" + i, canvas.transform, new Vector2(0f, -420f + i * 120f),
                new Vector2(1920f, 2f), new Color(1f, 1f, 1f, 0.025f), false);
        }

        GameObject managerObject = new GameObject("PSUMiniGameManager");
        PSUMiniGameManager manager = managerObject.AddComponent<PSUMiniGameManager>();
        manager.uiCanvas = canvas;

        CreateSceneGameManager();

        BuildHeader(canvas.transform, manager);

        CableDrag[] cables = new CableDrag[4];
        CableSocket[] sockets = new CableSocket[4];

        GameObject cablesPanel = BuildCablesPanel(canvas.transform, manager, cables, sockets);
        manager.cablesPanel = cablesPanel;
        manager.cables = cables;
        manager.sockets = sockets;

        PSUWattPanel wattPanel = BuildWattsPanel(canvas.transform, manager);
        manager.wattsPanel = wattPanel.gameObject;
        manager.wattPanel = wattPanel;

        VoltagePhase voltagePhase = BuildVoltagePanel(canvas.transform, manager);

        manager.cableDragLayer = CreateStretch("CableDragLayer", canvas.transform, Color.clear, false);
        manager.sparkLayer = CreateStretch("SparkLayer", canvas.transform, Color.clear, false);

        manager.statusLabel = CreateText("StatusLabel", canvas.transform,
            "Connecta els quatre cables de la PSU.", 20f, TextColor, TextAlignmentOptions.Center,
            new Vector2(0f, -470f), new Vector2(1600f, 50f), FontStyles.Normal);

        Image errorFlash = CreateStretch("ErrorFlash", canvas.transform,
            new Color(1f, 0.2f, 0.15f, 0f), false).GetComponent<Image>();
        errorFlash.gameObject.SetActive(false);
        manager.errorFlash = errorFlash;

        BuildResultUI(canvas.transform, manager);

        manager.voltagePhase = voltagePhase;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    private static void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";

        Camera camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = BackgroundColor;
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
    }

    private static void CreateSceneGameManager()
    {
        GameObject gameManagerObject = new GameObject("GameManager");
        GameManager gameManager = gameManagerObject.AddComponent<GameManager>();

        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player.prefab");

        if (playerPrefab != null)
        {
            SerializedObject serialized = new SerializedObject(gameManager);
            serialized.FindProperty("player").objectReferenceValue = playerPrefab;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        else
        {
            Debug.LogWarning("No s'ha trobat Assets/Prefabs/Player.prefab");
        }
    }

    private static void BuildHeader(Transform parent, PSUMiniGameManager manager)
    {
        RectTransform header = CreateRect("Header", parent, new Vector2(0f, 470f), new Vector2(1840f, 100f),
            PanelColor, false);

        CreateRect("HeaderAccent", header, new Vector2(0f, -48f), new Vector2(1800f, 4f), AccentColor, false);

        CreateText("Title", header, "CENTRAL ELECTRICA  /  PSU", 32f, AccentColor,
            TextAlignmentOptions.Left, new Vector2(-620f, 12f), new Vector2(600f, 60f), FontStyles.Bold);

        manager.phaseLabel = CreateText("PhaseLabel", header, "FASE 1 / CABLES", 20f, TextColor,
            TextAlignmentOptions.Center, new Vector2(-100f, 12f), new Vector2(500f, 50f), FontStyles.Bold);

        manager.timerLabel = CreateText("TimerLabel", header, "00:00", 30f, TextColor,
            TextAlignmentOptions.Right, new Vector2(590f, 12f), new Vector2(180f, 60f), FontStyles.Bold);

        manager.errorLabel = CreateText("ErrorLabel", header, "ERRORS 0/5", 18f, TextColor,
            TextAlignmentOptions.Right, new Vector2(800f, 12f), new Vector2(180f, 50f), FontStyles.Bold);

        manager.errorLamps = new Image[5];

        for (int i = 0; i < 5; i++)
        {
            manager.errorLamps[i] = CreateCircle("ErrorLamp" + i, header,
                new Vector2(710f + i * 24f, -30f), new Vector2(16f, 16f),
                new Color(1f, 1f, 1f, 0.12f));
        }
    }

    private static GameObject BuildCablesPanel(Transform parent, PSUMiniGameManager manager,
        CableDrag[] cables, CableSocket[] sockets)
    {
        RectTransform panel = CreateRect("CablesPanel", parent, new Vector2(0f, -20f), new Vector2(1800f, 820f),
            Color.clear, false);

        RectTransform psuBay = CreateRect("PsuBay", panel, new Vector2(-650f, -20f), new Vector2(420f, 520f),
            PanelColor, false);

        CreateImage("PsuImage", psuBay, LoadSprite("Assets/Sprites/02_PowerSupply/power_supply_00.png"),
            new Vector2(0f, 45f), new Vector2(350f, 350f), Color.white);
        CreateText("PsuLabel", psuBay, "FONT D'ALIMENTACIO", 22f, AccentColor,
            TextAlignmentOptions.Center, new Vector2(0f, -190f), new Vector2(400f, 50f), FontStyles.Bold);

        RectTransform board = CreateRect("ComponentBoard", panel, new Vector2(300f, 20f), new Vector2(1000f, 560f),
            PanelColorLight, false);

        CreateText("BoardTitle", board, "CONNECTORS", 22f, AccentColor, TextAlignmentOptions.Left,
            new Vector2(-430f, 240f), new Vector2(300f, 40f), FontStyles.Bold);

        manager.cableProgressLabel = CreateText("CableProgress", board, "0/4", 22f, TextColor,
            TextAlignmentOptions.Right, new Vector2(380f, 240f), new Vector2(200f, 40f), FontStyles.Bold);

        CreateSocket(board, sockets, 0, "ATX24", "24-PIN PLACA",
            "Assets/Sprites/04_Motherboard/motherboard_00.png", new Vector2(-250f, 120f));
        CreateSocket(board, sockets, 1, "EPS8", "EPS CPU",
            "Assets/Sprites/01_CPUandAirCooler/cpu_00.png", new Vector2(250f, 120f));
        CreateSocket(board, sockets, 2, "PCIE8", "PCIE GPU",
            "Assets/Sprites/05_GraphicsCard/Sprites/graphicsCardHighTier/graphics_card_premium_00.png",
            new Vector2(-250f, -130f));
        CreateSocket(board, sockets, 3, "SATA", "SATA SSD",
            "Assets/Sprites/03_SSD/m2_nvme_ssd_00.png", new Vector2(250f, -130f));

        RectTransform tray = CreateRect("CableTray", panel, new Vector2(0f, -315f), new Vector2(1500f, 140f),
            PanelColor, false);

        CreateCable(tray, cables, manager, 0, "ATX24", "24-PIN", new Color(0.2f, 0.32f, 0.5f, 1f), -540f);
        CreateCable(tray, cables, manager, 1, "EPS8", "EPS 8-PIN", new Color(0.85f, 0.5f, 0.15f, 1f), -180f);
        CreateCable(tray, cables, manager, 2, "PCIE8", "PCIE 8-PIN", new Color(0.75f, 0.2f, 0.2f, 1f), 180f);
        CreateCable(tray, cables, manager, 3, "SATA", "SATA", new Color(0.2f, 0.7f, 0.35f, 1f), 540f);

        CreateText("CablesHint", panel,
            "Arrossega cada cable al seu connector. Un encaix incorrecte fa espurna i compta com a error.",
            20f, MutedColor, TextAlignmentOptions.Center, new Vector2(0f, -405f), new Vector2(1500f, 40f),
            FontStyles.Normal);

        return panel.gameObject;
    }

    private static void CreateSocket(Transform board, CableSocket[] sockets, int index, string id, string label,
        string spritePath, Vector2 position)
    {
        RectTransform socketRoot = CreateRect("Socket_" + id, board, position, new Vector2(200f, 200f),
            new Color(0.035f, 0.05f, 0.08f, 1f), false);

        RectTransform border = CreateRect("Border", socketRoot, Vector2.zero, new Vector2(212f, 212f),
            new Color(0.35f, 0.42f, 0.55f, 0.35f), false);
        border.SetAsFirstSibling();

        Image highlight = CreateRect("Highlight", socketRoot, Vector2.zero, new Vector2(206f, 206f),
            new Color(0.2f, 1f, 0.45f, 0.22f), false).GetComponent<Image>();
        highlight.enabled = false;

        CreateImage("Icon", socketRoot, LoadSprite(spritePath), new Vector2(0f, 30f),
            new Vector2(90f, 90f), Color.white);

        CreateText("SocketLabel", socketRoot, label, 17f, TextColor, TextAlignmentOptions.Center,
            new Vector2(0f, -68f), new Vector2(190f, 40f), FontStyles.Bold);

        sockets[index] = new CableSocket
        {
            id = id,
            rect = socketRoot,
            highlight = highlight
        };
    }

    private static void CreateCable(Transform tray, CableDrag[] cables, PSUMiniGameManager manager,
        int index, string id, string label, Color color, float x)
    {
        RectTransform slot = CreateRect("Slot_" + id, tray, new Vector2(x, 0f), new Vector2(300f, 110f),
            Color.clear, false);

        RectTransform cableRect = CreateRect("Cable_" + id, slot, Vector2.zero, new Vector2(280f, 80f),
            color, true);

        cableRect.gameObject.AddComponent<CanvasGroup>();

        CableDrag cable = cableRect.gameObject.AddComponent<CableDrag>();
        cable.cableId = id;
        cable.cableLabel = label;
        cable.manager = manager;
        cable.body = cableRect.GetComponent<Image>();
        cable.normalColor = color;
        cable.connectedColor = GreenColor;

        TMP_Text cableText = CreateText("Label", cableRect, label, 20f, Color.white,
            TextAlignmentOptions.Center, Vector2.zero, new Vector2(260f, 60f), FontStyles.Bold);
        Stretch(cableText.rectTransform);
        cable.label = cableText;

        cables[index] = cable;
    }

    private static PSUWattPanel BuildWattsPanel(Transform parent, PSUMiniGameManager manager)
    {
        RectTransform panel = CreateRect("WattsPanel", parent, new Vector2(0f, -20f), new Vector2(1800f, 820f),
            Color.clear, false);

        PSUWattPanel wattPanel = panel.gameObject.AddComponent<PSUWattPanel>();
        wattPanel.manager = manager;

        CreateText("WattsTitle", panel, "CONSUM DELS COMPONENTS", 26f, AccentColor,
            TextAlignmentOptions.Left, new Vector2(-380f, 340f), new Vector2(700f, 50f), FontStyles.Bold);

        string[] names = { "CPU", "GPU", "Placa base", "RAM", "SSD", "Ventiladors" };
        int[] values = { 125, 250, 60, 15, 10, 15 };
        PSUComponentRow[] rows = new PSUComponentRow[names.Length];

        for (int i = 0; i < names.Length; i++)
        {
            float y = 240f - i * 72f;
            Button rowButton = CreateButtonBackground("Row_" + names[i], panel, new Vector2(-380f, y),
                new Vector2(720f, 58f), PanelColor);

            TMP_Text nameText = CreateText("Name", rowButton.transform, names[i], 20f, TextColor,
                TextAlignmentOptions.Left, new Vector2(-160f, 0f), new Vector2(300f, 40f), FontStyles.Normal);

            TMP_Text wattsText = CreateText("Watts", rowButton.transform, "? W", 20f, MutedColor,
                TextAlignmentOptions.Right, new Vector2(240f, 0f), new Vector2(120f, 40f), FontStyles.Bold);

            Image check = CreateCircle("Check", rowButton.transform, new Vector2(320f, 0f),
                new Vector2(24f, 24f), GreenColor);
            check.enabled = false;

            rows[i] = new PSUComponentRow
            {
                componentName = names[i],
                watts = values[i],
                button = rowButton,
                nameLabel = nameText,
                wattsLabel = wattsText,
                check = check
            };
        }

        wattPanel.components = rows;

        CreateText("TotalCaption", panel, "TOTAL", 22f, MutedColor, TextAlignmentOptions.Center,
            new Vector2(450f, 340f), new Vector2(380f, 40f), FontStyles.Bold);

        wattPanel.totalLabel = CreateText("TotalValue", panel, "? W", 54f, AccentColor,
            TextAlignmentOptions.Center, new Vector2(450f, 260f), new Vector2(380f, 80f), FontStyles.Bold);

        wattPanel.psu450Button = CreateButton("Psu450", panel, "450 W\ns'apaga", new Vector2(450f, 130f),
            new Vector2(380f, 96f), new Color(0.55f, 0.16f, 0.16f, 1f), 24f);
        wattPanel.psu650Button = CreateButton("Psu650", panel, "650 W\noptim", new Vector2(450f, 10f),
            new Vector2(380f, 96f), new Color(0.12f, 0.42f, 0.24f, 1f), 24f);
        wattPanel.psu850Button = CreateButton("Psu850", panel, "850 W\n+20 s", new Vector2(450f, -110f),
            new Vector2(380f, 96f), new Color(0.5f, 0.4f, 0.12f, 1f), 24f);

        wattPanel.feedbackLabel = CreateText("Feedback", panel, "Revela tots els components.",
            20f, MutedColor, TextAlignmentOptions.Center, new Vector2(450f, -250f), new Vector2(520f, 80f),
            FontStyles.Normal);

        panel.gameObject.SetActive(false);
        return wattPanel;
    }

    private static VoltagePhase BuildVoltagePanel(Transform parent, PSUMiniGameManager manager)
    {
        RectTransform panel = CreateRect("VoltagePanel", parent, new Vector2(0f, -20f), new Vector2(1800f, 820f),
            Color.clear, false);

        CreateText("VoltageTitle", panel, "RECTIFICADOR  AC  ->  DC", 26f, AccentColor,
            TextAlignmentOptions.Center, new Vector2(0f, 355f), new Vector2(900f, 50f), FontStyles.Bold);

        RectTransform scope = CreateRect("Scope", panel, new Vector2(0f, 40f), new Vector2(1300f, 460f),
            new Color(0.02f, 0.035f, 0.055f, 1f), false);

        for (int i = 0; i < 6; i++)
        {
            CreateRect("ScopeH" + i, scope, new Vector2(0f, -180f + i * 72f), new Vector2(1240f, 2f),
                new Color(1f, 1f, 1f, 0.05f), false);
            CreateRect("ScopeV" + i, scope, new Vector2(-540f + i * 216f, 0f), new Vector2(2f, 420f),
                new Color(1f, 1f, 1f, 0.05f), false);
        }

        Image greenBand = CreateRect("GreenBand", scope, Vector2.zero, new Vector2(1200f, 90f),
            new Color(0.2f, 1f, 0.4f, 0.12f), false).GetComponent<Image>();

        RectTransform waveLayer = CreateRect("WaveLayer", scope, Vector2.zero, new Vector2(1200f, 420f),
            Color.clear, false);

        RectTransform clickCatcher = CreateRect("ClickCatcher", scope, Vector2.zero, new Vector2(1200f, 420f),
            new Color(0f, 0f, 0f, 0.001f), true);

        VoltagePhase voltage = clickCatcher.gameObject.AddComponent<VoltagePhase>();
        voltage.manager = manager;
        voltage.waveLayer = waveLayer;
        voltage.greenBand = greenBand;

        voltage.voltageLabel = CreateText("VoltageValue", scope, "0 V AC", 22f, TextColor,
            TextAlignmentOptions.Left, new Vector2(-530f, 190f), new Vector2(200f, 40f), FontStyles.Bold);

        voltage.loadLabel = CreateText("LoadLabel", scope, "Carrega 0%", 18f, MutedColor,
            TextAlignmentOptions.Left, new Vector2(-530f, -190f), new Vector2(200f, 40f), FontStyles.Normal);

        RectTransform loadBarBg = CreateRect("LoadBarBg", scope, new Vector2(260f, -190f),
            new Vector2(340f, 24f), new Color(1f, 1f, 1f, 0.1f), false);

        RectTransform loadBarFill = CreateRect("LoadBarFill", loadBarBg, Vector2.zero,
            new Vector2(340f, 24f), GreenColor, false);

        Image loadFill = loadBarFill.GetComponent<Image>();
        loadFill.type = Image.Type.Filled;
        loadFill.fillMethod = Image.FillMethod.Horizontal;
        loadFill.fillOrigin = 0;
        loadFill.fillAmount = 0f;
        voltage.loadFill = loadFill;

        Image[] progressCells = new Image[6];

        for (int i = 0; i < progressCells.Length; i++)
        {
            progressCells[i] = CreateRect("Progress" + i, panel,
                new Vector2(-350f + i * 140f, -245f), new Vector2(120f, 26f),
                new Color(1f, 1f, 1f, 0.12f), false).GetComponent<Image>();
        }

        voltage.progressCells = progressCells;

        voltage.progressLabel = CreateText("ProgressLabel", panel, "APLANAT 0/6", 20f, TextColor,
            TextAlignmentOptions.Center, new Vector2(0f, -290f), new Vector2(500f, 40f), FontStyles.Bold);

        voltage.infoLabel = CreateText("VoltageInfo", panel,
            "Clica quan el punt blanc sigui dins la banda verda.", 20f, MutedColor,
            TextAlignmentOptions.Center, new Vector2(0f, -345f), new Vector2(1100f, 40f), FontStyles.Normal);

        manager.voltagePanel = panel.gameObject;
        panel.gameObject.SetActive(false);
        return voltage;
    }

    private static void BuildResultUI(Transform parent, PSUMiniGameManager manager)
    {
        GameObject resultRoot = new GameObject("ResultUI", typeof(RectTransform));
        resultRoot.transform.SetParent(parent, false);

        RectTransform resultRootRect = resultRoot.GetComponent<RectTransform>();
        resultRootRect.anchorMin = Vector2.zero;
        resultRootRect.anchorMax = Vector2.one;
        resultRootRect.offsetMin = Vector2.zero;
        resultRootRect.offsetMax = Vector2.zero;

        RectTransform resultPanel = CreateStretch("ResultPanel", resultRoot.transform,
            new Color(0f, 0f, 0f, 0.78f), true);

        RectTransform card = CreateRect("Card", resultPanel, Vector2.zero, new Vector2(900f, 620f),
            new Color(0.035f, 0.055f, 0.09f, 1f), false);

        TMP_Text title = CreateText("ResultTitle", card, "CERTIFICACIO OBTINGUDA", 28f, AccentColor,
            TextAlignmentOptions.Center, new Vector2(0f, 250f), new Vector2(800f, 50f), FontStyles.Bold);

        Image badge = CreateCircle("Badge", card, new Vector2(0f, 90f), new Vector2(230f, 230f), AccentColor);

        TMP_Text badgeLabel = CreateText("BadgeLabel", card, "GOLD", 42f, new Color(0.05f, 0.06f, 0.08f, 1f),
            TextAlignmentOptions.Center, new Vector2(0f, 100f), new Vector2(300f, 60f), FontStyles.Bold);

        TMP_Text badgeSub = CreateText("BadgeSub", card, "80 PLUS", 18f, new Color(0.05f, 0.06f, 0.08f, 1f),
            TextAlignmentOptions.Center, new Vector2(0f, 48f), new Vector2(300f, 40f), FontStyles.Bold);

        TMP_Text stats = CreateText("Stats", card, "Temps: 00:00\nErrors: 0\nPSU: 650 W\nCarrega: 475 W",
            22f, TextColor, TextAlignmentOptions.Left, new Vector2(-300f, -140f), new Vector2(300f, 180f),
            FontStyles.Normal);

        TMP_Text message = CreateText("Message", card, "", 20f, MutedColor, TextAlignmentOptions.Left,
            new Vector2(150f, -140f), new Vector2(360f, 180f), FontStyles.Normal);

        Button continueButton = CreateButton("ContinueButton", card, "CONTINUAR", new Vector2(0f, -260f),
            new Vector2(340f, 70f), new Color(0.12f, 0.42f, 0.24f, 1f), 26f);

        RectTransform bsodPanel = CreateStretch("BsodPanel", resultRoot.transform,
            new Color(0f, 0.18f, 0.65f, 0.97f), true);

        CreateText("BsodFace", bsodPanel, ":(", 140f, Color.white, TextAlignmentOptions.Center,
            new Vector2(0f, 150f), new Vector2(600f, 200f), FontStyles.Bold);

        CreateText("BsodTitle", bsodPanel, "EL SISTEMA HA FALLAT", 32f, Color.white,
            TextAlignmentOptions.Center, new Vector2(0f, 20f), new Vector2(900f, 60f), FontStyles.Bold);

        TMP_Text bsodLabel = CreateText("BsodLabel", bsodPanel,
            "Massa errors al sistema.\nReiniciant la fase...", 24f, Color.white,
            TextAlignmentOptions.Center, new Vector2(0f, -100f), new Vector2(900f, 160f), FontStyles.Normal);

        PSUResultUI resultUI = resultRoot.AddComponent<PSUResultUI>();
        resultUI.resultPanel = resultPanel.gameObject;
        resultUI.bsodPanel = bsodPanel.gameObject;
        resultUI.titleLabel = title;
        resultUI.badgeLabel = badgeLabel;
        resultUI.badgeSubLabel = badgeSub;
        resultUI.badgeBackground = badge;
        resultUI.statsLabel = stats;
        resultUI.messageLabel = message;
        resultUI.continueButton = continueButton;
        resultUI.bsodLabel = bsodLabel;
        resultUI.manager = manager;

        manager.resultUI = resultUI;

        resultPanel.gameObject.SetActive(false);
        bsodPanel.gameObject.SetActive(false);
    }

    private static void AddWorldDoor()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(WorldScenePath, OpenSceneMode.Single);

        GameObject gpuDoor = GameObject.Find("AreaDoorGPU");
        GameObject psuDoor = GameObject.Find("AreaDoorPSU");

        if (psuDoor == null)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPrefabPath);

            if (prefab == null)
            {
                Debug.LogError("No s'ha trobat el prefab " + DoorPrefabPath);
                return;
            }

            psuDoor = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            psuDoor.name = "AreaDoorPSU";
        }

        if (gpuDoor != null)
        {
            psuDoor.transform.position = gpuDoor.transform.position + new Vector3(2.4f, 0f, 0f);
            psuDoor.transform.rotation = gpuDoor.transform.rotation;
            psuDoor.transform.localScale = gpuDoor.transform.localScale;
        }

        AreaExit exit = psuDoor.GetComponentInChildren<AreaExit>(true);

        if (exit != null)
        {
            exit.areaToLoad = "PowerSuply";
            exit.areaJointPoint = "PSUDoor";
        }
        else
        {
            Debug.LogWarning("El prefab de la porta no te cap component AreaExit.");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Porta PSU afegida a Test2. Mou-la si cal ajustar la posicio.");
    }

    private static void CreateTierBadgePrefab()
    {
        if (!AssetDatabase.IsValidFolder(TierPrefabFolder))
        {
            AssetDatabase.CreateFolder("Assets/Prefabs", "PowerSupply");
        }

        GameObject badge = new GameObject("PSUTierBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = badge.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(520f, 120f);

        Image background = badge.GetComponent<Image>();
        background.color = new Color(0.035f, 0.055f, 0.09f, 0.94f);
        background.raycastTarget = false;

        TMP_Text label = CreateText("Label", badge.transform, "PSU: pendent", 26f, MutedColor,
            TextAlignmentOptions.Center, Vector2.zero, new Vector2(480f, 90f), FontStyles.Bold);
        Stretch(label.rectTransform, 20f, 20f, 15f, 15f);

        PSUTierDisplay display = badge.AddComponent<PSUTierDisplay>();
        display.label = label;

        PrefabUtility.SaveAsPrefabAsset(badge, TierPrefabPath);
        Object.DestroyImmediate(badge);
        Debug.Log("Prefab creat: " + TierPrefabPath);
    }

    private static void AddSceneToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        int index = scenes.FindIndex(s => s.path == ScenePath);

        if (index >= 0)
        {
            scenes[index] = new EditorBuildSettingsScene(ScenePath, true);
        }
        else
        {
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size,
        Color color, bool raycast)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        gameObject.transform.SetParent(parent, false);

        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = gameObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = raycast;

        return rect;
    }

    private static RectTransform CreateStretch(string name, Transform parent, Color color, bool raycast)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        gameObject.transform.SetParent(parent, false);

        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = gameObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = raycast;

        return rect;
    }

    private static TMP_Text CreateText(string name, Transform parent, string text, float fontSize, Color color,
        TextAlignmentOptions alignment, Vector2 position, Vector2 size, FontStyles style)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        gameObject.transform.SetParent(parent, false);

        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI tmp = gameObject.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.fontStyle = style;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Overflow;

        TMP_FontAsset font = GetFont();
        if (font != null)
        {
            tmp.font = font;
        }

        return tmp;
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite, Vector2 position,
        Vector2 size, Color color)
    {
        RectTransform rect = CreateRect(name, parent, position, size, color, false);
        Image image = rect.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.color = color;
        return image;
    }

    private static Image CreateCircle(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        Image image = CreateImage(name, parent, GetCircleSprite(), position, size, color);
        image.type = Image.Type.Simple;
        return image;
    }

    private static Button CreateButtonBackground(string name, Transform parent, Vector2 position, Vector2 size,
        Color color)
    {
        RectTransform rect = CreateRect(name, parent, position, size, color, true);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = rect.GetComponent<Image>();

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
        button.colors = colors;

        return button;
    }

    private static Button CreateButton(string name, Transform parent, string label, Vector2 position,
        Vector2 size, Color color, float fontSize)
    {
        Button button = CreateButtonBackground(name, parent, position, size, color);

        TMP_Text text = CreateText("Label", button.transform, label, fontSize, Color.white,
            TextAlignmentOptions.Center, Vector2.zero, size, FontStyles.Bold);
        Stretch(text.rectTransform);

        return button;
    }

    private static void Stretch(RectTransform rect, float left = 0f, float right = 0f, float bottom = 0f,
        float top = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);

        if (sprite == null)
        {
            Debug.LogWarning("No s'ha trobat l'sprite: " + path);
        }

        return sprite;
    }

    private static Sprite GetCircleSprite()
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
    }

    private static TMP_FontAsset GetFont()
    {
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;

        if (font == null)
        {
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        }

        return font;
    }
}
