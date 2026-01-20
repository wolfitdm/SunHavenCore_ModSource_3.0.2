// Decompiled with JetBrains decompiler
// Type: Wish.PetData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "Pet", menuName = "Items/Pet", order = 6)]
[Serializable]
public class PetData : ItemData
{
  public override Item GetItem() => (Item) new PetItem(this.id);

  public override Item GenerateItem() => (Item) new PetItem(this.id);
}
