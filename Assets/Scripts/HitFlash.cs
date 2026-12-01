using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HitFlash : MonoBehaviour
{
    [SerializeField] float flashTime = 0.08f;

    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");
    static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

    SpriteRenderer sr;
    MaterialPropertyBlock block;
    Coroutine flashRoutine;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (!isActiveAndEnabled) return;
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        Set(FlashId, 1f);
        yield return new WaitForSeconds(flashTime); 
        for (float a = 1f; a > 0f; a -= Time.deltaTime * 20f)
        {
            Set(FlashId, a);
            yield return null;
        }
        Set(FlashId, 0f); 
        flashRoutine = null;
    }

    public void Dissolve(float duration = 0.8f, Action done = null)
    {
        if (!isActiveAndEnabled) return;
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        Set(FlashId, 0f);
        StartCoroutine(DissolveRoutine(duration, done));
    }

    IEnumerator DissolveRoutine(float duration, Action done)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            Set(DissolveId, t / duration);
            yield return null;
        }
        Set(DissolveId, 1f);
        done?.Invoke();
    }

    void Set(int id, float v)
    {
        sr.GetPropertyBlock(block);
        block.SetFloat(id, v);
        sr.SetPropertyBlock(block);
    }
}
