// Decompiled with JetBrains decompiler
// Type: Wish.Cataclysm
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Cataclysm : SpellUseItem
{
  [SerializeField]
  private GameObject rockSpinPrefab;
  public static float castTime = -30f;
  private FloatRef moveSpeedFloatRef = new FloatRef()
  {
    value = 1f
  };
  private FloatRef inputAdd = new FloatRef() { value = 1f };

  public override bool RemoveCostume => false;

  public static float Cooldown => 30f / Player.Instance.GetStat(StatType.SpellAttackSpeed);

  public override void UseDown1()
  {
    Vector2 offset = this.GetOffset();
    int nodeAmount = GameSave.Combat.GetNodeAmount("Combat10a");
    if ((double) Cataclysm.castTime + (double) Cataclysm.Cooldown > (double) Time.time || (double) Player.Instance.Mana < (double) this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)] || !this.Attack(offset, true) || Player.Instance.Invincible)
      return;
    this.StartCoroutine(this.Cast(nodeAmount));
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)]);
    this.SpellEvent(offset, ZeroFormatterSerializer.Serialize<SpellData>(new SpellData()
    {
      skillLevel = (byte) nodeAmount
    }));
    Cataclysm.castTime = Time.time;
  }

  public override void ReceiveUseEvent(Vector2 mousePosition, byte[] meta)
  {
    byte skillLevel = 1;
    SpellData data;
    if (UseItem.DeserializeMeta<SpellData>(meta, out data))
      skillLevel = data.skillLevel;
    this.Attack(mousePosition, true);
    this.StartCoroutine(this.Cast((int) skillLevel, false));
  }

  private IEnumerator Cast(int skillLevel, bool fromLocalPlayer = true)
  {
    Cataclysm cataclysm = this;
    cataclysm.Casting = true;
    cataclysm._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.3f / cataclysm.AttackSpeed());
    cataclysm._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.1f / cataclysm.AttackSpeed());
    DamageSource component = cataclysm.player.costumeHandler.SetCostume((RuntimeAnimatorController) null, cataclysm.rockSpinPrefab, 0.0f).GetComponent<DamageSource>();
    if (fromLocalPlayer)
      component.SetStatUser((IStatUser) Player.Instance);
    else
      component.SetupForNonLocalPlayer();
    cataclysm.StartCostume(skillLevel, fromLocalPlayer);
    cataclysm._swingAnimation = SwingAnimation.None;
    cataclysm.Casting = false;
  }

  private void StartCostume(int level, bool localPlayer)
  {
    if (localPlayer)
    {
      PlayerInput.AllowChangeActionBarItem = false;
      this.player.moveSpeedMultipliers.Add(this.moveSpeedFloatRef);
      Player.Instance.Invincible = true;
    }
    DOVirtual.Float(0.0f, 1f, (float) (level + 3), (TweenCallback<float>) (x =>
    {
      this.moveSpeedFloatRef.value = Mathf.Lerp(0.0f, 0.8f, x * 2f);
      this.inputAdd.value = Mathf.Lerp(0.0f, 0.25f, x * 2f);
    })).OnUpdate<Tweener>((TweenCallback) (() => this.player.inputAdd = this.player.rigidbody.velocity.normalized * this.inputAdd.value)).OnComplete<Tweener>((TweenCallback) (() => this.EndCostume(localPlayer)));
  }

  private void EndCostume(bool localPlayer)
  {
    if (localPlayer)
    {
      PlayerInput.AllowChangeActionBarItem = true;
      this.player.moveSpeedMultipliers.Remove(this.moveSpeedFloatRef);
      Player.Instance.Invincible = false;
    }
    this.player.costumeHandler.RemoveCostume();
    this.player.inputAdd = Vector2.zero;
  }
}
