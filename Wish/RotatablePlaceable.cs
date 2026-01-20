// Decompiled with JetBrains decompiler
// Type: Wish.RotatablePlaceable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class RotatablePlaceable : Placeable
{
  [SerializeField]
  public List<Sprite> _previewSprites;

  protected override Sprite PreviewSprite => this._previewSprites[(int) this.variation];

  protected override bool Rotateable => true;

  protected override void ModifyMeta(ref byte[] meta, Vector3Int placeSpot)
  {
    meta = ZeroFormatterSerializer.Serialize<FenceData>(new FenceData()
    {
      variation = (int) this.variation
    });
  }

  private void Update()
  {
    if (!PlayerInput.GetButtonDown(Button.Rotate))
      return;
    this.variation = (byte) (((int) this.variation + 1) % 4);
    this.MakeDecorationPreview(this.variation);
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    if (!this.player.IsOwner)
      return;
    PlayerInput.RemoveDisableButton("rotationPlaceable", Button.Spell1);
    PlayerInput.RemoveDisableButton("rotationPlaceable", Button.Spell2);
    PlayerInput.RemoveDisableButton("rotationPlaceable", Button.Spell3);
    PlayerInput.RemoveDisableButton("rotationPlaceable", Button.Spell4);
  }

  public override void SetPlayer(Player player)
  {
    base.SetPlayer(player);
    if (!player.IsOwner)
      return;
    PlayerInput.AddDisableButton("rotationPlaceable", Button.Spell1);
    PlayerInput.AddDisableButton("rotationPlaceable", Button.Spell2);
    PlayerInput.AddDisableButton("rotationPlaceable", Button.Spell3);
    PlayerInput.AddDisableButton("rotationPlaceable", Button.Spell4);
  }
}
