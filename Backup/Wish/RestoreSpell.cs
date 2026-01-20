// Decompiled with JetBrains decompiler
// Type: Wish.RestoreSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class RestoreSpell : SpellUseItem
{
  public Race race;
  public int health;
  public int mana;
  public float percentHealth;
  public float percentMana;
  public static float angelCastTime = -180f;
  public static float elementalCastTime = -180f;

  public static float AngelCooldown => 180f / Player.Instance.GetStat(StatType.SpellAttackSpeed);

  public static float ElementalCooldown
  {
    get => 180f / Player.Instance.GetStat(StatType.SpellAttackSpeed);
  }

  public override void UseDown1()
  {
    Vector2 offset = Utilities.DirectionFromMouse((Vector2) Input.mousePosition, (Vector2) (this.player.transform.position + new Vector3(0.0f, 0.707106769f - this.player.Graphics.position.z, 0.0f)));
    if (this.race == Race.Elemental)
    {
      if ((double) RestoreSpell.elementalCastTime + (double) RestoreSpell.ElementalCooldown > (double) Time.time || (double) Player.Instance.Mana < (double) this.manaCost[0] || !this.Attack(offset))
        return;
      this.StartCoroutine(this.Cast());
      Player.Instance.UseMana(this.manaCost[0]);
      this.SpellEvent(offset);
      RestoreSpell.elementalCastTime = Time.time;
    }
    else
    {
      if ((double) RestoreSpell.angelCastTime + (double) RestoreSpell.AngelCooldown > (double) Time.time || (double) Player.Instance.Mana < (double) this.manaCost[0] || !this.Attack(offset))
        return;
      this.StartCoroutine(this.Cast());
      Player.Instance.UseMana(this.manaCost[0]);
      this.SpellEvent(offset);
      RestoreSpell.angelCastTime = Time.time;
    }
  }

  public override void ReceiveUseEvent(Vector2 mousePosition, byte[] meta)
  {
    this.Attack(mousePosition);
    this.StartCoroutine(this.Cast(false));
  }

  public IEnumerator CastBuff(bool fromLocalPlayer = true)
  {
    if (this.health > 0)
      Player.Instance.Heal((float) this.health);
    if (this.mana > 0)
      Player.Instance.AddMana((float) this.mana);
    if ((double) this.percentHealth > 0.0)
      Player.Instance.Heal(Player.Instance.MaxHealth * this.percentHealth);
    if ((double) this.percentMana > 0.0)
    {
      Player.Instance.AddMana(Player.Instance.MaxMana * this.percentMana);
      yield break;
    }
  }

  private IEnumerator Cast(bool fromLocalPlayer = true)
  {
    RestoreSpell restoreSpell = this;
    restoreSpell.Casting = true;
    restoreSpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.2f / restoreSpell.AttackSpeed());
    restoreSpell._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.08f / restoreSpell.AttackSpeed());
    restoreSpell.StartCoroutine(restoreSpell.CastBuff(fromLocalPlayer));
    yield return (object) new WaitForSeconds(0.25f / restoreSpell.AttackSpeed());
    restoreSpell._swingAnimation = SwingAnimation.None;
    restoreSpell.Casting = false;
  }
}
