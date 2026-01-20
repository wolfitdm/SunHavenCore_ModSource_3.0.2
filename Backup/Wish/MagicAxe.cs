// Decompiled with JetBrains decompiler
// Type: Wish.MagicAxe
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MagicAxe : Entity
{
  private HashSet<Tree> hitTrees = new HashSet<Tree>();
  private HashSet<Wood> hitWood = new HashSet<Wood>();
  private float damage = 20f;

  public void SetDamage(float damage) => this.damage = damage;

  private void OnEnable()
  {
    this.hitTrees.Clear();
    this.hitWood.Clear();
    this.transform.DOKill();
    this.transform.DOScale(Vector3.one, 0.15f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).From<Vector3, Vector3, VectorOptions>(new Vector3(0.2f, 0.2f, 0.2f));
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    Tree component1 = col.GetComponent<Tree>();
    if ((bool) (Object) component1 && !this.hitTrees.Contains(component1))
    {
      double num = (double) component1.Hit(this.damage, Player.Instance.transform.position, false);
      UnityAction<Vector3Int, Vector2, short, bool> onAxeHit = Axe.onAxeHit;
      if (onAxeHit != null)
        onAxeHit(component1.Position, new Vector2(component1.Dying ? 10000f : this.damage, 99f), component1.sceneID, false);
      this.hitTrees.Add(component1);
    }
    Wood component2 = col.GetComponent<Wood>();
    if (!(bool) (Object) component2 || this.hitWood.Contains(component2) || !component2.Axeable)
      return;
    component2.Hit(this.damage, 99f, false);
    UnityAction<Vector3Int, Vector2, short, bool> onAxeHit1 = Axe.onAxeHit;
    if (onAxeHit1 != null)
      onAxeHit1(component2.Position, new Vector2((bool) (Object) component2 ? 10000f : this.damage, 99f), component2.sceneID, false);
    this.hitWood.Add(component2);
  }
}
