// Decompiled with JetBrains decompiler
// Type: Wish.DemonicRushSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class DemonicRushSpell : SpellUseItem
{
  private const float duration = 10f;
  private static StatBuff demonBuff;
  public static float castTime;
  [SerializeField]
  private GameObject demonBuffPrefab;

  public static float Cooldown => 180f / Player.Instance.GetStat(StatType.SpellAttackSpeed);

  public override void UseDown1()
  {
    Vector2 offset = Utilities.DirectionFromMouse((Vector2) Input.mousePosition, (Vector2) (this.player.transform.position + new Vector3(0.0f, 0.707106769f - this.player.Graphics.position.z, 0.0f)));
    if ((double) DemonicRushSpell.castTime + (double) DemonicRushSpell.Cooldown > (double) Time.time || (double) Player.Instance.Mana < (double) this.manaCost[0] || !this.Attack(offset))
      return;
    this.StartCoroutine(this.Cast());
    Player.Instance.UseMana(this.manaCost[0]);
    this.SpellEvent(offset);
    DemonicRushSpell.castTime = Time.time;
  }

  public override void ReceiveUseEvent(Vector2 mousePosition, byte[] meta)
  {
    this.Attack(mousePosition);
    this.StartCoroutine(this.Cast(false));
  }

  public IEnumerator CastBuff(bool fromLocalPlayer = true)
  {
    if (fromLocalPlayer)
    {
      DemonicRushSpell.demonBuff.entity = (Entity) Player.Instance;
      Player.Instance.FinishBuff(BuffType.DemonRush);
      Player.Instance.ReceiveBuff(BuffType.DemonRush, (Buff) DemonicRushSpell.demonBuff);
      yield break;
    }
  }

  private IEnumerator Cast(bool fromLocalPlayer = true)
  {
    DemonicRushSpell demonicRushSpell = this;
    demonicRushSpell.Casting = true;
    demonicRushSpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.2f / demonicRushSpell.AttackSpeed());
    demonicRushSpell._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.08f / demonicRushSpell.AttackSpeed());
    demonicRushSpell.StartCoroutine(demonicRushSpell.CastBuff(fromLocalPlayer));
    yield return (object) new WaitForSeconds(0.25f / demonicRushSpell.AttackSpeed());
    demonicRushSpell._swingAnimation = SwingAnimation.None;
    demonicRushSpell.Casting = false;
  }

  static DemonicRushSpell()
  {
    StatBuff statBuff = new StatBuff();
    statBuff.stats = new List<Stat>()
    {
      new Stat(StatType.Movespeed, 0.6f)
    };
    statBuff.entity = (Entity) Player.Instance;
    statBuff.duration = 10f;
    statBuff.buffType = BuffType.DemonRush;
    statBuff.buffName = "Shadow Rush";
    statBuff.buffDescription = "Increases  <sprite=\"movement_speed_icon\" index=0> Movement Speed by 60%";
    DemonicRushSpell.demonBuff = statBuff;
    DemonicRushSpell.castTime = -180f;
  }
}
