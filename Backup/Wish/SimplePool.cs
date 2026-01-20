// Decompiled with JetBrains decompiler
// Type: Wish.SimplePool
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public static class SimplePool
{
  private const int DEFAULT_POOL_SIZE = 3;
  private static Dictionary<GameObject, SimplePool.Pool> pools;

  private static void Init(GameObject prefab = null, int qty = 3)
  {
    if (SimplePool.pools == null)
      SimplePool.pools = new Dictionary<GameObject, SimplePool.Pool>();
    if (!((Object) prefab != (Object) null) || SimplePool.pools.ContainsKey(prefab))
      return;
    SimplePool.pools[prefab] = new SimplePool.Pool(prefab, qty);
  }

  public static void Preload(GameObject prefab, int qty = 1)
  {
    SimplePool.Init(prefab, qty);
    GameObject[] gameObjectArray = new GameObject[qty];
    for (int index = 0; index < qty; ++index)
      gameObjectArray[index] = SimplePool.Spawn(prefab, Vector3.zero, Quaternion.identity);
    for (int index = 0; index < qty; ++index)
      SimplePool.Despawn(gameObjectArray[index]);
  }

  public static GameObject Spawn(GameObject prefab, Vector3 pos, Quaternion rot)
  {
    SimplePool.Init(prefab);
    return SimplePool.pools[prefab].Spawn(pos, rot);
  }

  public static void Despawn(GameObject obj)
  {
    SimplePool.PoolMember component = obj.GetComponent<SimplePool.PoolMember>();
    if ((Object) component == (Object) null)
    {
      Debug.Log((object) $"Object '{obj.name}' wasn't spawned from a pool. Destroying it instead.");
      DestroyUtilities.DestroyDebug((Object) obj);
    }
    else
      component.myPool.Despawn(obj);
  }

  private class Pool
  {
    private int nextId = 1;
    private Stack<GameObject> inactive;
    private GameObject prefab;

    public Pool(GameObject prefab, int initialQty)
    {
      this.prefab = prefab;
      this.inactive = new Stack<GameObject>(initialQty);
    }

    public GameObject Spawn(Vector3 pos, Quaternion rot)
    {
      GameObject gameObject;
      if (this.inactive.Count == 0)
      {
        gameObject = Object.Instantiate<GameObject>(this.prefab, pos, rot);
        gameObject.name = $"{this.prefab.name} ({this.nextId++.ToString()})";
        gameObject.AddComponent<SimplePool.PoolMember>().myPool = this;
      }
      else
      {
        gameObject = this.inactive.Pop();
        if ((Object) gameObject == (Object) null)
          return this.Spawn(pos, rot);
      }
      gameObject.transform.position = pos;
      gameObject.transform.rotation = rot;
      gameObject.SetActive(true);
      return gameObject;
    }

    public void Despawn(GameObject obj)
    {
      obj.SetActive(false);
      this.inactive.Push(obj);
    }
  }

  private class PoolMember : MonoBehaviour
  {
    public SimplePool.Pool myPool;
  }
}
