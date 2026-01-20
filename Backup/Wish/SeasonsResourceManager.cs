// Decompiled with JetBrains decompiler
// Type: Wish.SeasonsResourceManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-10002)]
public class SeasonsResourceManager : MonoBehaviour
{
  public static SeasonsResourceManager Instance;
  public string seasonPrefabLabel;
  private GameObject curSeason;
  private AsyncOperationHandle<GameObject> handle;

  private void Awake()
  {
    if ((bool) (UnityEngine.Object) SeasonsResourceManager.Instance)
      return;
    SeasonsResourceManager.Instance = this;
  }

  public void Start() => this.StartCoroutine(this.InstantiateSeasonalGameobjectRoutine());

  public void UnloadSeasonalPrefabNow()
  {
    this.CleanupSeasonalPrefab(nameof (UnloadSeasonalPrefabNow));
  }

  private void OnDisable() => this.CleanupSeasonalPrefab(nameof (OnDisable));

  private void OnDestroy() => this.CleanupSeasonalPrefab(nameof (OnDestroy));

  private void CleanupSeasonalPrefab(string calledFrom)
  {
    bool flag1 = (UnityEngine.Object) this.curSeason != (UnityEngine.Object) null;
    bool flag2 = this.handle.IsValid();
    Debug.Log((object) $"CleanupSeasonalPrefab called from {calledFrom}. isCurSeasonNotNull={flag1.ToString()} isHandleValid={flag2.ToString()}");
    if ((UnityEngine.Object) this.curSeason != (UnityEngine.Object) null)
    {
      Debug.Log((object) ("DestroyUtilities.DestroyDebug curSeason.  InstanceID=" + this.curSeason.GetInstanceID().ToString()));
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curSeason);
    }
    if (!this.handle.IsValid())
      return;
    Debug.Log((object) ("Addressables Release handle.  handle=" + this.handle.DebugName));
    Addressables.Release<GameObject>(this.handle);
  }

  private IEnumerator InstantiateSeasonalGameobjectRoutine()
  {
    SingletonBehaviour<ScenePortalManager>.Instance.thingsBlockingInitialization.Add((object) this.seasonPrefabLabel);
    while (SingletonBehaviour<GameSave>.Instance.CurrentWorld == null)
      yield return (object) null;
    string resourceName = this.ResourceName();
    this.handle = Addressables.LoadAssetAsync<GameObject>((object) resourceName);
    this.handle.Completed += (Action<AsyncOperationHandle<GameObject>>) (operationHandle =>
    {
      if (operationHandle.Status == AsyncOperationStatus.Succeeded)
      {
        this.curSeason = UnityEngine.Object.Instantiate<GameObject>(this.handle.Result);
        SingletonBehaviour<ScenePortalManager>.Instance.thingsBlockingInitialization.Remove((object) this.seasonPrefabLabel);
      }
      else
        Debug.LogError((object) ("Failed to load seasonal prefab with label: " + resourceName));
    });
  }

  private string ResourceName()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Summer:
        return this.seasonPrefabLabel + "_Summer";
      case Season.Fall:
        return this.seasonPrefabLabel + "_Fall";
      case Season.Winter:
        return this.seasonPrefabLabel + "_Winter";
      default:
        return this.seasonPrefabLabel + "_Spring";
    }
  }
}
