using UnityEngine;

public class JuiceManager : MonoBehaviour
{
    public static JuiceManager Instance { get; private set; }

    [Header("Particle prefabs (Looping off, Stop Action Destroy)")]
    [SerializeField] ParticleSystem hitFx;
    [SerializeField] ParticleSystem deathFx;
    [SerializeField] ParticleSystem hurtFx;
    [SerializeField] ParticleSystem pickupFx;
    [SerializeField] ParticleSystem landFx;
    [SerializeField] ParticleSystem winFx;
    [SerializeField] ParticleSystem muzzleFx;

    [Header("Camera / time")]
    [SerializeField] CameraShake shake;     
    [SerializeField] HitStop hitStop;

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60; 
        if (!shake && Camera.main) shake = Camera.main.GetComponent<CameraShake>();
        if (!hitStop) hitStop = GetComponent<HitStop>();
    }

    void OnDestroy() { if (Instance == this) Instance = null; }


    public static void EnemyHit(Vector3 p, HitFlash flash)
    {
        if (!Ready) return;
        Instance.Spawn(Instance.hitFx, p);
        if (flash) flash.Flash();
        Instance.Shake(0.15f, 0.10f);
        Instance.Freeze(0.04f);
    }

    public static void EnemyDefeated(Vector3 p, HitFlash flash, float dissolveTime = 0.8f)
    {
        if (!Ready) return;
        Instance.Spawn(Instance.deathFx, p);
        if (flash) flash.Dissolve(dissolveTime);
        Instance.Shake(0.2f, 0.15f);
        Instance.Freeze(0.06f);
    }

    public static void PlayerHurt(Vector3 p, HitFlash flash)
    {
        if (!Ready) return;
        Instance.Spawn(Instance.hurtFx, p);
        if (flash) flash.Flash();
        Instance.Shake(0.25f, 0.20f);
        Instance.Freeze(0.05f);
    }

    public static void Pickup(Vector3 p)  { if (Ready) Instance.Spawn(Instance.pickupFx, p); }
    public static void Land(Vector3 p)    { if (Ready) Instance.Spawn(Instance.landFx, p); }
    public static void Muzzle(Vector3 p)  { if (Ready) Instance.Spawn(Instance.muzzleFx, p); }

    public static void Slam(Vector3 p)
    {
        if (!Ready) return;
        Instance.Spawn(Instance.landFx, p);
        Instance.Shake(0.2f, 0.18f);
    }

    public static void Win(Vector3 p)
    {
        if (!Ready) return;
        Instance.Spawn(Instance.winFx, p);
        Instance.Shake(0.3f, 0.12f);
    }

    public static void CancelHitStop() { if (Instance && Instance.hitStop) Instance.hitStop.Cancel(); }


    static bool Ready => Instance != null && JuiceSwitch.On;

    void Spawn(ParticleSystem prefab, Vector3 p)
    {
        if (!prefab) return;
        p.z = 0f; 
        Instantiate(prefab, p, Quaternion.identity);
    }

    void Shake(float t, float s)  { if (shake) shake.Shake(t, s); }
    void Freeze(float s)          { if (hitStop) hitStop.Freeze(s); }
}
