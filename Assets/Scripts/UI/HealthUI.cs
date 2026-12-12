using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private GameObject tokenSlotPrefab;
    [SerializeField] private Sprite healthToken;
    [SerializeField] private Sprite additionalToken;
    [SerializeField] private Sprite emptyToken;

    [Header("Wave Animation")]
    [SerializeField] private float waveStrength = 4f;
    [SerializeField] private float waveSpeed = 3f;
    [SerializeField] private float waveStep = 0.6f;

    [Header("Damage Shake")]
    [SerializeField] private float shakeDuration = 0.18f;
    [SerializeField] private float shakeMagnitude = 6f;


    private List<Image> _tokenSlots = new List<Image> ();
    private List<RectTransform> _tokenVisuals = new List<RectTransform>();

    private RectTransform _panelRect;
    private Vector2 _baseAnchoredPos;
    private Coroutine _shakeRoutine;

    private int _lastHealth = -1;

    PlayerHealth _playerHealth;

    private void Awake()
    {
        _panelRect = GetComponent<RectTransform>();
        _baseAnchoredPos = _panelRect.anchoredPosition;

        _playerHealth = FindAnyObjectByType<PlayerHealth>();
    }

    private void Update()
    {
        AnimateTokens();
    }

    public void RefreshHealth(int currentHealth, int maxHealth)
    {
        if (tokenSlotPrefab == null)
            return;

        if (_lastHealth != -1 && currentHealth < _lastHealth)
        {
            TriggerDamageShake();
        }

        _lastHealth = currentHealth;

        UpdateSlotCount(maxHealth);

        for (int i = 0; i < _tokenSlots.Count; i++)
        {
            if (currentHealth >= i + 1)
            {
                _tokenSlots[i].sprite = healthToken;
            }
            else
            {
                _tokenSlots[i].sprite = emptyToken;
            }
        }
    }

    public void UpdateSlotCount(int targetCount)
    {
        while (_tokenSlots.Count < targetCount)
        {
            GameObject slot = Instantiate(tokenSlotPrefab, transform);
            Transform visual = slot.transform.Find("Texture");
            RectTransform visualRect = visual.GetComponent<RectTransform>();
            Image image = visual.GetComponent<Image>();

            _tokenVisuals.Add(visualRect);
            _tokenSlots.Add(image);
        }

        while (_tokenSlots.Count > targetCount)
        {
            int last = _tokenSlots.Count - 1;
            Destroy(_tokenSlots[last].transform.parent.gameObject);
            _tokenSlots.RemoveAt(last);
            _tokenVisuals.RemoveAt(last);
        }
    }

    private void AnimateTokens()
    {
        for (int i = 0; i < _tokenVisuals.Count; i++)
        {
            RectTransform visual = _tokenVisuals[i];
            if (visual == null) continue;

            float yOffset = Mathf.Sin((Time.unscaledTime * waveSpeed) + (i * waveStep)) * waveStrength;
            visual.anchoredPosition = new Vector2(0f, yOffset);
        }
    }

    private void TriggerDamageShake()
    {
        if (_shakeRoutine != null)
            StopCoroutine(_shakeRoutine);

        _shakeRoutine = StartCoroutine(ShakePanel());
    }

    private IEnumerator ShakePanel()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float damper = 1f - (elapsed / shakeDuration);
            Vector2 offset = Random.insideUnitCircle * (shakeMagnitude * damper);
            _panelRect.anchoredPosition = _baseAnchoredPos + offset;

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        _panelRect.anchoredPosition = _baseAnchoredPos;
        _shakeRoutine = null;
    }
}
