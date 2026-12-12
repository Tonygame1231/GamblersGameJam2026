using UnityEngine;
using UnityEngine.UI;

public class TrinketPickup : MonoBehaviour
{
    [SerializeField] private Trinket trinket;
    private SpriteRenderer _visual;

    private void Awake()
    {
        _visual = GetComponentInChildren<SpriteRenderer>();
        if (trinket != null)
        {
            if (_visual != null)
                _visual.sprite = trinket.icon;

            gameObject.name = trinket.name;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (trinket is null)
            return;

        PlayerStats playerStats = collision.gameObject.GetComponent<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.AddTrinket(trinket);
            Destroy(gameObject);
        }
    }
}
