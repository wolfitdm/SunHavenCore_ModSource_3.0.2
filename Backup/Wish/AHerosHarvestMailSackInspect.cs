// Decompiled with JetBrains decompiler
// Type: Wish.AHerosHarvestMailSackInspect
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class AHerosHarvestMailSackInspect : Inspectable
{
  [SerializeField]
  private AHerosHarvest3Cutscene aHerosHarvest3Cutscene;

  public override void InteractionAction()
  {
  }

  public override void EndInteractionAction() => this.aHerosHarvest3Cutscene.Begin();
}
