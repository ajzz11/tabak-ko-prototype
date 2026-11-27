using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PauseAndEncyclopediaUI : MonoBehaviour
{
    [Header("Asset-Ready Sprites (Optional - Leave Empty Until Art Is Ready)")]
    public Sprite menuButtonSprite;
    public Sprite pausePanelSprite;
    public Sprite bookBackgroundSprite;
    public Sprite headerBannerSprite;
    public Sprite entryCardSprite;
    public Sprite entryCardSelectedSprite;
    public Sprite placeholderSilhouetteSprite;
    public Sprite discoveredBadgeSprite;

    [Header("Category Icons (Optional)")]
    public Sprite charactersIcon;
    public Sprite locationsIcon;
    public Sprite artifactsIcon;
    public Sprite legendsIcon;
    public Sprite itemsIcon;

    private Canvas targetCanvas;
    private GameObject menuButtonObj;
    private GameObject pauseOverlay;
    private GameObject encyclopediaOverlay;

    private TextMeshProUGUI categoryHeaderText;
    private Image categoryHeaderIcon;
    private Transform entryListContainer;
    private Image rightPortraitImage;
    private TextMeshProUGUI rightTitleText;
    private TextMeshProUGUI rightDescText;
    private GameObject discoveredBadgeObj;

    private TextMeshProUGUI toastText;
    private GameObject toastObj;
    private Coroutine toastRoutine;

    private EncyclopediaCategory currentCategory = EncyclopediaCategory.Characters;
    private int selectedEntryIndex = 0;
    private MonoBehaviour[] pausedPlayerScripts;

    // Warm parchment & wood palette matching your concept art
    private readonly Color woodDark = new Color(0.24f, 0.14f, 0.08f, 0.98f);
    private readonly Color woodMedium = new Color(0.36f, 0.22f, 0.13f, 1f);
    private readonly Color parchmentLight = new Color(0.93f, 0.86f, 0.73f, 1f);
    private readonly Color parchmentCard = new Color(0.87f, 0.78f, 0.62f, 1f);
    private readonly Color goldHighlight = new Color(0.96f, 0.75f, 0.28f, 1f);
    private readonly Color inkDark = new Color(0.20f, 0.12f, 0.07f, 1f);
    private readonly Color lockedTint = new Color(0.32f, 0.26f, 0.20f, 0.75f);

    void Start()
    {
        targetCanvas = FindFirstObjectByType<Canvas>();
        if (targetCanvas == null)
        {
            Debug.LogWarning("No Canvas found in scene for PauseAndEncyclopediaUI.");
            return;
        }

        BuildMenuButton();
        BuildPauseMenu();
        BuildEncyclopediaBook();
        BuildUnlockToast();

        if (EncyclopediaDatabase.Instance != null)
        {
            EncyclopediaDatabase.Instance.OnEntryUnlocked += ShowUnlockToast;
        }
    }

    void OnDestroy()
    {
        if (EncyclopediaDatabase.Instance != null)
        {
            EncyclopediaDatabase.Instance.OnEntryUnlocked -= ShowUnlockToast;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (encyclopediaOverlay != null && encyclopediaOverlay.activeSelf)
            {
                CloseEncyclopediaToMenu();
            }
            else if (pauseOverlay != null && pauseOverlay.activeSelf)
            {
                ResumeGame();
            }
            else
            {
                OpenPauseMenu();
            }
        }

        // Left / Right arrow keys switch category tabs while Encyclopedia is open
        if (encyclopediaOverlay != null && encyclopediaOverlay.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                CycleCategory(1);
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                CycleCategory(-1);
            }
        }
    }

    void BuildMenuButton()
    {
        menuButtonObj = CreateUIObject("HUD_MenuButton", targetCanvas.transform);
        RectTransform rect = menuButtonObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-20f, -20f);
        rect.sizeDelta = new Vector2(130f, 44f);

        Image img = menuButtonObj.AddComponent<Image>();
        img.sprite = menuButtonSprite;
        img.color = menuButtonSprite != null ? Color.white : woodDark;

        Button btn = menuButtonObj.AddComponent<Button>();
        btn.onClick.AddListener(OpenPauseMenu);

        CreateText("Label", menuButtonObj.transform, "MENU", 20f, FontStyles.Bold, goldHighlight, TextAlignmentOptions.Center);
    }

    void BuildPauseMenu()
    {
        pauseOverlay = CreateUIObject("PauseMenuOverlay", targetCanvas.transform);
        StretchFull(pauseOverlay.GetComponent<RectTransform>());
        Image dim = pauseOverlay.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.65f);

        GameObject panel = CreateUIObject("PauseBox", pauseOverlay.transform);
        RectTransform boxRect = panel.GetComponent<RectTransform>();
        boxRect.anchorMin = new Vector2(0.5f, 0.5f);
        boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(360f, 380f);

        Image boxImg = panel.AddComponent<Image>();
        boxImg.sprite = pausePanelSprite;
        boxImg.color = pausePanelSprite != null ? Color.white : woodDark;

        // Title
        GameObject titleObj = CreateUIObject("Title", panel.transform);
        RectTransform tRect = titleObj.GetComponent<RectTransform>();
        tRect.anchorMin = new Vector2(0f, 1f);
        tRect.anchorMax = new Vector2(1f, 1f);
        tRect.pivot = new Vector2(0.5f, 1f);
        tRect.anchoredPosition = new Vector2(0f, -22f);
        tRect.sizeDelta = new Vector2(0f, 45f);
        CreateTextOn(titleObj, "GAME MENU", 26f, FontStyles.Bold, goldHighlight, TextAlignmentOptions.Center);

        // Buttons: Continue, Settings (Disabled/Placeholder), Encyclopedia, Quit
        CreateMenuOptionButton(panel.transform, "Continue", 65f, true, ResumeGame);
        CreateMenuOptionButton(panel.transform, "Settings (Soon)", 5f, false, null);
        CreateMenuOptionButton(panel.transform, "Encyclopedia", -55f, true, OpenEncyclopedia);
        CreateMenuOptionButton(panel.transform, "Quit", -115f, true, QuitGame);

        pauseOverlay.SetActive(false);
    }

    void CreateMenuOptionButton(Transform parent, string label, float yOffset, bool interactable, UnityEngine.Events.UnityAction action)
    {
        GameObject btnObj = CreateUIObject("Btn_" + label, parent);
        RectTransform r = btnObj.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = new Vector2(0f, yOffset);
        r.sizeDelta = new Vector2(260f, 46f);

        Image img = btnObj.AddComponent<Image>();
        img.color = interactable ? parchmentCard : new Color(0.45f, 0.42f, 0.38f, 0.6f);

        Button btn = btnObj.AddComponent<Button>();
        btn.interactable = interactable;
        if (action != null) btn.onClick.AddListener(action);

        Color textCol = interactable ? inkDark : new Color(0.25f, 0.25f, 0.25f, 0.8f);
        CreateText("Text", btnObj.transform, label, 20f, FontStyles.Bold, textCol, TextAlignmentOptions.Center);
    }

    void BuildEncyclopediaBook()
    {
        encyclopediaOverlay = CreateUIObject("EncyclopediaOverlay", targetCanvas.transform);
        StretchFull(encyclopediaOverlay.GetComponent<RectTransform>());
        Image bgDim = encyclopediaOverlay.AddComponent<Image>();
        bgDim.color = new Color(0.05f, 0.03f, 0.02f, 0.82f);

        // Book Container
        GameObject bookFrame = CreateUIObject("BookFrame", encyclopediaOverlay.transform);
        RectTransform bookRect = bookFrame.GetComponent<RectTransform>();
        bookRect.anchorMin = new Vector2(0.5f, 0.5f);
        bookRect.anchorMax = new Vector2(0.5f, 0.5f);
        bookRect.sizeDelta = new Vector2(1060f, 620f);

        Image bookImg = bookFrame.AddComponent<Image>();
        bookImg.sprite = bookBackgroundSprite;
        bookImg.color = bookBackgroundSprite != null ? Color.white : woodMedium;

        // Top Category Tabs Bar
        GameObject tabBar = CreateUIObject("CategoryTabs", bookFrame.transform);
        RectTransform tabRect = tabBar.GetComponent<RectTransform>();
        tabRect.anchorMin = new Vector2(0.5f, 1f);
        tabRect.anchorMax = new Vector2(0.5f, 1f);
        tabRect.pivot = new Vector2(0.5f, 1f);
        tabRect.anchoredPosition = new Vector2(0f, -14f);
        tabRect.sizeDelta = new Vector2(920f, 44f);

        HorizontalLayoutGroup tabLayout = tabBar.AddComponent<HorizontalLayoutGroup>();
        tabLayout.spacing = 10f;
        tabLayout.childControlWidth = true;
        tabLayout.childControlHeight = true;

        EncyclopediaCategory[] cats = (EncyclopediaCategory[])System.Enum.GetValues(typeof(EncyclopediaCategory));
        foreach (var cat in cats)
        {
            EncyclopediaCategory captured = cat;
            GameObject tBtn = CreateUIObject("Tab_" + cat, tabBar.transform);
            Image tImg = tBtn.AddComponent<Image>();
            tImg.color = woodDark;

            Button b = tBtn.AddComponent<Button>();
            b.onClick.AddListener(() => SelectCategory(captured));

            CreateText("Label", tBtn.transform, cat.ToString(), 17f, FontStyles.Bold, goldHighlight, TextAlignmentOptions.Center);
        }

        // Close "X" Button (Top-Right of Book)
        GameObject closeBtnObj = CreateUIObject("CloseBookButton", bookFrame.transform);
        RectTransform cRect = closeBtnObj.GetComponent<RectTransform>();
        cRect.anchorMin = new Vector2(1f, 1f);
        cRect.anchorMax = new Vector2(1f, 1f);
        cRect.pivot = new Vector2(1f, 1f);
        cRect.anchoredPosition = new Vector2(-14f, -14f);
        cRect.sizeDelta = new Vector2(42f, 42f);
        Image cImg = closeBtnObj.AddComponent<Image>();
        cImg.color = woodDark;
        Button cBtn = closeBtnObj.AddComponent<Button>();
        cBtn.onClick.AddListener(CloseEncyclopediaToMenu);
        CreateText("X", closeBtnObj.transform, "X", 22f, FontStyles.Bold, goldHighlight, TextAlignmentOptions.Center);

        // LEFT PAGE (Header Ribbon + Entry List)
        GameObject leftPage = CreateUIObject("LeftPage", bookFrame.transform);
        RectTransform leftRect = leftPage.GetComponent<RectTransform>();
        leftRect.anchorMin = new Vector2(0f, 0f);
        leftRect.anchorMax = new Vector2(0.48f, 1f);
        leftRect.offsetMin = new Vector2(28f, 52f);
        leftRect.offsetMax = new Vector2(-8f, -68f);
        Image leftBg = leftPage.AddComponent<Image>();
        leftBg.color = parchmentLight;

        // Category Banner on Left Page
        GameObject banner = CreateUIObject("CategoryBanner", leftPage.transform);
        RectTransform banRect = banner.GetComponent<RectTransform>();
        banRect.anchorMin = new Vector2(0f, 1f);
        banRect.anchorMax = new Vector2(1f, 1f);
        banRect.pivot = new Vector2(0.5f, 1f);
        banRect.anchoredPosition = new Vector2(0f, -10f);
        banRect.sizeDelta = new Vector2(-24f, 54f);
        Image banImg = banner.AddComponent<Image>();
        banImg.sprite = headerBannerSprite;
        banImg.color = headerBannerSprite != null ? Color.white : woodDark;

        GameObject catIconObj = CreateUIObject("CatIcon", banner.transform);
        RectTransform iconRect = catIconObj.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0f, 0.5f);
        iconRect.anchorMax = new Vector2(0f, 0.5f);
        iconRect.anchoredPosition = new Vector2(30f, 0f);
        iconRect.sizeDelta = new Vector2(34f, 34f);
        categoryHeaderIcon = catIconObj.AddComponent<Image>();
        categoryHeaderIcon.preserveAspect = true;

        GameObject catTitleObj = CreateUIObject("CatTitle", banner.transform);
        RectTransform ctRect = catTitleObj.GetComponent<RectTransform>();
        ctRect.anchorMin = new Vector2(0f, 0f);
        ctRect.anchorMax = new Vector2(1f, 1f);
        ctRect.offsetMin = new Vector2(58f, 0f);
        ctRect.offsetMax = new Vector2(-12f, 0f);
        categoryHeaderText = CreateTextOn(catTitleObj, "Characters", 24f, FontStyles.Bold, goldHighlight, TextAlignmentOptions.Left);

        // Scrollable List Container on Left Page
        GameObject listObj = CreateUIObject("EntryList", leftPage.transform);
        RectTransform listRect = listObj.GetComponent<RectTransform>();
        listRect.anchorMin = new Vector2(0f, 0f);
        listRect.anchorMax = new Vector2(1f, 1f);
        listRect.offsetMin = new Vector2(16f, 16f);
        listRect.offsetMax = new Vector2(-16f, -76f);

        VerticalLayoutGroup vlg = listObj.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 10f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandHeight = false;
        entryListContainer = listObj.transform;

        // RIGHT PAGE (Portrait/Asset Frame + Name Ribbon + Full Description + Discovered Badge)
        GameObject rightPage = CreateUIObject("RightPage", bookFrame.transform);
        RectTransform rightRect = rightPage.GetComponent<RectTransform>();
        rightRect.anchorMin = new Vector2(0.52f, 0f);
        rightRect.anchorMax = new Vector2(1f, 1f);
        rightRect.offsetMin = new Vector2(8f, 52f);
        rightRect.offsetMax = new Vector2(-28f, -68f);
        Image rightBg = rightPage.AddComponent<Image>();
        rightBg.color = parchmentLight;

        // Portrait Frame (Ready for your character/artifact/location art)
        GameObject portraitBox = CreateUIObject("PortraitFrame", rightPage.transform);
        RectTransform pRect = portraitBox.GetComponent<RectTransform>();
        pRect.anchorMin = new Vector2(0.5f, 1f);
        pRect.anchorMax = new Vector2(0.5f, 1f);
        pRect.pivot = new Vector2(0.5f, 1f);
        pRect.anchoredPosition = new Vector2(0f, -16f);
        pRect.sizeDelta = new Vector2(210f, 175f);
        Image pFrameBg = portraitBox.AddComponent<Image>();
        pFrameBg.color = parchmentCard;

        GameObject portraitImgObj = CreateUIObject("PortraitSprite", portraitBox.transform);
        RectTransform piRect = portraitImgObj.GetComponent<RectTransform>();
        piRect.anchorMin = new Vector2(0.06f, 0.06f);
        piRect.anchorMax = new Vector2(0.94f, 0.94f);
        piRect.offsetMin = Vector2.zero;
        piRect.offsetMax = Vector2.zero;
        rightPortraitImage = portraitImgObj.AddComponent<Image>();
        rightPortraitImage.preserveAspect = true;

        // Entry Title Ribbon
        GameObject nameRibbon = CreateUIObject("NameRibbon", rightPage.transform);
        RectTransform nrRect = nameRibbon.GetComponent<RectTransform>();
        nrRect.anchorMin = new Vector2(0.5f, 1f);
        nrRect.anchorMax = new Vector2(0.5f, 1f);
        nrRect.pivot = new Vector2(0.5f, 1f);
        nrRect.anchoredPosition = new Vector2(0f, -200f);
        nrRect.sizeDelta = new Vector2(380f, 42f);
        Image nrImg = nameRibbon.AddComponent<Image>();
        nrImg.color = woodDark;
        rightTitleText = CreateText("EntryName", nameRibbon.transform, "???", 22f, FontStyles.Bold, goldHighlight, TextAlignmentOptions.Center);

        // Full Lore Description
        GameObject descObj = CreateUIObject("FullDescription", rightPage.transform);
        RectTransform dRect = descObj.GetComponent<RectTransform>();
        dRect.anchorMin = new Vector2(0f, 0f);
        dRect.anchorMax = new Vector2(1f, 1f);
        dRect.offsetMin = new Vector2(24f, 54f);
        dRect.offsetMax = new Vector2(-24f, -252f);
        rightDescText = CreateTextOn(descObj, "", 18f, FontStyles.Normal, inkDark, TextAlignmentOptions.TopLeft);
        rightDescText.textWrappingMode = TextWrappingModes.Normal;

        // Discovered Status Pill
        discoveredBadgeObj = CreateUIObject("DiscoveredBadge", rightPage.transform);
        RectTransform dbRect = discoveredBadgeObj.GetComponent<RectTransform>();
        dbRect.anchorMin = new Vector2(0.5f, 0f);
        dbRect.anchorMax = new Vector2(0.5f, 0f);
        dbRect.pivot = new Vector2(0.5f, 0f);
        dbRect.anchoredPosition = new Vector2(0f, 12f);
        dbRect.sizeDelta = new Vector2(190f, 34f);
        Image dbImg = discoveredBadgeObj.AddComponent<Image>();
        dbImg.sprite = discoveredBadgeSprite;
        dbImg.color = discoveredBadgeSprite != null ? Color.white : parchmentCard;
        CreateText("BadgeText", discoveredBadgeObj.transform, "Discovered", 16f, FontStyles.Bold, inkDark, TextAlignmentOptions.Center);

        // Footer Hint Bar
        GameObject footer = CreateUIObject("FooterHint", bookFrame.transform);
        RectTransform fRect = footer.GetComponent<RectTransform>();
        fRect.anchorMin = new Vector2(0f, 0f);
        fRect.anchorMax = new Vector2(1f, 0f);
        fRect.pivot = new Vector2(0.5f, 0f);
        fRect.anchoredPosition = new Vector2(0f, 12f);
        fRect.sizeDelta = new Vector2(-60f, 30f);
        CreateTextOn(footer, "[Esc] Back    [Left / Right Arrow] Change Tab", 16f, FontStyles.Bold, parchmentLight, TextAlignmentOptions.Left);

        encyclopediaOverlay.SetActive(false);
    }

    void BuildUnlockToast()
    {
        toastObj = CreateUIObject("EncyclopediaToast", targetCanvas.transform);
        RectTransform rect = toastObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(20f, -20f);
        rect.sizeDelta = new Vector2(320f, 46f);

        Image bg = toastObj.AddComponent<Image>();
        bg.color = woodDark;

        toastText = CreateText("ToastLabel", toastObj.transform, "", 16f, FontStyles.Bold, goldHighlight, TextAlignmentOptions.Center);
        toastObj.SetActive(false);
    }

    void ShowUnlockToast(EncyclopediaEntry entry)
    {
        if (toastObj == null || toastText == null) return;

        toastText.text = "Encyclopedia Updated: " + entry.entryName;
        toastObj.SetActive(true);

        if (toastRoutine != null) StopCoroutine(toastRoutine);
        toastRoutine = StartCoroutine(HideToastAfterDelay(3.2f));
    }

    IEnumerator HideToastAfterDelay(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (toastObj != null) toastObj.SetActive(false);
    }

    public void OpenPauseMenu()
    {
        SetPlayerControlEnabled(false);
        if (encyclopediaOverlay != null) encyclopediaOverlay.SetActive(false);
        if (pauseOverlay != null) pauseOverlay.SetActive(true);
    }

    public void ResumeGame()
    {
        if (pauseOverlay != null) pauseOverlay.SetActive(false);
        if (encyclopediaOverlay != null) encyclopediaOverlay.SetActive(false);
        SetPlayerControlEnabled(true);
    }

    public void OpenEncyclopedia()
    {
        if (pauseOverlay != null) pauseOverlay.SetActive(false);
        if (encyclopediaOverlay != null) encyclopediaOverlay.SetActive(true);
        SelectCategory(currentCategory);
    }

    public void CloseEncyclopediaToMenu()
    {
        if (encyclopediaOverlay != null) encyclopediaOverlay.SetActive(false);
        if (pauseOverlay != null) pauseOverlay.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit button clicked!");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void CycleCategory(int direction)
    {
        EncyclopediaCategory[] cats = (EncyclopediaCategory[])System.Enum.GetValues(typeof(EncyclopediaCategory));
        int next = ((int)currentCategory + direction + cats.Length) % cats.Length;
        SelectCategory(cats[next]);
    }

    public void SelectCategory(EncyclopediaCategory category)
    {
        currentCategory = category;
        selectedEntryIndex = 0;

        if (categoryHeaderText != null)
            categoryHeaderText.text = category.ToString();

        if (categoryHeaderIcon != null)
        {
            Sprite icon = GetCategoryIcon(category);
            categoryHeaderIcon.sprite = icon;
            categoryHeaderIcon.color = icon != null ? Color.white : goldHighlight;
        }

        RefreshCategoryUI();
    }

    Sprite GetCategoryIcon(EncyclopediaCategory cat)
    {
        switch (cat)
        {
            case EncyclopediaCategory.Characters: return charactersIcon;
            case EncyclopediaCategory.Locations: return locationsIcon;
            case EncyclopediaCategory.Artifacts: return artifactsIcon;
            case EncyclopediaCategory.Legends: return legendsIcon;
            case EncyclopediaCategory.Items: return itemsIcon;
            default: return null;
        }
    }

    void RefreshCategoryUI()
    {
        if (EncyclopediaDatabase.Instance == null || entryListContainer == null) return;

        foreach (Transform child in entryListContainer)
        {
            Destroy(child.gameObject);
        }

        List<EncyclopediaEntry> catEntries = EncyclopediaDatabase.Instance.GetEntriesByCategory(currentCategory);
        if (catEntries.Count == 0)
        {
            rightTitleText.text = "No Entries";
            rightDescText.text = "Explore Pagkamoot to uncover lore in this category.";
            discoveredBadgeObj.SetActive(false);
            return;
        }

        selectedEntryIndex = Mathf.Clamp(selectedEntryIndex, 0, catEntries.Count - 1);

        for (int i = 0; i < catEntries.Count; i++)
        {
            int idx = i;
            EncyclopediaEntry entry = catEntries[i];
            bool isSelected = (i == selectedEntryIndex);

            GameObject row = CreateUIObject("Row_" + entry.id, entryListContainer);
            LayoutElement le = row.AddComponent<LayoutElement>();
            le.preferredHeight = 56f;

            Image rowBg = row.AddComponent<Image>();
            if (isSelected && entryCardSelectedSprite != null)
                rowBg.sprite = entryCardSelectedSprite;
            else if (entryCardSprite != null)
                rowBg.sprite = entryCardSprite;

            rowBg.color = isSelected ? goldHighlight : parchmentCard;

            Button rowBtn = row.AddComponent<Button>();
            rowBtn.onClick.AddListener(() =>
            {
                selectedEntryIndex = idx;
                RefreshCategoryUI();
            });

            // Small thumbnail slot on left of row
            GameObject thumb = CreateUIObject("Thumb", row.transform);
            RectTransform tRect = thumb.GetComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0f, 0.5f);
            tRect.anchorMax = new Vector2(0f, 0.5f);
            tRect.anchoredPosition = new Vector2(30f, 0f);
            tRect.sizeDelta = new Vector2(40f, 40f);
            Image thumbImg = thumb.AddComponent<Image>();
            thumbImg.preserveAspect = true;

            if (entry.isUnlocked)
            {
                Sprite s = entry.listIconSprite != null ? entry.listIconSprite : entry.portraitSprite;
                thumbImg.sprite = s;
                thumbImg.color = s != null ? Color.white : woodMedium;
            }
            else
            {
                thumbImg.sprite = placeholderSilhouetteSprite;
                thumbImg.color = lockedTint;
            }

            // Entry Name or "???"
            GameObject labelObj = CreateUIObject("Name", row.transform);
            RectTransform lRect = labelObj.GetComponent<RectTransform>();
            lRect.anchorMin = new Vector2(0f, 0f);
            lRect.anchorMax = new Vector2(1f, 1f);
            lRect.offsetMin = new Vector2(62f, 0f);
            lRect.offsetMax = new Vector2(-12f, 0f);

            string displayTitle = entry.isUnlocked ? entry.entryName : "???";
            CreateTextOn(labelObj, displayTitle, 19f, FontStyles.Bold, inkDark, TextAlignmentOptions.Left);
        }

        // Update Right Page Details
        EncyclopediaEntry active = catEntries[selectedEntryIndex];
        if (active.isUnlocked)
        {
            rightTitleText.text = active.entryName;
            rightDescText.text = active.fullDescription;
            discoveredBadgeObj.SetActive(true);

            rightPortraitImage.sprite = active.portraitSprite;
            rightPortraitImage.color = active.portraitSprite != null ? Color.white : woodMedium;
        }
        else
        {
            rightTitleText.text = "???";
            rightDescText.text = "Interact with characters, objects, and landmarks in Pagkamoot to unlock this entry.";
            discoveredBadgeObj.SetActive(false);

            rightPortraitImage.sprite = placeholderSilhouetteSprite;
            rightPortraitImage.color = lockedTint;
        }
    }

    void SetPlayerControlEnabled(bool enabled)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        if (!enabled)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;

            pausedPlayerScripts = player.GetComponents<MonoBehaviour>();
            foreach (var s in pausedPlayerScripts)
            {
                if (s != null && s.enabled) s.enabled = false;
            }
        }
        else if (pausedPlayerScripts != null)
        {
            foreach (var s in pausedPlayerScripts)
            {
                if (s != null) s.enabled = true;
            }
        }
    }

    GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.AddComponent<RectTransform>();
        return obj;
    }

    void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    TextMeshProUGUI CreateText(string name, Transform parent, string content, float size, FontStyles style, Color color, TextAlignmentOptions align)
    {
        GameObject obj = CreateUIObject(name, parent);
        StretchFull(obj.GetComponent<RectTransform>());
        return CreateTextOn(obj, content, size, style, color, align);
    }

    TextMeshProUGUI CreateTextOn(GameObject obj, string content, float size, FontStyles style, Color color, TextAlignmentOptions align)
    {
        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        return tmp;
    }
}