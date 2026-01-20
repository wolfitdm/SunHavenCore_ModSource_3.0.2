// Decompiled with JetBrains decompiler
// Type: Wish.FortifySpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class FortifySpell : SpellUseItem
{
  private const float duration = 300f;
  private static GameObject aegisSpell;
  private static StatBuff fortifyBuff;
  [SerializeField]
  private GameObject aegisSpellPrefab;

  public override void UseDown1()
  {
    Vector2 offset = Utilities.DirectionFromMouse((Vector2) Input.mousePosition, (Vector2) (this.player.transform.position + new Vector3(0.0f, 0.707106769f - this.player.Graphics.position.z, 0.0f)));
    int nodeAmount = GameSave.Combat.GetNodeAmount("Combat10d");
    if ((double) Player.Instance.Mana < (double) this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)] || !this.Attack(offset))
      return;
    this.StartCoroutine(this.Cast(nodeAmount));
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)]);
    this.SpellEvent(offset, ZeroFormatterSerializer.Serialize<SpellData>(new SpellData()
    {
      skillLevel = (byte) nodeAmount
    }));
  }

  public override void ReceiveUseEvent(Vector2 mousePosition, byte[] meta)
  {
    byte skillLevel = 1;
    SpellData data;
    if (UseItem.DeserializeMeta<SpellData>(meta, out data))
      skillLevel = data.skillLevel;
    this.Attack(mousePosition);
    this.StartCoroutine(this.Cast((int) skillLevel, false));
  }

  public IEnumerator CastBuff(int skillLevel, bool fromLocalPlayer = true)
  {
    FortifySpell.fortifyBuff.entity = (Entity) Player.Instance;
    FortifySpell.fortifyBuff.buffDescription = $"Increases defense by {(1 + 3 * skillLevel).ToString()} and regenerates {((float) skillLevel * 0.1f).ToString()} health per second";
    Player.Instance.FinishBuff(BuffType.Fortified);
    FortifySpell.fortifyBuff.stats = new List<Stat>()
    {
      new Stat(StatType.Defense, (float) (1 + 3 * skillLevel)),
      new Stat(StatType.HealthRegen, (float) skillLevel * 0.1f)
    };
    Player.Instance.ReceiveBuff(BuffType.Fortified, (Buff) FortifySpell.fortifyBuff);
    if ((Object) FortifySpell.aegisSpell != (Object) null)
      DestroyUtilities.DestroyDebug((Object) FortifySpell.aegisSpell);
    FortifySpell.aegisSpell = Object.Instantiate<GameObject>(this.aegisSpellPrefab, Player.Instance.transform.position + new Vector3(0.0f, 2f, -2f), Quaternion.identity, Player.Instance.Graphics);
    FortifySpell.aegisSpell.transform.localPosition = new Vector3(0.0f, 1.5f, -2f);
    FortifySpell.aegisSpell.transform.DOScale(Vector3.one * 2f / 3f, 0.66f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InBack);
    DestroyUtilities.DestroyDebug((Object) FortifySpell.aegisSpell, 300f);
    yield break;
  }

  private IEnumerator Cast(int skillLevel, bool fromLocalPlayer = true)
  {
    FortifySpell fortifySpell = this;
    fortifySpell.Casting = true;
    fortifySpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.2f / fortifySpell.AttackSpeed());
    fortifySpell._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.08f / fortifySpell.AttackSpeed());
    fortifySpell.StartCoroutine(fortifySpell.CastBuff(skillLevel, fromLocalPlayer));
    yield return (object) new WaitForSeconds(0.25f / fortifySpell.AttackSpeed());
    fortifySpell._swingAnimation = SwingAnimation.None;
    fortifySpell.Casting = false;
  }

  static FortifySpell()
  {
    StatBuff statBuff = new StatBuff();
    statBuff.stats = new List<Stat>()
    {
      new Stat(StatType.Defense, 4f),
      new Stat(StatType.HealthRegen, 0.3f)
    };
    statBuff.entity = (Entity) Player.Instance;
    statBuff.duration = 300f;
    statBuff.buffType = BuffType.Aegis;
    statBuff.buffName = "Aegis";
    statBuff.buffDescription = "Increases defense by 15 and regenerates 1 health per second";
    FortifySpell.fortifyBuff = statBuff;
  }
}
