using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HitReceiver : MonoBehaviour
{
    [SerializeField, Min(0f)] float flashDuration = 0.12f;
    static readonly int AID = Shader.PropertyToID("_FlashAmount");
    Material _mat;
    Coroutine _co;

    void Awake()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr.sharedMaterial != null) _mat = sr.material;
        SetFlashAmount(0f);
    }

    public void OnHit()
    {
        if (!isActiveAndEnabled) return;
        StopFlash();
        if (_mat == null || !_mat.HasProperty(AID)) return;
        if (flashDuration <= 0f || float.IsNaN(flashDuration) || float.IsInfinity(flashDuration)) return;
        _co = StartCoroutine(Co());
    }

    IEnumerator Co()
    {
        for (float t = 0; t < flashDuration; t += Time.unscaledDeltaTime)
        {
            SetFlashAmount(1f - t / flashDuration);
            yield return null;
        }
        SetFlashAmount(0f);
        _co = null;
    }

    public void SetFlashAmount(float value)
    {
        if (_mat != null && _mat.HasProperty(AID))
            _mat.SetFloat(AID, Mathf.Clamp01(value));
    }

    void StopFlash()
    {
        if (_co != null) StopCoroutine(_co);
        _co = null;
        SetFlashAmount(0f);
    }

    void OnDisable() => StopFlash();

    void OnDestroy()
    {
        if (_mat != null) Destroy(_mat);
    }
}
