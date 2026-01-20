// Decompiled with JetBrains decompiler
// Type: Wish.ButterflyRingEquipFunction
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "ButterflyRingEquipFunction", menuName = "ArmorEquipFunction/ButterflyRingEquipFunction", order = 8)]
[Serializable]
public class ButterflyRingEquipFunction : ArmorEquipFunction
{
  public float timeBetweenDodges = 30f;
  public GameObject butterfly;
  private float dodgeTimer;
  private GameObject newGlow;
  private Tween activeTween;

  public override void EquipArmor(Player player, bool vanity)
  {
    this.dodgeTimer = Time.time;
    player.onPreReceiveDamage += new UnityAction<DamageInfo>(this.OnPreHit);
    this.newGlow = UnityEngine.Object.Instantiate<GameObject>(this.butterfly, player.AnimationLayers.transform);
    this.newGlow.name = "Butterfly";
    this.newGlow.transform.localPosition = new Vector3(0.0f, 0.0f, -3f);
    this.SetVisual();
    DOVirtual.Float(0.0f, 360f, 2f, (TweenCallback<float>) (x => this.newGlow.transform.localPosition = new Vector3((float) ((double) Mathf.Sin(x * ((float) Math.PI / 180f)) * 0.25 - 1.5), (float) ((double) Mathf.Cos(x * ((float) Math.PI / 180f)) * 0.6600000262260437 + 0.125), -1f))).SetLoops<Tweener>(-1, LoopType.Restart).SetEase<Tweener>(Ease.Linear);
  }

  private void SetVisual()
  {
    Tween activeTween = this.activeTween;
    if (activeTween != null)
      activeTween.Kill();
    this.newGlow.SetActive(false);
    this.activeTween = DOVirtual.DelayedCall(this.timeBetweenDodges, (TweenCallback) (() => this.newGlow.SetActive(true)), false);
  }

  public override void UnequipArmor(Player player, bool vanity)
  {
    player.onPreReceiveDamage -= new UnityAction<DamageInfo>(this.OnPreHit);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) player.AnimationLayers.transform.Find("Butterfly").gameObject);
  }

  private void OnPreHit(DamageInfo damage)
  {
    if ((double) Time.time < (double) this.dodgeTimer + (double) this.timeBetweenDodges)
      return;
    this.dodgeTimer = Time.time;
    damage.damage = 0.0f;
    damage.knockBack = 0.0f;
    damage.dodge = true;
    this.SetVisual();
  }
}
