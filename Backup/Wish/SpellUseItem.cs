// Decompiled with JetBrains decompiler
// Type: Wish.SpellUseItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SpellUseItem : Weapon
{
  [SerializeField]
  protected List<float> manaCost;

  public bool Casting { get; protected set; }

  public byte SpellSlot { get; set; }

  public override bool Using => this.Casting;

  protected void SpellEvent(Vector2 offset, byte[] meta = null)
  {
    switch (this.SpellSlot)
    {
      case 1:
        UnityAction<Vector2, byte[]> spell1Event = Player.spell1Event;
        if (spell1Event == null)
          break;
        spell1Event(offset, meta);
        break;
      case 2:
        UnityAction<Vector2, byte[]> spell2Event = Player.spell2Event;
        if (spell2Event == null)
          break;
        spell2Event(offset, meta);
        break;
      case 3:
        UnityAction<Vector2, byte[]> spell3Event = Player.spell3Event;
        if (spell3Event == null)
          break;
        spell3Event(offset, meta);
        break;
      case 4:
        UnityAction<Vector2, byte[]> spell4Event = Player.spell4Event;
        if (spell4Event == null)
          break;
        spell4Event(offset, meta);
        break;
    }
  }
}
