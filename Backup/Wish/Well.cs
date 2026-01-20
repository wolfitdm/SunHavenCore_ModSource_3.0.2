// Decompiled with JetBrains decompiler
// Type: Wish.Well
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public class Well : Decoration
{
  protected virtual void OnMouseOver()
  {
    if ((double) (Player.Instance.transform.position - this.transform.position).magnitude < 3.0 && !UIHandler.InventoryOpen)
    {
      MouseVisualManager.Instance.SetUse();
      WateringCan.OverWaterSource = true;
    }
    else
    {
      MouseVisualManager.Instance.SetDefault();
      WateringCan.OverWaterSource = false;
    }
  }

  protected virtual void OnMouseExit()
  {
    WateringCan.OverWaterSource = false;
    MouseVisualManager.Instance.SetDefault();
  }

  protected new void OnDisable()
  {
    WateringCan.OverWaterSource = false;
    MouseVisualManager.Instance.SetDefault();
  }

  private void Update()
  {
    if ((double) (Player.Instance.transform.position - this.transform.position).magnitude < 3.0 && !UIHandler.InventoryOpen)
      WateringCan.OverWaterSource = true;
    else
      WateringCan.OverWaterSource = false;
  }
}
