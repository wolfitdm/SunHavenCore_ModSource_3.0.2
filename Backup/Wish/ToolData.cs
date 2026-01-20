// Decompiled with JetBrains decompiler
// Type: Wish.ToolData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "ToolData", menuName = "Items/ToolData", order = 11)]
[Serializable]
public class ToolData : ItemData
{
  public ProfessionType profession;
  public int requiredLevel;

  public override Item GetItem() => (Item) new ToolItem(this.id);

  public override Item GenerateItem() => (Item) new ToolItem(this.id);
}
