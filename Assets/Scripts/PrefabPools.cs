using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public static class PrefabPools
{
    public static bool Enabled = true;

    public static int CountAll { get; private set; }

    static readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        pools.Clear();
        CountAll = 0;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    static void OnSceneUnloaded(Scene _)
    {
        pools.Clear();
        CountAll = 0;
    }

    public static GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!Enabled) return Object.Instantiate(prefab, position, rotation);

        if (!pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
        {
            pool = new ObjectPool<GameObject>(
                createFunc: () => Create(prefab),
                actionOnGet: null,
                actionOnRelease: go => go.SetActive(false),
                actionOnDestroy: go => { if (go != null) Object.Destroy(go); },
                collectionCheck: false, defaultCapacity: 16, maxSize: 128);
            pools[prefab] = pool;
        }

        GameObject obj = pool.Get();
        obj.GetComponent<PooledObject>().inPool = false;
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj;
    }

    static GameObject Create(GameObject prefab)
    {
        GameObject go = Object.Instantiate(prefab);
        go.SetActive(false);
        CountAll++;

        PooledObject po = go.AddComponent<PooledObject>();
        po.pool = pools[prefab];
        po.inPool = true;

        ParticleSystem ps = go.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ParticleSystem.MainModule main = ps.main;
            main.stopAction = ParticleSystemStopAction.Callback;
            go.AddComponent<PooledParticle>();
        }
        return go;
    }

    public static void Release(GameObject obj)
    {
        if (obj == null) return;

        PooledObject po = obj.GetComponent<PooledObject>();
        if (po == null || po.pool == null)
        {
            Object.Destroy(obj);
            return;
        }
        if (po.inPool) return;

        po.inPool = true;
        po.pool.Release(obj);
    }

    public static void PlayFx(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return;
        position.z = 0f;

        if (!Enabled || prefab.GetComponent<ParticleSystem>() == null)
        {
            Object.Instantiate(prefab, position, Quaternion.identity);
            return;
        }

        GameObject fx = Get(prefab, position, Quaternion.identity);
        ParticleSystem ps = fx.GetComponent<ParticleSystem>();
        ps.Clear(true);
        ps.Play(true);
    }
}

public class PooledObject : MonoBehaviour
{
    [System.NonSerialized] public ObjectPool<GameObject> pool;
    [System.NonSerialized] public bool inPool;
}

public class PooledParticle : MonoBehaviour
{
    void OnParticleSystemStopped() => PrefabPools.Release(gameObject);
}