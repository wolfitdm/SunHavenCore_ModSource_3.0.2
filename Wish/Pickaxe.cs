// Decompiled with JetBrains decompiler
// Type: Wish.Pickaxe
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(8000)]
public class Pickaxe : Tool
{
  [Header("Pickaxe Settings")]
  [SerializeField]
  private float _power = 1f;
  [SerializeField]
  private int _breakingPower;
  [SerializeField]
  private PickaxeType pickaxeType;
  public int miningSkill;
  protected Decoration _currentDecoration;
  private Vector2Int currentSpot;
  private Vector2 playerPosition;
  public static UnityAction<Vector3Int, Vector2, short, bool> onPickaxeHit;
  private Dictionary<Vector2Int, Decoration> potentialDecorations = new Dictionary<Vector2Int, Decoration>();
  private int placementDensity = 6;

  protected override void LateUpdate() => this.HandlePickAxeEachFrame();

  private void HandlePickAxeEachFrame()
  {
    if (!((Object) this.player != (Object) null))
      return;
    if (this.player.IsOwner && !GameManager.SceneTransitioning)
    {
      float multiplier = 0.75f;
      float num1 = 1.5f;
      if ((bool) (Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && (SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType == MapType.House || SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType == MapType.Farm))
      {
        num1 = 3f;
        if (MouseVisualManager.UsingController)
          multiplier *= 3f;
      }
      this.mousePosFloat = Utilities.MousePositionFloat(multiplier) * (float) this.placementDensity;
      float num2 = num1 * (float) (1.0 + 0.10000000149011612 * (double) GameSave.Mining.GetNodeAmount("Mining7a"));
      this.mousePosFloat.x = Mathf.Clamp(this.mousePosFloat.x, (this.player.ExactGraphicsPosition.x - num2) * (float) this.placementDensity, (this.player.ExactGraphicsPosition.x + num2) * (float) this.placementDensity);
      this.mousePosFloat.y = Mathf.Clamp(this.mousePosFloat.y, (this.player.ExactGraphicsPosition.y - num2) * (float) this.placementDensity, (this.player.ExactGraphicsPosition.y + num2) * (float) this.placementDensity);
      this.pos = new Vector2Int((int) this.mousePosFloat.x, (int) this.mousePosFloat.y);
      switch (this.player.facingDirection)
      {
        case Direction.North:
          this.transform.localPosition = new Vector3(0.0f, 0.025f, 0.3333f);
          break;
        case Direction.South:
          this.transform.localPosition = new Vector3(0.0f, 0.025f, -0.3333f);
          break;
        default:
          this.transform.localPosition = new Vector3(0.0f, 0.025f, 0.0f);
          break;
      }
      this._currentDecoration = (Decoration) null;
      if (!this.Attacking)
      {
        this.potentialDecorations.Clear();
        bool flag = false;
        for (int x = -1 * this.placementDensity; x <= this.placementDensity; ++x)
        {
          for (int y = -1 * this.placementDensity; y <= this.placementDensity; ++y)
          {
            Vector2 vector2 = this.mousePosFloat + new Vector2((float) x, (float) y);
            vector2.x = Mathf.Clamp(vector2.x, (this.player.ExactPosition.x - num2) * (float) this.placementDensity, (this.player.ExactPosition.x + num2) * (float) this.placementDensity);
            vector2.y = Mathf.Clamp(vector2.y, (this.player.ExactPosition.y - num2) * (float) this.placementDensity, (this.player.ExactPosition.y + num2) * (float) this.placementDensity);
            this.pos = new Vector2Int((int) vector2.x, (int) vector2.y);
            Decoration decoration1;
            Decoration decoration2 = SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Decoration>(new Vector3Int(this.pos.x, this.pos.y, 1), out decoration1) ? (y <= this.placementDensity || decoration1.placeableOnWalls ? decoration1 : (Decoration) null) : (Decoration) null;
            if ((Object) decoration2 != (Object) null && decoration2.Pickaxeable && !this.potentialDecorations.ContainsKey(this.pos))
            {
              this.potentialDecorations[this.pos] = decoration2;
              flag = true;
            }
          }
        }
        if (!flag)
        {
          for (int x = -1 * this.placementDensity; x <= this.placementDensity; ++x)
          {
            for (int y = -1 * this.placementDensity; y <= this.placementDensity; ++y)
            {
              Vector2 vector2 = this.mousePosFloat + new Vector2((float) x, (float) y);
              vector2.x = Mathf.Clamp(vector2.x, (this.player.ExactPosition.x - num2) * (float) this.placementDensity, (this.player.ExactPosition.x + num2) * (float) this.placementDensity);
              vector2.y = Mathf.Clamp(vector2.y, (this.player.ExactPosition.y - num2) * (float) this.placementDensity, (this.player.ExactPosition.y + num2) * (float) this.placementDensity);
              this.pos = new Vector2Int((int) vector2.x, (int) vector2.y);
              Decoration decoration3;
              Decoration decoration4 = SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Decoration>(new Vector3Int(this.pos.x, this.pos.y, 0), out decoration3) ? (y <= this.placementDensity || decoration3.placeableOnWalls ? decoration3 : (Decoration) null) : (Decoration) null;
              if ((Object) decoration4 != (Object) null && decoration4.Pickaxeable && !this.potentialDecorations.ContainsKey(this.pos))
              {
                this.potentialDecorations[this.pos] = decoration4;
                flag = true;
              }
              else if (SingletonBehaviour<TileManager>.Instance.GetTileInfo(this.pos / this.placementDensity) != TileInfo.Blank)
                this.potentialDecorations[this.pos] = (Decoration) null;
            }
          }
        }
        if (!flag)
        {
          for (int x = -1 * this.placementDensity; x <= this.placementDensity; ++x)
          {
            for (int y = -1 * this.placementDensity; y <= this.placementDensity; ++y)
            {
              Vector2 vector2 = this.mousePosFloat + new Vector2((float) x, (float) y);
              vector2.x = Mathf.Clamp(vector2.x, (this.player.ExactPosition.x - num2) * (float) this.placementDensity, (this.player.ExactPosition.x + num2) * (float) this.placementDensity);
              vector2.y = Mathf.Clamp(vector2.y, (this.player.ExactPosition.y - num2) * (float) this.placementDensity, (this.player.ExactPosition.y + num2) * (float) this.placementDensity);
              this.pos = new Vector2Int((int) vector2.x, (int) vector2.y);
              Decoration decoration5;
              Decoration decoration6 = SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Decoration>(new Vector3Int(this.pos.x, this.pos.y, -1), out decoration5) ? (y <= this.placementDensity || decoration5.placeableOnWalls ? decoration5 : (Decoration) null) : (Decoration) null;
              if ((Object) decoration6 != (Object) null && decoration6.Pickaxeable && !this.potentialDecorations.ContainsKey(this.pos))
                this.potentialDecorations[this.pos] = decoration6;
            }
          }
        }
      }
      this.SelectCurrentMinableItem();
    }
    this._animator.SetInteger("Direction", (int) this.player.facingDirection);
    this._animator.SetBool("Swinging", this.Attacking);
    this._animator.SetFloat("AttackSpeed", this.AttackSpeed());
  }

  private void SelectCurrentMinableItem()
  {
    if (this.potentialDecorations.Count > 0)
    {
      this.currentSpot = this.GetCurrentSpot();
      this._currentDecoration = this.potentialDecorations[this.currentSpot];
      if ((bool) (Object) this._currentDecoration && (this._currentDecoration is Rock || this._currentDecoration.Placed))
        this.SetSelectionOnDecoration(this._currentDecoration);
      else if (SingletonBehaviour<TileManager>.Instance.GetTileInfo(this.currentSpot / 6) != TileInfo.Blank)
        this.SetSelectionOnTile(this.currentSpot / 6);
      else
        this._selection.SetActive(false);
    }
    else
    {
      if (!((Object) this._selection != (Object) null))
        return;
      this._selection?.SetActive(false);
    }
  }

  private Vector2Int GetCurrentSpot()
  {
    Vector2Int currentSpot = new Vector2Int();
    float num1 = float.MaxValue;
    foreach (KeyValuePair<Vector2Int, Decoration> potentialDecoration in this.potentialDecorations)
    {
      Vector2Int vector2Int = new Vector2Int();
      vector2Int = !((Object) potentialDecoration.Value != (Object) null) ? Vector2Int.zero : new Vector2Int(potentialDecoration.Value.Size.x / 2, 0);
      float num2;
      if (MouseVisualManager.UsingController && (Object) Player.Instance != (Object) null)
      {
        this.playerPosition.x = Player.Instance.transform.position.x;
        this.playerPosition.y = Player.Instance.transform.position.y;
        num2 = Vector2.Distance(this.playerPosition, (Vector2) (potentialDecoration.Key + vector2Int / 6));
      }
      else
        num2 = Vector2.Distance(this.mousePosFloat, (Vector2) (potentialDecoration.Key + vector2Int / 6));
      if ((double) num2 < (double) num1)
      {
        currentSpot = potentialDecoration.Key;
        num1 = num2;
      }
    }
    return currentSpot;
  }

  protected override void Action(Vector2Int position)
  {
    base.Action(position);
    if ((bool) (Object) this._currentDecoration && this._currentDecoration is Rock currentDecoration2)
    {
      bool crit = Utilities.Chance(this.player.GetStat(StatType.MiningCrit));
      float damage = (crit ? this._power * 2f : this._power) * Random.Range(0.75f, 1.25f) * (1f + this.player.GetStat(StatType.MiningDamage));
      if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Withergate)
        damage *= 1f + this.player.GetStat(StatType.MiningDamageWithergate);
      if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Nelvari && this.pickaxeType == PickaxeType.Nelvari)
        damage *= 1.3f;
      if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Withergate && this.pickaxeType == PickaxeType.Withergate)
        damage *= 1.3f;
      if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Withergate && this.pickaxeType == PickaxeType.Enhanced)
        damage *= 1.4f;
      if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Nelvari && this.pickaxeType == PickaxeType.Enchanted)
        damage *= 1.4f;
      if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Withergate && this.pickaxeType == PickaxeType.Perfect || (Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Nelvari && this.pickaxeType == PickaxeType.Perfect)
        damage *= 1.4f;
      if (GameSave.Mining.GetNode("Mining8a"))
      {
        int nodeAmount = GameSave.Mining.GetNodeAmount("Mining8a");
        if (Utilities.Chance((float) (0.10000000149011612 + 0.05000000074505806 * (double) nodeAmount)))
        {
          List<Rock> rockList = Utilities.CircleCast<Rock>((Vector2) currentDecoration2.Center, 3f);
          for (int index = 0; index < rockList.Count; ++index)
          {
            Rock rock = rockList[index];
            if (!((Object) rock == (Object) null) && !((Object) rock == (Object) currentDecoration2))
            {
              rock.Hit(damage * (float) (0.20000000298023224 + 0.05000000074505806 * (double) nodeAmount), (float) this._breakingPower, crit);
              if (!rock.localOnly)
              {
                UnityAction<Vector3Int, Vector2, short, bool> onPickaxeHit = Pickaxe.onPickaxeHit;
                if (onPickaxeHit != null)
                  onPickaxeHit(this._currentDecoration.Position, new Vector2(rock.Dying ? 10000f : damage * (float) (0.20000000298023224 + 0.05000000074505806 * (double) nodeAmount), (float) this._breakingPower), rock.sceneID, crit);
              }
            }
          }
        }
      }
      currentDecoration2.Hit(damage, (float) this._breakingPower, crit);
      if (currentDecoration2.localOnly)
        return;
      UnityAction<Vector3Int, Vector2, short, bool> onPickaxeHit1 = Pickaxe.onPickaxeHit;
      if (onPickaxeHit1 != null)
        onPickaxeHit1(this._currentDecoration.Position, new Vector2(currentDecoration2.Dying ? 10000f : damage, (float) this._breakingPower), currentDecoration2.sceneID, crit);
      if (!currentDecoration2.Dying)
        return;
      this.player.lastPickaxeTime = Time.time;
    }
    else if ((bool) (Object) this._currentDecoration && this._currentDecoration is Forageable currentDecoration1 && currentDecoration1.Pickaxeable)
      currentDecoration1.Break();
    else if ((bool) (Object) this._currentDecoration && this._currentDecoration.Placed && this._currentDecoration.Pickaxeable && this._currentDecoration.Breakable)
    {
      if (this._currentDecoration.isMailbox)
      {
        int progressIntWorld = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("MailboxesPlaced");
        if (progressIntWorld > 0)
        {
          this._currentDecoration.OnDestroyed();
          SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("MailboxesPlaced", progressIntWorld - 1);
          Debug.Log((object) ("Mailbox Count: " + SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("MailboxesPlaced").ToString()));
        }
        else
        {
          DialogueController.Instance.SetDefaultBox();
          DialogueController.Instance.PushDialogue(new DialogueNode()
          {
            dialogueText = new List<string>()
            {
              ScriptLocalization.MailboxDemolitionKit_Warning
            },
            responses = new Dictionary<int, Response>()
            {
              {
                1,
                new Response()
                {
                  responseText = (StringFunction) (() => "Okay."),
                  action = (UnityAction) null
                }
              }
            }
          }, (UnityAction) (() => { }), ignoreDialogueOnGoing: true);
        }
      }
      else
        this._currentDecoration.OnDestroyed();
      this._selection.SetActive(false);
    }
    else
    {
      Vector2Int position1 = this.currentSpot / 6;
      TileInfo tileInfo = SingletonBehaviour<TileManager>.Instance.GetTileInfo(position1);
      if (tileInfo == TileInfo.Blank)
        return;
      SingletonBehaviour<TileManager>.Instance.SetTile(position1, ScenePortalManager.ActiveSceneIndex, TileInfo.Blank);
      Pickup.Spawn((float) position1.x, (float) position1.y * 1.41421354f, 0.0f, (int) (17000 + tileInfo - 1));
    }
  }
}
