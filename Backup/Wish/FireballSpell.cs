// Decompiled with JetBrains decompiler
// Type: Wish.FireballSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class FireballSpell : SpellUseItem
{
  [SerializeField]
  private Projectile fireball;
  [SerializeField]
  private float fireballSpeed = 20f;

  public override void UseDown1()
  {
    Vector2 offset = this.GetOffset();
    int nodeAmount = GameSave.Combat.GetNodeAmount("Combat1a");
    if ((double) Player.Instance.Mana < (double) this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)] || !this.Attack(offset))
      return;
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)]);
    Vector2 firstEnemy = this.ModifyOffsetToFirstEnemy(offset);
    this.StartCoroutine(this.Cast(firstEnemy, nodeAmount));
    this.SpellEvent(firstEnemy, ZeroFormatterSerializer.Serialize<SpellData>(new SpellData()
    {
      skillLevel = (byte) nodeAmount
    }));
  }

  public override void ReceiveUseEvent(Vector2 offset, byte[] meta)
  {
    byte level = 1;
    SpellData data;
    if (UseItem.DeserializeMeta<SpellData>(meta, out data))
      level = data.skillLevel;
    this.Attack(offset);
    this.StartCoroutine(this.Cast(offset, (int) level, false));
  }

  private IEnumerator Cast(Vector2 offset, int level, bool localPlayer = true)
  {
    FireballSpell fireballSpell = this;
    fireballSpell.Casting = true;
    fireballSpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.25f / fireballSpell.AttackSpeed());
    fireballSpell._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.1f / fireballSpell.AttackSpeed());
    float angle = Utilities.AngleFromOffset(offset);
    fireballSpell.FireBall(angle, level, localPlayer);
    yield return (object) new WaitForSeconds(0.35f / fireballSpell.AttackSpeed());
    fireballSpell._swingAnimation = SwingAnimation.None;
    fireballSpell.Casting = false;
  }

  public void FireBall(float angle, int level, bool localPlayer = true)
  {
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.crossbowShoot, this.transform.position, delayRange: 0.0f);
    Projectile projectile = UnityEngine.Object.Instantiate<Projectile>(this.fireball, this.transform.position, Quaternion.Euler(0.0f, 0.0f, angle));
    projectile.transform.localScale = new Vector3(Mathf.Lerp(1f, 1.41421354f, Mathf.Abs(Mathf.Sin(angle * ((float) Math.PI / 180f)))), Mathf.Lerp(1f, 1.41421354f, Mathf.Abs(Mathf.Cos(angle * ((float) Math.PI / 180f)))), 1f);
    Vector3 vector3 = (Vector3) new Vector2(this.fireballSpeed * Mathf.Cos(angle * ((float) Math.PI / 180f)), this.fireballSpeed * Mathf.Sin(angle * ((float) Math.PI / 180f)));
    projectile.transform.position += vector3.normalized / 2f;
    projectile.GetComponent<Rigidbody2D>().velocity = (Vector2) vector3;
    DamageSource component = projectile.GetComponent<DamageSource>();
    if (localPlayer)
    {
      component.SetStatUser((IStatUser) Player.Instance);
      component._damageRange = new Vector2((float) (level * 2 + 18), (float) (level * 2 + 18));
      component.fireDuration = (float) (level + 1);
    }
    else
      component.SetupForNonLocalPlayer();
    DestroyUtilities.DestroyDebug((UnityEngine.Object) projectile.gameObject, 2f);
  }
}
