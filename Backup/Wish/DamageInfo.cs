// Decompiled with JetBrains decompiler
// Type: Wish.DamageInfo
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class DamageInfo
{
  public float damage;
  public DamageType damageType;
  public HitType hitType;
  public WeaponType weaponType = WeaponType.None;
  public Vector3 hitPoint;
  public Vector3 direction;
  public float knockBack;
  public Transform sender;
  public bool crit;
  public bool stun;
  public bool trueDamage;
  public bool dodge;
  public bool canReflect = true;
}
