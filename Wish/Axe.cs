// Decompiled with JetBrains decompiler
// Type: Wish.Axe
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(8000)]
public class Axe : Tool
{
  [Header("Axe Settings")]
  [SerializeField]
  private float _power = 1f;
  [SerializeField]
  private int _breakingPower;
  public int woodcuttingSkill;
  [SerializeField]
  private AxeType axeType;
  [SerializeField]
  protected List<GameObject> _hitParticles;
  protected Decoration _currentTree;
  public static UnityAction<Vector3Int, Vector2, short, bool> onAxeHit;
  private List<Decoration> potentialTrees = new List<Decoration>();

  protected override void LateUpdate() => this.HandleAxeEachFrame();

  private void HandleAxeEachFrame()
  {
    if (!((Object) this.player != (Object) null))
      return;
    if (this.player.IsOwner && !GameManager.SceneTransitioning)
    {
      base.LateUpdate();
      this._selection.SetActive(true);
      this._currentTree = (Decoration) null;
      int num = 6;
      this.potentialTrees.Clear();
      for (int x = -1 * num; x <= num; ++x)
      {
        for (int y = -1 * num; y <= num; ++y)
        {
          Vector2 vector2 = this.mousePosFloat + new Vector2((float) x, (float) y);
          vector2.x = Mathf.Clamp(vector2.x, (this.player.ExactPosition.x - 1.5f) * (float) num, (this.player.ExactPosition.x + 1.5f) * (float) num);
          vector2.y = Mathf.Clamp(vector2.y, (this.player.ExactPosition.y - 1.5f) * (float) num, (this.player.ExactPosition.y + 1.5f) * (float) num);
          this.pos = new Vector2Int((int) vector2.x, (int) vector2.y);
          Decoration decoration1;
          Decoration decoration2 = SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Decoration>(new Vector3Int(this.pos.x, this.pos.y, 0), out decoration1) ? decoration1 : (Decoration) null;
          if ((Object) decoration2 != (Object) null && decoration2.Axeable && !this.potentialTrees.Contains(decoration1) && (!(decoration1 is Tree tree) || !tree.Dying))
            this.potentialTrees.Add(decoration2);
        }
      }
      this.SelectCurrentCuttableItem();
    }
    if (this.hasParameterDirection)
      this._animator.SetInteger("Direction", (int) this.player.facingDirection);
    if (this.hasParameterSwinging)
      this._animator.SetBool("Swinging", this.Attacking);
    if (!this.hasParameterAttackSpeed)
      return;
    this._animator.SetFloat("AttackSpeed", this.AttackSpeed());
  }

  private void SelectCurrentCuttableItem()
  {
    if (this.potentialTrees.Count > 0)
    {
      this._currentTree = this.GetCurrentSpot();
      this.SetSelectionOnDecoration(this._currentTree);
    }
    else
      this._selection.SetActive(false);
  }

  private Decoration GetCurrentSpot()
  {
    Decoration currentSpot = (Decoration) null;
    float num = float.MaxValue;
    foreach (Decoration potentialTree in this.potentialTrees)
    {
      float sqrMagnitude = (this.mousePosFloat - (potentialTree.Position.ToVector2() + potentialTree.size.ToVector2() / 2f)).sqrMagnitude;
      if ((double) sqrMagnitude < (double) num)
      {
        currentSpot = potentialTree;
        num = sqrMagnitude;
      }
    }
    return currentSpot;
  }

  protected override void Action(Vector2Int position)
  {
    base.Action(position);
    bool crit = Utilities.Chance(this.player.GetStat(StatType.WoodcuttingCrit));
    float damage = (crit ? this._power * 2f : this._power) * Random.Range(0.75f, 1.25f) * (1f + this.player.GetStat(StatType.WoodcuttingDamage));
    if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Withergate && this.axeType == AxeType.Enhanced)
      damage *= 1.4f;
    if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Nelvari && this.axeType == AxeType.Enchanted)
      damage *= 1.4f;
    if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Withergate && this.axeType == AxeType.Perfect || (Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Nelvari && this.axeType == AxeType.Perfect)
      damage *= 1.4f;
    if (this._currentTree is Tree currentTree2)
    {
      float num = currentTree2.Hit(damage, Player.Instance.transform.position, crit);
      UnityAction<Vector3Int, Vector2, short, bool> onAxeHit = Axe.onAxeHit;
      if (onAxeHit != null)
        onAxeHit(currentTree2.Position, new Vector2(currentTree2.Dying ? 10000f : num, (float) this._breakingPower), currentTree2.sceneID, crit);
      if (this._hitParticles == null || this._hitParticles.Count <= 0)
        return;
      Vector2 vector2 = new Vector2(Random.Range(-0.25f, 0.25f), Random.Range(-0.125f, 0.125f));
      ParticleManager.Instance.InstantiateAnimation(this._hitParticles[Random.Range(0, this._hitParticles.Count)], this._currentTree.HitPosition + new Vector3(vector2.x, vector2.y - 0.25f, -0.25f - vector2.y));
    }
    else if (this._currentTree is Wood currentTree1)
    {
      currentTree1.Hit(damage, (float) this._breakingPower, crit);
      UnityAction<Vector3Int, Vector2, short, bool> onAxeHit = Axe.onAxeHit;
      if (onAxeHit == null)
        return;
      onAxeHit(currentTree1.Position, new Vector2((bool) (Object) currentTree1 ? 10000f : damage, (float) this._breakingPower), currentTree1.sceneID, crit);
    }
    else
    {
      if (!(bool) (Object) this._currentTree || !this._currentTree.Placed || !this._currentTree.Axeable)
        return;
      this._currentTree.OnDestroyed();
    }
  }
}
