using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    Vector3 home;
    Coroutine running;

    void Awake() { home = transform.localPosition; }

    public void Shake(float time = 0.2f, float strength = 0.15f)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(ShakeRoutine(time, strength));
    }

    IEnumerator ShakeRoutine(float time, float strength)
    {
        for (float t = 0f; t < time; t += Time.deltaTime)
        {
            float k = 1f - t / time;
            transform.localPosition = home + (Vector3)(Random.insideUnitCircle * strength * k * k);
            yield return null;
        }
        transform.localPosition = home;
        running = null;
    }

    void OnDisable() { transform.localPosition = home; }
}
