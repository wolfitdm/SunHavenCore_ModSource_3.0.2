// Decompiled with JetBrains decompiler
// Type: Wish.ArcaneExplosionSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class ArcaneExplosionSpell : SpellUseItem
{
  [SerializeField]
  private Entity _explosionPrefab;
  [SerializeField]
  private AudioClip soundEffect;

  public override void UseDown1()
  {
    Vector2 offset = this.GetOffset();
    int nodeAmount = GameSave.Mining.GetNodeAmount("Mining4a", 5);
    if ((double) Player.Instance.Mana < (double) this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)] || !this.Attack(offset))
      return;
    this.StartCoroutine(this.Cast(nodeAmount));
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)]);
    this.SpellEvent(offset, ZeroFormatterSerializer.Serialize<SpellData>(new SpellData()
    {
      skillLevel = (byte) nodeAmount
    }));
  }

  public override void ReceiveUseEvent(Vector2 offset, byte[] meta)
  {
    byte skillLevel = 1;
    SpellData data;
    if (UseItem.DeserializeMeta<SpellData>(meta, out data))
      skillLevel = data.skillLevel;
    this.Attack(offset);
    this.StartCoroutine(this.Cast((int) skillLevel, false));
  }

  private IEnumerator Cast(int skillLevel, bool fromLocalPlayer = true)
  {
    ArcaneExplosionSpell arcaneExplosionSpell = this;
    arcaneExplosionSpell.Casting = true;
    arcaneExplosionSpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.3f / arcaneExplosionSpell.AttackSpeed());
    arcaneExplosionSpell._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.1f / arcaneExplosionSpell.AttackSpeed());
    Entity entity = Object.Instantiate<Entity>(arcaneExplosionSpell._explosionPrefab, arcaneExplosionSpell.transform.position, Quaternion.identity);
    entity.GetComponent<ArcaneExplosion>().damage = (float) (skillLevel * 5 + 10) + (float) (((double) arcaneExplosionSpell.player.GetStat(StatType.SpellDamage) + (double) arcaneExplosionSpell.player.GetStat(StatType.AttackDamage)) / 12.0);
    entity.GetComponent<DamageSource>()._damageRange = new Vector2((float) (skillLevel * 5 + 5), (float) (skillLevel * 5 + 5));
    if (!fromLocalPlayer)
      entity.GetComponent<Collider2D>().enabled = false;
    AudioManager.Instance.PlayOneShot(arcaneExplosionSpell.soundEffect, arcaneExplosionSpell.transform.position);
    yield return (object) new WaitForSeconds(0.45f / arcaneExplosionSpell.AttackSpeed());
    arcaneExplosionSpell.Casting = false;
    arcaneExplosionSpell._swingAnimation = SwingAnimation.None;
  }
}
