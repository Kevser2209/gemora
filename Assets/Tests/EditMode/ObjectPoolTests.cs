using NUnit.Framework;
using UnityEngine;

public class ObjectPoolTests
{
    private GameObject prefabObject;
    private Transform parent;

    [SetUp]
    public void SetUp()
    {
        prefabObject = new GameObject("PoolPrefab");
        prefabObject.AddComponent<PoolTestDummy>();
        parent = new GameObject("PoolParent").transform;
    }

    [TearDown]
    public void TearDown()
    {
        if (prefabObject != null)
        {
            Object.DestroyImmediate(prefabObject);
        }

        if (parent != null)
        {
            Object.DestroyImmediate(parent.gameObject);
        }
    }

    [Test]
    public void Release_RejectsDuplicateReturns()
    {
        ObjectPool<PoolTestDummy> pool = new ObjectPool<PoolTestDummy>(
            prefabObject.GetComponent<PoolTestDummy>(),
            parent,
            1);

        PoolTestDummy instance = pool.Get();
        Assert.IsTrue(pool.Release(instance));
        Assert.IsFalse(pool.Release(instance));
        Assert.AreEqual(1, pool.InactiveCount);
    }

    [Test]
    public void Get_ReusesReleasedInstance()
    {
        ObjectPool<PoolTestDummy> pool = new ObjectPool<PoolTestDummy>(
            prefabObject.GetComponent<PoolTestDummy>(),
            parent,
            1);

        PoolTestDummy first = pool.Get();
        int ownedAfterGet = pool.OwnedCount;
        Assert.IsTrue(pool.Release(first));

        PoolTestDummy second = pool.Get();
        Assert.AreSame(first, second);
        Assert.AreEqual(ownedAfterGet, pool.OwnedCount);
        Assert.IsTrue(second.gameObject.activeSelf);
    }
}
