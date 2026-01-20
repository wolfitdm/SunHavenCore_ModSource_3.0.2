// Decompiled with JetBrains decompiler
// Type: Wish.Costume
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Costume : UseItem
{
  public GameObject smokeBomb;
  public RuntimeAnimatorController animator;
  public GameObject prefab;
  public bool isObject;
  public float setObjectOffSet;
  private float objectOffSet;
  private bool canChangeCostume = true;
  private FloatRef moveSpeedFloatRef = new FloatRef()
  {
    value = 0.0f
  };
  private FloatRef jumpFloatRef = new FloatRef()
  {
    value = 0.3f
  };

  public override bool RemoveCostume => false;

  protected void OnDisable()
  {
    this.player.moveSpeedMultipliers.Remove(this.moveSpeedFloatRef);
    this.player.jumpMultipliers.Remove(this.jumpFloatRef);
  }

  public override void UseDown1()
  {
    if (!this.canChangeCostume)
      return;
    if (this.player.costumeHandler.InCostume)
    {
      this.StartRemoveCostume();
      UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
      if (useEvent == null)
        return;
      useEvent(this.GetOffset(), ZeroFormatterSerializer.Serialize<BoolData>(new BoolData()
      {
        active = false
      }));
    }
    else
    {
      UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
      if (useEvent != null)
        useEvent(this.GetOffset(), ZeroFormatterSerializer.Serialize<BoolData>(new BoolData()
        {
          active = true
        }));
      this.SetCostume();
    }
  }

  public override void ReceiveUseEvent(Vector2 offset, byte[] meta)
  {
    bool flag = true;
    BoolData data;
    if (UseItem.DeserializeMeta<BoolData>(meta, out data))
      flag = data.active;
    if (flag)
      this.SetCostume();
    else
      this.StartRemoveCostume();
  }

  private void SetCostume()
  {
    this.objectOffSet = !this.isObject ? 0.0f : this.setObjectOffSet;
    this.canChangeCostume = false;
    this.player.facingDirection = Direction.South;
    this.player.overrideFacingDirection = true;
    this.player.moveSpeedMultipliers.Add(this.moveSpeedFloatRef);
    this.player.jumpMultipliers.Add(this.jumpFloatRef);
    this.player.UnMount();
    this.player.SetPlayerAnimation(new PlayerAnimation()
    {
      facingDirection = Direction.South,
      hideUseItem = true,
      hold = WeaponHold.NoGrip,
      swing = SwingAnimation.SpellCharge
    });
    DOVirtual.DelayedCall(0.5652174f, (TweenCallback) (() => AudioManager.Instance.PlayAudio(Player.Instance.costumeHandler.SFX_Potion, 1f)));
    DOVirtual.DelayedCall(0.65f, (TweenCallback) (() =>
    {
      this.player.costumeHandler.SetCostume(this.animator, this.prefab, this.objectOffSet);
      this.canChangeCostume = true;
      this.player.overrideFacingDirection = false;
      this.player.CancelPlayerAnimation();
      this.player.moveSpeedMultipliers.Remove(this.moveSpeedFloatRef);
      this.player.jumpMultipliers.Remove(this.jumpFloatRef);
    }));
    ParticleManager.Instance.InstantiateAnimation(this.smokeBomb, this.player.Graphics.position + new Vector3(-0.05f, -0.05f), this.player.Graphics, false);
  }

  private void StartRemoveCostume()
  {
    DOVirtual.DelayedCall(0.52f, (TweenCallback) (() => AudioManager.Instance.PlayAudio(Player.Instance.costumeHandler.SFX_Potion, 1f)));
    DOVirtual.DelayedCall(0.65f, (TweenCallback) (() => this.player.costumeHandler.RemoveCostume()));
    ParticleManager.Instance.InstantiateAnimation(this.smokeBomb, this.player.Graphics.position + new Vector3(-0.05f, -0.05f), this.player.Graphics, false);
  }
}
