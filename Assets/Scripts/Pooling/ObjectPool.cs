using System.Collections.Generic;
using UnityEngine;

public sealed class ObjectPool<T> where T : Component
{
    private readonly T prefab;
    private readonly Transform parent;
    private readonly Stack<T> inactive = new Stack<T>();
    private readonly HashSet<T> owned = new HashSet<T>();
    private readonly HashSet<T> inactiveLookup = new HashSet<T>();

    public int OwnedCount => owned.Count;
    public int InactiveCount => inactive.Count;

    public ObjectPool(T prefab, Transform parent, int prewarmCount)
    {
        this.prefab = prefab;
        this.parent = parent;

        if (prefab == null)
        {
            throw new System.ArgumentNullException(nameof(prefab));
        }

        Prewarm(prewarmCount);
    }

    public T Get()
    {
        T instance = inactive.Count > 0 ? inactive.Pop() : CreateInstance();
        inactiveLookup.Remove(instance);
        instance.gameObject.SetActive(true);
        return instance;
    }

    public bool Release(T instance)
    {
        if (instance == null || !owned.Contains(instance) || inactiveLookup.Contains(instance))
        {
            return false;
        }

        instance.gameObject.SetActive(false);
        instance.transform.SetParent(parent, false);
        inactive.Push(instance);
        inactiveLookup.Add(instance);
        return true;
    }

    public bool Owns(T instance)
    {
        return instance != null && owned.Contains(instance);
    }

    public bool IsInactive(T instance)
    {
        return instance != null && inactiveLookup.Contains(instance);
    }

    private void Prewarm(int count)
    {
        for (int i = 0; i < count; i++)
        {
            T instance = CreateInstance();
            Release(instance);
        }
    }

    private T CreateInstance()
    {
        T instance = Object.Instantiate(prefab, parent);
        owned.Add(instance);
        return instance;
    }
}
