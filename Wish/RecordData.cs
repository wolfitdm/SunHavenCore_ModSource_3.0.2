// Decompiled with JetBrains decompiler
// Type: Wish.RecordData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "RecordData", menuName = "Items/RecordData", order = 6)]
[Serializable]
public class RecordData : ItemData
{
  public AssetReference recordMusicAssetReference;
  public float recordVolume = 0.25f;
  private AsyncOperationHandle<AudioClip> loadHandle;

  public void LoadRecordMusic(UnityAction<AudioClip> onLoad)
  {
    this.loadHandle = Addressables.LoadAssetAsync<AudioClip>((object) this.recordMusicAssetReference);
    if (this.loadHandle.IsValid() && (UnityEngine.Object) this.loadHandle.Result != (UnityEngine.Object) null)
    {
      UnityAction<AudioClip> unityAction = onLoad;
      if (unityAction == null)
        return;
      unityAction(this.loadHandle.Result);
    }
    else
      this.loadHandle.Completed += (Action<AsyncOperationHandle<AudioClip>>) (x =>
      {
        if (x.Status != AsyncOperationStatus.Succeeded)
          return;
        UnityAction<AudioClip> unityAction = onLoad;
        if (unityAction == null)
          return;
        unityAction(x.Result);
      });
  }
}
