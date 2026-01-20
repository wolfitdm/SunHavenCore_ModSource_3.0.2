// Decompiled with JetBrains decompiler
// Type: Wish.ProjectileManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class ProjectileManager : SingletonBehaviour<ProjectileManager>
{
  [SerializeField]
  private Projectile bananaPrefab;
  [SerializeField]
  private float bananaSpeed;
  [SerializeField]
  private Projectile fireballPrefab;
  [SerializeField]
  private float fireballSpeed;
  [SerializeField]
  private Projectile gasCloudPrefab;
  [SerializeField]
  private float gasCloudSpeed;
  [SerializeField]
  private Projectile iciclePrefab;
  [SerializeField]
  private float icicleSpeed;
  [SerializeField]
  private Projectile thorn;
  [SerializeField]
  private float thornSpeed;
  [SerializeField]
  private Projectile dynusBolt;
  [SerializeField]
  private float dynusBoltSpeed;

  public Projectile SpawnProjectile(
    Projectile projectile,
    float speed,
    Transform attacker,
    Entity target,
    Vector2 offset,
    float angleOffset = 0.0f)
  {
    if (!(bool) (UnityEngine.Object) attacker || !(bool) (UnityEngine.Object) target)
      return (Projectile) null;
    Vector2 positionA = (Vector2) (target.transform.position + new Vector3(0.0f, -target.Graphics.localPosition.z));
    positionA.y /= 1.41421354f;
    Vector2 positionB = (Vector2) (attacker.transform.position + new Vector3(0.0f, -attacker.transform.localPosition.z)) + offset;
    positionB.y /= 1.41421354f;
    float z = Utilities.DirectionFrom(positionA, positionB) + angleOffset;
    Projectile projectile1 = UnityEngine.Object.Instantiate<Projectile>(projectile, attacker.transform.position + new Vector3(offset.x, offset.y), Quaternion.identity);
    projectile1.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
    projectile1.transform.GetChild(0).rotation = Quaternion.Euler(0.0f, 0.0f, z);
    Vector3 vector3 = (Vector3) new Vector2(speed * Mathf.Cos(z * ((float) Math.PI / 180f)), speed * Mathf.Sin(z * ((float) Math.PI / 180f)));
    projectile1.transform.position += vector3.normalized / 2f;
    projectile1.GetComponent<Rigidbody2D>().velocity = (Vector2) vector3;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) projectile1.gameObject, 4f);
    return projectile1;
  }

  public Projectile SpawnProjectile(
    Projectile projectile,
    float speed,
    Vector2 attacker,
    Vector2 target,
    float angleOffset = 0.0f)
  {
    Vector2 positionA = target;
    positionA.y /= 1.41421354f;
    Vector2 positionB = attacker;
    positionB.y /= 1.41421354f;
    float z = Utilities.DirectionFrom(positionA, positionB) + angleOffset;
    Projectile projectile1 = UnityEngine.Object.Instantiate<Projectile>(projectile, (Vector3) attacker, Quaternion.identity);
    projectile1.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
    projectile1.transform.GetChild(0).rotation = Quaternion.Euler(0.0f, 0.0f, z);
    Vector3 vector3 = (Vector3) new Vector2(speed * Mathf.Cos(z * ((float) Math.PI / 180f)), speed * Mathf.Sin(z * ((float) Math.PI / 180f)));
    projectile1.transform.position += vector3.normalized / 2f;
    projectile1.GetComponent<Rigidbody2D>().velocity = (Vector2) vector3;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) projectile1.gameObject, 4f);
    return projectile1;
  }

  public void SpawnBanana(Transform attacker, Entity target)
  {
    this.SpawnProjectile(this.bananaPrefab, this.bananaSpeed, attacker, target, Vector2.zero);
  }

  public void SpawnThorn(Transform attacker, Entity target)
  {
    this.SpawnProjectile(this.thorn, this.thornSpeed, attacker, target, Vector2.zero, -1f);
    DOVirtual.DelayedCall(0.12f, (TweenCallback) (() => this.SpawnProjectile(this.thorn, this.thornSpeed, attacker, target, Vector2.zero)));
  }

  public void SpawnIcicle(Transform attacker, Entity target)
  {
    this.SpawnProjectile(this.iciclePrefab, this.icicleSpeed, attacker, target, Vector2.zero);
  }

  public void SpawnFireball(Transform attacker, Entity target)
  {
    this.SpawnProjectile(this.fireballPrefab, this.fireballSpeed, attacker, target, new Vector2(0.0f, 0.6667f));
  }

  public void SpawnGasCloud(Transform attacker, Entity target)
  {
    if (!(bool) (UnityEngine.Object) attacker || !(bool) (UnityEngine.Object) target)
      return;
    Projectile proj = UnityEngine.Object.Instantiate<Projectile>(this.gasCloudPrefab, attacker.transform.position + new Vector3(0.0f, 3.1f), Quaternion.identity);
    DOVirtual.Float(1f, 0.6f, 7f, (TweenCallback<float>) (x =>
    {
      Vector2 positionA = (Vector2) (target.transform.position + new Vector3(0.0f, -target.Graphics.localPosition.z));
      positionA.y /= 1.41421354f;
      Vector2 position = (Vector2) proj.transform.position;
      position.y /= 1.41421354f;
      float num = Utilities.DirectionFrom(positionA, position);
      proj.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
      Vector3 vector3 = (Vector3) new Vector2(this.gasCloudSpeed * Mathf.Cos(num * ((float) Math.PI / 180f)) * x, this.gasCloudSpeed * Mathf.Sin(num * ((float) Math.PI / 180f)) * x);
      proj.GetComponent<Rigidbody2D>().velocity = (Vector2) vector3;
    }));
    DestroyUtilities.DestroyDebug((UnityEngine.Object) proj.gameObject, 7f);
  }

  public void SpawnDynusBolt(Transform attacker, Entity target, Vector2 offset, float angleOffset = 0.0f)
  {
    Projectile proj = this.SpawnProjectile(this.dynusBolt, this.dynusBoltSpeed, attacker, target, offset, angleOffset);
    proj.transform.localScale = new Vector3(1.5f, 2.12132025f, 1.5f);
    float num = UnityEngine.Random.Range(-0.03f, 0.0f);
    Transform portal = proj.transform.GetChild(0).GetChild(1);
    portal.gameObject.SetActive(true);
    portal.position += new Vector3(0.0f, num, num);
    Rigidbody2D rigidbody = proj.GetComponent<Rigidbody2D>();
    Vector2 velocity = rigidbody.velocity;
    rigidbody.velocity = Vector2.zero;
    portal.DOScale(Vector3.one * 1.75f, 0.25f);
    portal.DOScale(Vector3.zero, 0.4f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.4f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => portal.gameObject.SetActive(false)));
    rigidbody.angularVelocity = 10f;
    DOVirtual.DelayedCall(0.25f, (TweenCallback) (() =>
    {
      proj.transform.GetChild(0).DOScale(new Vector3(1f, 0.707106769f, 1f), 0.15f);
      DOVirtual.Float(0.15f, 1f, 0.55f, (TweenCallback<float>) (value => rigidbody.velocity = velocity * value)).SetEase<Tweener>(Ease.InQuint);
    }));
  }

  public void SpawnDynusBolt(Vector2 attacker, Vector2 target, float angleOffset = 0.0f)
  {
    Projectile proj = this.SpawnProjectile(this.dynusBolt, this.dynusBoltSpeed, attacker, target, angleOffset);
    proj.transform.localScale = new Vector3(1.5f, 2.12132025f, 1.5f);
    float num = UnityEngine.Random.Range(-0.03f, 0.0f);
    Transform portal = proj.transform.GetChild(0).GetChild(1);
    portal.gameObject.SetActive(true);
    portal.position += new Vector3(0.0f, num, num);
    Rigidbody2D rigidbody = proj.GetComponent<Rigidbody2D>();
    Vector2 velocity = rigidbody.velocity;
    rigidbody.velocity = Vector2.zero;
    portal.DOScale(Vector3.one * 1.75f, 0.25f);
    portal.DOScale(Vector3.zero, 0.4f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.4f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => portal.gameObject.SetActive(false)));
    rigidbody.angularVelocity = 10f;
    DOVirtual.DelayedCall(0.25f, (TweenCallback) (() =>
    {
      proj.transform.GetChild(0).DOScale(new Vector3(1f, 0.707106769f, 1f), 0.15f);
      DOVirtual.Float(0.15f, 1f, 0.55f, (TweenCallback<float>) (value => rigidbody.velocity = velocity * value)).SetEase<Tweener>(Ease.InQuint);
    }));
  }
}
