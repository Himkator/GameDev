using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    bool frozen;

    public void Freeze(float seconds = 0.05f)
    {
        if (frozen || Time.timeScale == 0f) return;
        StartCoroutine(FreezeRoutine(seconds));
    }

    public void Cancel()
    {
        if (!frozen) return;
        StopAllCoroutines();
        frozen = false;
        Time.timeScale = 1f;
    }

    IEnumerator FreezeRoutine(float seconds)
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);
        Time.timeScale = 1f;
        frozen = false;
    }

    void OnDisable()
    {
        if (frozen) { Time.timeScale = 1f; frozen = false; }
    }
}
