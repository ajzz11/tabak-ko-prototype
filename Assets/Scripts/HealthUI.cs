using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public Canvas targetCanvas;

    [Header("Optional Custom Heart Sprites (Leave Empty for Auto-Shape Fallback)")]
    public Sprite fullHeartSprite;
    public Sprite threeQuarterHeartSprite;
    public Sprite halfHeartSprite;
    public Sprite quarterHeartSprite;
    public Sprite emptyHeartSprite;

    [Header("Layout & Animation")]
    public Vector2 topLeftMargin = new Vector2(20f, -76f);
    public float heartSize = 42f;
    public float heartSpacing = 8f;
    public float flashDuration = 0.28f;
    public Color damageFlashColor = new Color(1f, 0.15f, 0.15f, 1f);

    private readonly List<Image> heartImages = new List<Image>();
    private readonly List<Image> heartFillBars = new List<Image>();
    private readonly List<GameObject> quarterMeters = new List<GameObject>();
    private readonly List<Coroutine> flashRoutines = new List<Coroutine>();

    private GameObject containerObj;
    private bool isSubscribed;
    private float lastHealth = -1f;

    void Awake()
    {
        ResolveReferences();
        BuildThreeHeartsUI();
    }

    void Start()
    {
        ResolveReferences();
        BuildThreeHeartsUI();
        SubscribeToHealth();

        if (playerHealth != null)
        {
            RefreshHearts(playerHealth.currentHealth, playerHealth.maxHealth, 0f, false);
        }
        else
        {
            RefreshHearts(3f, 3f, 0f, false);
        }
    }

    void OnEnable()
    {
        ResolveReferences();
        BuildThreeHeartsUI();
        SubscribeToHealth();

        if (playerHealth != null)
        {
            RefreshHearts(playerHealth.currentHealth, playerHealth.maxHealth, 0f, false);
        }
    }

    void OnDisable()
    {
        UnsubscribeFromHealth();

        for (int i = 0; i < flashRoutines.Count; i++)
        {
            if (flashRoutines[i] != null)
            {
                StopCoroutine(flashRoutines[i]);
                flashRoutines[i] = null;
            }
        }
    }

    private void ResolveReferences()
    {
        if (targetCanvas == null)
        {
            targetCanvas = GetComponentInParent<Canvas>();
            if (targetCanvas == null)
            {
                targetCanvas = FindFirstObjectByType<Canvas>();
            }
        }

        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<PlayerHealth>();
            }

            if (playerHealth == null)
            {
                playerHealth = FindFirstObjectByType<PlayerHealth>();
            }
        }
    }

    private void SubscribeToHealth()
    {
        if (playerHealth != null && !isSubscribed)
        {
            playerHealth.OnHealthChanged += HandleHealthChanged;
            isSubscribed = true;
        }
    }

    private void UnsubscribeFromHealth()
    {
        if (playerHealth != null && isSubscribed)
        {
            playerHealth.OnHealthChanged -= HandleHealthChanged;
        }
        isSubscribed = false;
    }

    private void BuildThreeHeartsUI()
    {
        if (targetCanvas == null) return;

        if (containerObj != null && heartImages.Count == 3)
        {
            if (containerObj.transform.parent != targetCanvas.transform)
            {
                containerObj.transform.SetParent(targetCanvas.transform, false);
            }
            UpdateLayout();
            return;
        }

        if (containerObj != null)
        {
            Destroy(containerObj);
        }

        heartImages.Clear();
        heartFillBars.Clear();
        quarterMeters.Clear();
        flashRoutines.Clear();

        containerObj = new GameObject("PlayerHealthBar_TopLeft");
        containerObj.transform.SetParent(targetCanvas.transform, false);

        RectTransform cRect = containerObj.AddComponent<RectTransform>();
        cRect.anchorMin = new Vector2(0f, 1f);
        cRect.anchorMax = new Vector2(0f, 1f);
        cRect.pivot = new Vector2(0f, 1f);

        bool hasCustomSprites = HasCustomHeartSprites();

        for (int i = 0; i < 3; i++)
        {
            GameObject slot = new GameObject("Heart_" + (i + 1));
            slot.transform.SetParent(containerObj.transform, false);

            RectTransform sRect = slot.AddComponent<RectTransform>();
            sRect.anchorMin = new Vector2(0f, 0.5f);
            sRect.anchorMax = new Vector2(0f, 0.5f);
            sRect.pivot = new Vector2(0f, 0.5f);

            Image img = slot.AddComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.sprite = hasCustomSprites ? fullHeartSprite : null;
            img.color = hasCustomSprites ? Color.white : new Color(0.85f, 0.16f, 0.22f, 1f);
            heartImages.Add(img);
            flashRoutines.Add(null);

            // Subtle quarter-step meter bar underneath (hidden automatically when custom heart sprites are used)
            GameObject barBg = new GameObject("QuarterMeter");
            barBg.transform.SetParent(slot.transform, false);
            RectTransform bRect = barBg.AddComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0.1f, 0f);
            bRect.anchorMax = new Vector2(0.9f, 0f);
            bRect.pivot = new Vector2(0.5f, 1f);
            bRect.anchoredPosition = new Vector2(0f, -2f);
            bRect.sizeDelta = new Vector2(0f, 5f);

            Image bgImg = barBg.AddComponent<Image>();
            bgImg.color = new Color(0.12f, 0.12f, 0.14f, 0.75f);
            bgImg.raycastTarget = false;

            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(barBg.transform, false);
            RectTransform fRect = fillObj.AddComponent<RectTransform>();
            fRect.anchorMin = Vector2.zero;
            fRect.anchorMax = Vector2.one;
            fRect.offsetMin = Vector2.zero;
            fRect.offsetMax = Vector2.zero;

            Image fillImg = fillObj.AddComponent<Image>();
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 1f;
            fillImg.color = new Color(0.95f, 0.25f, 0.3f, 1f);
            fillImg.raycastTarget = false;

            heartFillBars.Add(fillImg);
            quarterMeters.Add(barBg);
            barBg.SetActive(!hasCustomSprites);
        }

        UpdateLayout();
    }

    private void UpdateLayout()
    {
        if (containerObj == null) return;

        RectTransform cRect = containerObj.GetComponent<RectTransform>();
        if (cRect != null)
        {
            cRect.anchoredPosition = topLeftMargin;
            cRect.sizeDelta = new Vector2((heartSize * 3f) + (heartSpacing * 2f), heartSize + 10f);
        }

        bool hasCustomSprites = HasCustomHeartSprites();

        for (int i = 0; i < heartImages.Count; i++)
        {
            Image img = heartImages[i];
            if (img == null) continue;

            RectTransform sRect = img.rectTransform;
            sRect.anchoredPosition = new Vector2(i * (heartSize + heartSpacing), 0f);
            sRect.sizeDelta = new Vector2(heartSize, heartSize);
            img.preserveAspect = true;

            if (i < quarterMeters.Count && quarterMeters[i] != null)
            {
                quarterMeters[i].SetActive(!hasCustomSprites);
            }
        }
    }

    private bool HasCustomHeartSprites()
    {
        return fullHeartSprite != null && emptyHeartSprite != null;
    }

    private void HandleHealthChanged(float current, float max, float delta)
    {
        bool tookDamage = delta < -0.0001f;
        RefreshHearts(current, max, delta, tookDamage);
    }

    private void RefreshHearts(float current, float max, float delta, bool animateDamage)
    {
        if (heartImages.Count < 3)
        {
            BuildThreeHeartsUI();
            if (heartImages.Count < 3) return;
        }

        UpdateLayout();

        int affectedHeartIndex = -1;
        if (animateDamage && lastHealth >= 0f)
        {
            for (int i = 2; i >= 0; i--)
            {
                float heartFloor = i * 1f;
                float prevHeartVal = Mathf.Clamp01(lastHealth - heartFloor);
                float currHeartVal = Mathf.Clamp01(current - heartFloor);
                if (currHeartVal < prevHeartVal - 0.0001f)
                {
                    affectedHeartIndex = i;
                    break;
                }
            }
        }

        bool hasCustomSprites = HasCustomHeartSprites();

        for (int i = 0; i < 3; i++)
        {
            float fill = Mathf.Clamp01(current - i);
            float quarterFill = Mathf.Round(fill * 4f) / 4f;

            Image img = heartImages[i];
            if (img == null) continue;

            if (heartFillBars.Count > i && heartFillBars[i] != null)
            {
                heartFillBars[i].fillAmount = quarterFill;
            }

            if (hasCustomSprites)
            {
                if (quarterFill >= 0.99f)
                    img.sprite = fullHeartSprite;
                else if (quarterFill >= 0.74f && threeQuarterHeartSprite != null)
                    img.sprite = threeQuarterHeartSprite;
                else if (quarterFill >= 0.49f && halfHeartSprite != null)
                    img.sprite = halfHeartSprite;
                else if (quarterFill >= 0.24f && quarterHeartSprite != null)
                    img.sprite = quarterHeartSprite;
                else
                    img.sprite = emptyHeartSprite;

                img.color = quarterFill > 0.01f ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.9f);
            }
            else
            {
                img.sprite = null;
                if (quarterFill >= 0.99f)
                    img.color = new Color(0.88f, 0.16f, 0.22f, 1f);
                else if (quarterFill > 0.01f)
                    img.color = Color.Lerp(new Color(0.45f, 0.22f, 0.25f, 0.9f), new Color(0.88f, 0.16f, 0.22f, 1f), quarterFill);
                else
                    img.color = new Color(0.22f, 0.22f, 0.26f, 0.75f);
            }

            if (animateDamage && i == affectedHeartIndex)
            {
                if (flashRoutines[i] != null) StopCoroutine(flashRoutines[i]);
                flashRoutines[i] = StartCoroutine(FlashAndPulseHeart(img, i));
            }
        }

        lastHealth = current;
    }

    IEnumerator FlashAndPulseHeart(Image targetImage, int index)
    {
        if (targetImage == null) yield break;

        Transform t = targetImage.transform;
        Vector3 baseScale = Vector3.one;
        Color originalColor = targetImage.color;

        targetImage.color = damageFlashColor;
        t.localScale = baseScale * 1.24f;

        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / flashDuration);
            t.localScale = Vector3.Lerp(baseScale * 1.24f, baseScale, progress);
            targetImage.color = Color.Lerp(damageFlashColor, originalColor, progress);
            yield return null;
        }

        t.localScale = baseScale;
        targetImage.color = originalColor;
        flashRoutines[index] = null;
    }
}