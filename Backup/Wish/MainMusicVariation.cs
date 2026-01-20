// Decompiled with JetBrains decompiler
// Type: Wish.MainMusicVariation
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

public class MainMusicVariation : MonoBehaviour
{
  public List<AssetReference> mainMusicReferences;
  private AsyncOperationHandle<GameObject> musicHandle;

  private void Start()
  {
    if ((bool) (Object) Player.Instance)
      this.StartMusic();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.StartMusic);
  }

  private void OnDestroy()
  {
    if (!this.musicHandle.IsValid())
      return;
    Addressables.Release<GameObject>(this.musicHandle);
  }

  private void StartMusic()
  {
    this.musicHandle = this.mainMusicReferences[DayCycle.Day % this.mainMusicReferences.Count].InstantiateAsync();
  }
}
