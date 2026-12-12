using System.Collections;
using UnityEngine;

public class DamageVFX : MonoBehaviour
{
    [SerializeField] private Material damageMat;
    [SerializeField] private float damageFlashDuration = 0.2f;

    private Coroutine _damageFlashRoutine;
    private Material _originalMat;
    private SpriteRenderer _renderer;

    private void Awake()
    {
        _renderer = GetComponentInChildren<SpriteRenderer>();
        _originalMat = _renderer.material;
    }

    public void PlayDamageFlash()
    {
        if (_damageFlashRoutine != null)
            StopCoroutine(_damageFlashRoutine);

        _damageFlashRoutine = StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        _renderer.material = damageMat;

        yield return new WaitForSeconds(damageFlashDuration);

        _renderer.material = _originalMat;
    }
}
