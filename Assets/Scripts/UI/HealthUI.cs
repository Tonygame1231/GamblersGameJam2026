using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private GameObject tokenSlotPrefab;
    [SerializeField] private Sprite healthToken;
    [SerializeField] private Sprite additionalToken;
    [SerializeField] private Sprite emptyToken;


    private List<Image> _tokenSlots = new List<Image> ();

    PlayerHealth _playerHealth;

    void Awake()
    {
        _playerHealth = FindAnyObjectByType<PlayerHealth>();
    }

    public void RefreshHealth(int currentHealth, int maxHealth)
    {
        if (tokenSlotPrefab == null)
            return;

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
            Image image = slot.GetComponent<Image>();
            if (image != null)
            {
                _tokenSlots.Add(image);
            }
        }

        while (_tokenSlots.Count > targetCount)
        {
            int last = _tokenSlots.Count - 1;
            Destroy(_tokenSlots[last].gameObject);
            _tokenSlots.RemoveAt(last);
        }
    }
}
