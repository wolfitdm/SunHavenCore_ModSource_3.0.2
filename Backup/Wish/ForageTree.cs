// Decompiled with JetBrains decompiler
// Type: Wish.ForageTree
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using PSS;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class ForageTree : Wood, IInteractable
{
  public SpriteRenderer[] spots;
  public ItemData fruitItem;
  public ItemData goldenFruitItem;
  public ItemData seedItem;
  [SerializeField]
  protected ParticleSystem _treeHitParticle;
  [SerializeField]
  protected bool requireRelationship;
  public bool seasonalTree;
  [SerializeField]
  protected float forageEXP = 5f;
  [SerializeField]
  protected List<Sprite> _treeStages;
  [SerializeField]
  protected List<Sprite> _springStages;
  [SerializeField]
  protected List<Sprite> _summerStages;
  [SerializeField]
  protected List<Sprite> _fallStages;
  [SerializeField]
  protected List<Sprite> _winterStages;
  protected MeshGenerator treeMesh;
  private bool canShake = true;
  public ForageTreeSaveData data;
  public static UnityAction<Vector3Int, short, byte[]> onShakeTree;
  private static readonly List<int> goldenTreeItems = new List<int>()
  {
    2920,
    3052,
    2113,
    3053,
    2114,
    2115,
    2116,
    3054,
    3055,
    3057,
    3056,
    3058,
    3059,
    60262,
    60263,
    60264,
    60265,
    60266,
    60267,
    60268,
    60273,
    60274,
    60275,
    60276,
    60277,
    60278,
    30165,
    30168,
    30167,
    30164,
    30166,
    30169
  };

  private bool FullyGrown => this.data.stage >= this.TreeStages.Count + 1;

  public override bool Axeable
  {
    get
    {
      return this.axeable && (bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && SceneSettingsManager.Instance.GetCurrentSceneSettings.playerMap;
    }
  }

  protected List<Sprite> TreeStages
  {
    get
    {
      switch (SingletonBehaviour<DayCycle>.Instance.Season)
      {
        case Season.Summer:
          return this._summerStages == null || this._summerStages.Count <= 0 ? this._treeStages : this._summerStages;
        case Season.Fall:
          return this._fallStages == null || this._fallStages.Count <= 0 ? this._treeStages : this._fallStages;
        case Season.Winter:
          return this._winterStages == null || this._winterStages.Count <= 0 ? this._treeStages : this._winterStages;
        default:
          return this._springStages == null || this._springStages.Count <= 0 ? this._treeStages : this._springStages;
      }
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this.treeMesh = this.graphics.GetComponent<MeshGenerator>();
    this.Graphics.GetComponent<MeshGenerator>().OnMeshGenerated += (UnityAction) (() =>
    {
      this.graphics.GetComponent<Renderer>().material.SetFloat("_xOffset", this.transform.position.x);
      this.graphics.GetComponent<Renderer>().material.SetFloat("_yOffset", this.transform.position.y);
      this.graphics.GetComponent<Renderer>().material.SetFloat("_ZVal", this.transform.position.z);
    });
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || !this.canShake)
      return;
    this.Shake(true);
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public Transform Transform => this.transform;

  public new InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          ScriptLocalization.Shake
        },
        canInteract = this.data.spot1 || this.data.spot2 || this.data.spot3
      };
    }
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<ForageTreeSaveData>(decorationData.meta, ref this.data))
    {
      this.data.spot1 = Utilities.Chance(0.33f);
      this.data.spot2 = Utilities.Chance(0.33f);
      this.data.spot3 = Utilities.Chance(0.33f);
      this.data.golden = false;
      this.data.stage = this.TreeStages.Count + 1;
    }
    try
    {
      this.SetFruit(0, this.data.spot1);
      this.SetFruit(1, this.data.spot2);
      this.SetFruit(2, this.data.spot3);
    }
    catch (Exception ex)
    {
      this.data = new ForageTreeSaveData()
      {
        spot1 = Utilities.Chance(0.33f),
        spot2 = Utilities.Chance(0.33f),
        spot3 = Utilities.Chance(0.33f),
        golden = false,
        stage = this.TreeStages.Count + 1
      };
      this.SetFruit(0, this.data.spot1);
      this.SetFruit(1, this.data.spot2);
      this.SetFruit(2, this.data.spot3);
    }
    this.treeMesh.sprite = this.TreeStages[Mathf.Clamp(this.data.stage - 2, 0, this.TreeStages.Count - 1)];
    if (this.data.stage <= 2)
    {
      this.treeMesh.SetDefault();
      this.treeMesh.Table(1);
      DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
      {
        this.data.stage = 3;
        this.treeMesh.sprite = this.TreeStages[Mathf.Clamp(this.data.stage - 2, 0, this.TreeStages.Count - 1)];
        this.treeMesh.SetDefault();
        this.transform.DOScale(new Vector3(1f, 1.2f, 1f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
        AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.cropPopupSound, this.Center);
      }));
    }
    else
      this.treeMesh.SetDefault();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<ForageTreeSaveData>(this.data);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    if (!Decoration.DeserializeMeta<ForageTreeSaveData>(newMeta, ref this.data))
    {
      this.data.spot1 = false;
      this.data.spot2 = false;
      this.data.spot3 = false;
      this.data.golden = false;
      this.data.stage = 1;
    }
    this.SaveMeta();
  }

  private void SetFruit(int index, bool active)
  {
    switch (index)
    {
      case 0:
        this.data.spot1 = active;
        break;
      case 1:
        this.data.spot2 = active;
        break;
      case 2:
        this.data.spot3 = active;
        break;
    }
    this.spots[index].sprite = (Sprite) null;
    if (!active)
      return;
    Database.GetData<ItemData>(this.GetFruit(index), (Action<ItemData>) (itemData => this.spots[index].sprite = itemData.icon));
  }

  public void Shake(bool fromLocalPlayer)
  {
    if (this.requireRelationship && (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey("Claude") || (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships["Claude"] < 10.0))
    {
      Player.Instance.AddPauseObject("forageTree");
      DialogueController.Instance.SetDefaultBox();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          "Best not to steal from Claude's garden... Maybe if I get to know him better, he'll let me pick fruit from his garden."
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("forageTree")), ignoreDialogueOnGoing: true);
    }
    else
    {
      ParticleManager.Instance.InstantiateParticle(this._treeHitParticle, this.transform.position + new Vector3(0.65f, 2.25f, -2.25f));
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.shakeTreeSound, this.transform.position);
      float x1 = (this.transform.position + Vector3.right * 0.5f - Player.Instance.transform.position).x;
      float num = 0.95f;
      float direction = (float) ((double) Mathf.Sign(x1) * (double) num * 0.85000002384185791);
      DOVirtual.Float(0.0f, 0.45f * direction, 0.16f, (TweenCallback<float>) (x => this.Renderer.material.SetFloat("_Sway", x))).SetLoops<Tweener>(2, LoopType.Yoyo).SetEase<Tweener>(Ease.OutSine).OnComplete<Tweener>((TweenCallback) (() => DOVirtual.Float(0.0f, -0.35f * direction, 0.125f, (TweenCallback<float>) (x => this.Renderer.material.SetFloat("_Sway", x))).SetLoops<Tweener>(2, LoopType.Yoyo).SetEase<Tweener>(Ease.Linear).OnComplete<Tweener>((TweenCallback) (() => this.Renderer.material.SetFloat("_Sway", 0.0f))).SetUpdate<Tweener>(false))).SetUpdate<Tweener>(false);
      DOVirtual.Float(0.0f, 0.25f * direction, 0.1f, (TweenCallback<float>) (x => this.Renderer.material.SetFloat("_Sway", x))).SetDelay<Tweener>(0.57f).SetLoops<Tweener>(2, LoopType.Yoyo).SetEase<Tweener>(Ease.OutSine).OnComplete<Tweener>((TweenCallback) (() => DOVirtual.Float(0.0f, -0.15f * direction, 0.08f, (TweenCallback<float>) (x => this.Renderer.material.SetFloat("_Sway", x))).SetLoops<Tweener>(2, LoopType.Yoyo).SetEase<Tweener>(Ease.Linear).OnComplete<Tweener>((TweenCallback) (() => this.Renderer.material.SetFloat("_Sway", 0.0f))).SetUpdate<Tweener>(false))).SetUpdate<Tweener>(false);
      if (fromLocalPlayer)
      {
        Player.Instance.AddPauseObject("forage");
        Player.Instance.SetPlayerAnimation(new PlayerAnimation()
        {
          facingDirection = Player.Instance.facingDirection,
          hold = WeaponHold.NoGrip,
          swing = SwingAnimation.Push
        });
        DOVirtual.DelayedCall(0.3f, (TweenCallback) (() =>
        {
          Player.Instance.RemovePauseObject("forage");
          Player.Instance.CancelPlayerAnimation();
        })).SetUpdate<Tween>(false);
        for (int index = 0; index < this.spots.Length; ++index)
        {
          switch (index)
          {
            case 0:
              if (this.data.spot1)
                goto default;
              break;
            case 1:
              if (this.data.spot2)
                goto default;
              break;
            case 2:
              if (!this.data.spot3)
                break;
              goto default;
            default:
              this.SetFruit(index, false);
              Vector3 position = this.spots[index].transform.position;
              int fruit = this.GetFruit(index);
              Pickup.Spawn(position.x, position.y, position.z, fruit, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1.1f, spawnForce: 125f);
              if (Utilities.Chance((float) GameSave.Exploration.GetNodeAmount("Exploration7c", 2) * 0.5f))
                Pickup.Spawn(position.x + 0.1f, position.y, position.z, fruit, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1.1f, spawnForce: 125f);
              if (Utilities.Chance(0.004f))
              {
                int id = Tree.explorationMuseumItems.RandomItem<int>();
                Pickup.Spawn(position.x - 0.1f, position.y, position.z, id, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1.1f, spawnForce: 125f);
              }
              Player.Instance.AddEXP(ProfessionType.Exploration, this.forageEXP);
              break;
          }
        }
        this.data.golden = false;
        this.SaveMeta();
        UnityAction<Vector3Int, short, byte[]> onShakeTree = ForageTree.onShakeTree;
        if (onShakeTree != null)
          onShakeTree(this.Position, this.sceneID, this.meta);
      }
      this.data.golden = false;
      this.canShake = false;
      DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.canShake = true));
    }
  }

  private int GetFruit(int index)
  {
    if (this.id == 10751)
    {
      int num1 = SingletonBehaviour<GameSave>.Instance.CurrentWorld.seed + DayCycle.Day;
      Vector3Int position = this.Position;
      int x = position.x;
      int num2 = num1 + x;
      position = this.Position;
      int y = position.y;
      UnityEngine.Random.InitState(num2 + y);
      return ForageTree.goldenTreeItems.RandomItem<int>();
    }
    return !this.data.golden ? this.fruitItem.id : this.goldenFruitItem.id;
  }

  protected override void HandleWoodDrop(bool homeIn)
  {
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex);
    if (!(bool) (UnityEngine.Object) this.seedItem)
      return;
    Vector3 vector3 = new Vector3(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z);
    Pickup.Spawn(vector3.x, vector3.y, vector3.z, this.seedItem.id, homeIn: homeIn);
    for (int index = 0; index < this.spots.Length; ++index)
    {
      switch (index)
      {
        case 0:
          if (this.data.spot1)
            goto default;
          break;
        case 1:
          if (this.data.spot2)
            goto default;
          break;
        case 2:
          if (!this.data.spot3)
            break;
          goto default;
        default:
          this.SetFruit(index, false);
          Vector3 position = this.spots[index].transform.position;
          int fruit = this.GetFruit(index);
          Pickup.Spawn(position.x, position.y, position.z, fruit, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1.1f, spawnForce: 125f);
          if (Utilities.Chance((float) GameSave.Exploration.GetNodeAmount("Exploration7c", 2) * 0.5f))
            Pickup.Spawn(position.x + 0.1f, position.y, position.z, fruit, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1.1f, spawnForce: 125f);
          if (Utilities.Chance(0.004f))
          {
            int id = Tree.explorationMuseumItems.RandomItem<int>();
            Pickup.Spawn(position.x - 0.1f, position.y, position.z, id, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1.1f, spawnForce: 125f);
          }
          Player.Instance.AddEXP(ProfessionType.Exploration, this.forageEXP);
          break;
      }
    }
  }
}
