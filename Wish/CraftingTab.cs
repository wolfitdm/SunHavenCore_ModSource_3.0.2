// Decompiled with JetBrains decompiler
// Type: Wish.CraftingTab
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class CraftingTab : MonoBehaviour
{
  public CraftingTable table;
  public string FilterBy;
  public bool IsActive;

  private void OnEnable()
  {
  }

  public void SortTab()
  {
    this.table.CancelInitialize();
    this.table.Filter(this.FilterBy);
  }
}
