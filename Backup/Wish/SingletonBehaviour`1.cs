// Decompiled with JetBrains decompiler
// Type: Wish.SingletonBehaviour`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using UnityEngine;

#nullable disable
namespace Wish;

public class SingletonBehaviour<T> : SerializedMonoBehaviour where T : SerializedMonoBehaviour
{
  private static T _instance;
  private static bool _isInitialized;

  public static T Instance
  {
    get
    {
      if (!SingletonBehaviour<T>._isInitialized || (Object) SingletonBehaviour<T>._instance == (Object) null)
        SingletonBehaviour<T>.Initialize();
      return SingletonBehaviour<T>._instance;
    }
  }

  private static void Initialize()
  {
    SingletonBehaviour<T>._instance = Object.FindObjectOfType<T>();
    if ((Object) SingletonBehaviour<T>._instance == (Object) null)
      return;
    SingletonBehaviour<T>._isInitialized = true;
  }

  protected virtual void Awake()
  {
    if ((Object) SingletonBehaviour<T>._instance != (Object) null && (Object) SingletonBehaviour<T>._instance != (Object) this)
      return;
    SingletonBehaviour<T>._instance = this as T;
    SingletonBehaviour<T>._isInitialized = true;
  }

  protected virtual void OnDestroy()
  {
    if (!((Object) SingletonBehaviour<T>._instance == (Object) this))
      return;
    SingletonBehaviour<T>._instance = default (T);
    SingletonBehaviour<T>._isInitialized = false;
  }
}
