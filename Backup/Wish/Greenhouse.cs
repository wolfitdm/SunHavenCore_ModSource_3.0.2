// Decompiled with JetBrains decompiler
// Type: Wish.Greenhouse
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class Greenhouse : Decoration
{
  [SerializeField]
  private ScenePortalSpot _portal;
  public Season season;

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.GreenhousePortalSpots[(int) this.season] = new SerializedVector3(this._portal.transform.position.x, this._portal.transform.position.y, (float) decorationData.sceneID);
    this._portal.SetPlayerHouseNumber((int) this.season);
  }
}
