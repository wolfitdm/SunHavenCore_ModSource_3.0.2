// Decompiled with JetBrains decompiler
// Type: Wish.BossResourceManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-10002)]
public class BossResourceManager : MonoBehaviour
{
  public string bossPrefabLabel;
  private GameObject curBoss;
  private AsyncOperationHandle<GameObject> handle;

  public void Start() => this.InstantiateSeasonalGameobject();

  private void OnDisable()
  {
    if ((UnityEngine.Object) this.curBoss != (UnityEngine.Object) null)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curBoss);
    if (!this.handle.IsValid())
      return;
    Addressables.Release<GameObject>(this.handle);
  }

  private void InstantiateSeasonalGameobject()
  {
    if (Settings.DisableSeasonalBosses)
      return;
    string resourceName = this.ResourceName();
    if (resourceName == null)
      return;
    SingletonBehaviour<ScenePortalManager>.Instance.thingsBlockingInitialization.Add((object) this.bossPrefabLabel);
    this.handle = Addressables.LoadAssetAsync<GameObject>((object) resourceName);
    this.handle.Completed += (Action<AsyncOperationHandle<GameObject>>) (operationHandle =>
    {
      if (operationHandle.Status == AsyncOperationStatus.Succeeded)
      {
        this.curBoss = UnityEngine.Object.Instantiate<GameObject>(this.handle.Result);
        SingletonBehaviour<ScenePortalManager>.Instance.thingsBlockingInitialization.Remove((object) this.bossPrefabLabel);
      }
      else
        Debug.LogError((object) ("Failed to load boss prefab with label: " + resourceName));
    });
  }

  private string ResourceName()
  {
    if (this.CheckWeedilSpawn())
      return "Boss_Weed_Farm_Group";
    if (this.CheckHermanSpawn())
      return "Boss_Fishing_Group";
    return this.CheckKrustySpawn() ? "Boss_Rock_Group" : (string) null;
  }

  private bool CheckWeedilSpawn()
  {
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WeedilCanSpawn") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WeedilDefeated");
  }

  private bool CheckHermanSpawn()
  {
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HermanCanSpawn") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HermanDefeated");
  }

  private bool CheckKrustySpawn()
  {
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("KrustyCanSpawn") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("KrustyDefeated");
  }
}
