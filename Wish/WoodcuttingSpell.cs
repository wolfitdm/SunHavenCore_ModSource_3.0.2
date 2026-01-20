// Decompiled with JetBrains decompiler
// Type: Wish.WoodcuttingSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class WoodcuttingSpell : SpellUseItem
{
  [SerializeField]
  private Animator anim;
  [SerializeField]
  private GameObject _axe;
  [SerializeField]
  private SpriteRenderer _mRen;
  [SerializeField]
  private Sprite _axeSprite;
  [SerializeField]
  private Sprite _westAxeSprite;
  [SerializeField]
  private MagicAxe _magicAxe;

  public override void UseDown1()
  {
    Vector2 offset = this.GetOffset();
    int nodeAmount = GameSave.Exploration.GetNodeAmount("Exploration5b");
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

  private IEnumerator Cast(int skillLevel, bool localPlayer = true)
  {
    WoodcuttingSpell woodcuttingSpell = this;
    woodcuttingSpell.Casting = true;
    if (!localPlayer)
    {
      Collider2D component = woodcuttingSpell._magicAxe.GetComponent<Collider2D>();
      if ((bool) (Object) component)
        DestroyUtilities.DestroyDebug((Object) component);
    }
    woodcuttingSpell._magicAxe.SetDamage(localPlayer ? woodcuttingSpell.GetDamageFromSkillLevel(skillLevel) + (float) (((double) woodcuttingSpell.player.GetStat(StatType.SpellDamage) + (double) woodcuttingSpell.player.GetStat(StatType.AttackDamage)) / 6.0) : 0.0f);
    woodcuttingSpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.1f / woodcuttingSpell.AttackSpeed());
    woodcuttingSpell.StartCoroutine(woodcuttingSpell.SwingAxe());
    yield return (object) new WaitForSeconds(0.15f / woodcuttingSpell.AttackSpeed());
    woodcuttingSpell._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.35f / woodcuttingSpell.AttackSpeed());
    woodcuttingSpell._swingAnimation = SwingAnimation.None;
    woodcuttingSpell.Casting = false;
  }

  private IEnumerator SwingAxe()
  {
    WoodcuttingSpell woodcuttingSpell = this;
    if (woodcuttingSpell.player.facingDirection == Direction.North)
    {
      woodcuttingSpell._mRen.sprite = woodcuttingSpell._axeSprite;
      yield return (object) new WaitForSeconds(0.4f);
      woodcuttingSpell._axe.SetActive(true);
      woodcuttingSpell.anim.Play("AxeSwing_North");
    }
    else if (woodcuttingSpell.player.facingDirection == Direction.South)
    {
      woodcuttingSpell._mRen.sprite = woodcuttingSpell._axeSprite;
      yield return (object) new WaitForSeconds(0.4f);
      woodcuttingSpell._axe.SetActive(true);
      woodcuttingSpell.anim.Play("AxeSwing_South");
    }
    else if (woodcuttingSpell.player.facingDirection == Direction.East)
    {
      woodcuttingSpell._mRen.sprite = woodcuttingSpell._axeSprite;
      yield return (object) new WaitForSeconds(0.4f);
      woodcuttingSpell._axe.SetActive(true);
      woodcuttingSpell.anim.Play("AxeSwing_East");
    }
    else if (woodcuttingSpell.player.facingDirection == Direction.West)
    {
      woodcuttingSpell._mRen.sprite = woodcuttingSpell._westAxeSprite;
      yield return (object) new WaitForSeconds(0.4f);
      woodcuttingSpell._axe.SetActive(true);
      woodcuttingSpell.anim.Play("AxeSwing_West");
    }
    yield return (object) new WaitForSeconds(0.4f);
    woodcuttingSpell._axe.SetActive(false);
  }

  private float GetDamageFromSkillLevel(int skillLevel)
  {
    if (skillLevel == 2)
      return 40f;
    return skillLevel != 3 ? 30f : 50f;
  }
}
