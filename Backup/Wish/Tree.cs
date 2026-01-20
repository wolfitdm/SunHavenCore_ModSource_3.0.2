// Decompiled with JetBrains decompiler
// Type: Wish.Tree
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UI;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Tree : Decoration, IInteractable
{
  [Header("Tree Settings")]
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
  public float treeHealth;
  public float stumpHealth;
  public bool seasonalTree;
  [SerializeField]
  private ItemData silkDrop;
  [SerializeField]
  protected float exp = 5f;
  [SerializeField]
  protected ItemData _itemData;
  [SerializeField]
  protected Sprite _fallenTreeGraphic;
  [SerializeField]
  protected Sprite _summerFallenTreeGraphic;
  [SerializeField]
  protected Sprite _fallFallenTreeGraphic;
  [SerializeField]
  protected Sprite _winterFallenTreeGraphic;
  [SerializeField]
  protected GameObject _springDecals;
  [SerializeField]
  protected GameObject _summerDecals;
  [SerializeField]
  protected GameObject _fallDecals;
  [SerializeField]
  protected GameObject _winterDecals;
  [SerializeField]
  protected GameObject _stump;
  [SerializeField]
  protected GameObject _decals;
  [SerializeField]
  protected GameObject _shadow;
  [SerializeField]
  protected GameObject _mushroom;
  [SerializeField]
  protected GameObject _cobweb;
  [SerializeField]
  protected TreeType treeType;
  [SerializeField]
  protected Vector2Int _dropAmounts = new Vector2Int(4, 6);
  [SerializeField]
  protected ItemData seeds;
  [SerializeField]
  protected AnimationCurve _fallCurve;
  [SerializeField]
  protected ParticleSystem _treeHitParticle;
  [SerializeField]
  protected ParticleSystem _barkParticles;
  [SerializeField]
  private AudioClip[] _woodHitSounds;
  [SerializeField]
  private AudioClip _treeFallSound;
  [SerializeField]
  private RandomArray bonusDrops;
  public TreeSaveData data;
  private Slider _healthSlider;
  private GameObject _sliderParent;
  protected bool _dying;
  protected float _currentHealth;
  protected Tween healTween;
  protected MeshGenerator treeMesh;
  public static readonly List<int> explorationMuseumItems = new List<int>()
  {
    20200,
    20201,
    20202,
    20203,
    20202,
    20204,
    20205,
    20206,
    20207,
    20208,
    20209
  };

  public bool Dying => this._dying;

  protected bool FullyGrown => this.data.stage == this.TreeStages.Count + 1;

  protected float MaxHealth
  {
    get => this.data.stage > 0 ? this.treeHealth * this.MultiplierFromStage : 1f;
  }

  private float MultiplierFromStage
  {
    get
    {
      return 1f / Mathf.Lerp(4f, 1f, (float) (this.data.stage - 1) / (float) (this.TreeStages.Count - 1));
    }
  }

  public bool FallingOver { get; private set; }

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

  protected Sprite FallenTreeSprite
  {
    get
    {
      if (!this.seasonalTree)
        return this._fallenTreeGraphic;
      switch (SingletonBehaviour<DayCycle>.Instance.Season)
      {
        case Season.Summer:
          return this._summerFallenTreeGraphic;
        case Season.Fall:
          return this._fallFallenTreeGraphic;
        case Season.Winter:
          return this._winterFallenTreeGraphic;
        default:
          return this._fallenTreeGraphic;
      }
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this.treeMesh = this.graphics.GetComponent<MeshGenerator>();
    this._stump?.SetActive(false);
    this.Graphics.GetComponent<MeshGenerator>().position = new Vector3((float) ((int) ((double) this.transform.position.x * 5.0) % 5), (float) ((int) ((double) this.transform.position.y * 5.0) % 5), this.transform.position.z);
    this.data = new TreeSaveData()
    {
      fallen = false,
      stage = this.TreeStages.Count + 1
    };
    this._currentHealth = this.MaxHealth;
    this._healthSlider = this.GetComponentInChildren<Slider>();
    if ((bool) (UnityEngine.Object) this._healthSlider)
    {
      this._healthSlider.value = 1f;
      this._sliderParent = this._healthSlider.transform.parent.gameObject;
      this._sliderParent.SetActive(false);
    }
    this._mushroom.SetActive(false);
    this._cobweb.SetActive(false);
  }

  public void SetTreeStage(int stage)
  {
    this.data.stage = (int) (byte) stage;
    this.SetTreeVisuals();
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<TreeSaveData>(decorationData.meta, ref this.data))
    {
      this.data.fallen = false;
      this.data.mushroom = this.data.mushroom;
      this.data.cobweb = this.data.cobweb;
      this.data.stage = this.TreeStages.Count + 1;
    }
    try
    {
      this.data.fallen = this.data.fallen;
      this.data.mushroom = this.data.mushroom;
      this.data.cobweb = this.data.cobweb;
      this.data.stage = this.data.stage;
    }
    catch (Exception ex)
    {
      this.data = new TreeSaveData()
      {
        fallen = false,
        stage = this.TreeStages.Count + 1
      };
    }
    if (this.data.stage <= 0)
      this.data.stage = this.TreeStages.Count + 1;
    this.SetTreeVisuals();
  }

  private void SetTreeVisuals()
  {
    if (this.FullyGrown)
    {
      this._stump.SetActive(true);
      this._shadow.SetActive(true);
      if (this.data.fallen)
        this.Fall();
      else
        this.Grow();
    }
    else
    {
      this._stump.SetActive(false);
      this._shadow.SetActive(false);
    }
    this._decals.SetActive(this.data.stage >= 3);
    this.fadeWhenBehind = this.data.stage >= 4;
    this.treeMesh.sprite = this.TreeStages[Mathf.Clamp(this.data.stage - 2, 0, this.TreeStages.Count - 1)];
    if (this.data.stage <= 2)
    {
      this.treeMesh.SetDefault();
      this.treeMesh.Table(1);
      DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
      {
        this.data.stage = 3;
        this._decals.SetActive(this.data.stage >= 4);
        this.treeMesh.sprite = this.TreeStages[Mathf.Clamp(this.data.stage - 2, 0, this.TreeStages.Count - 1)];
        this.treeMesh.SetDefault();
        this.transform.DOScale(new Vector3(1f, 1.2f, 1f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(false);
        AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.cropPopupSound, this.Center);
      }));
    }
    else
      this.treeMesh.SetDefault();
    this._currentHealth = !this.data.fallen ? this.MaxHealth : this.stumpHealth;
    this.SetupForageables();
    this.SetDecalsEnabledBySeason();
  }

  protected void SetDecalsEnabledBySeason()
  {
    if (!this.seasonalTree)
      return;
    this._springDecals.SetActive(SingletonBehaviour<DayCycle>.Instance.Season == Season.Spring);
    this._summerDecals.SetActive(SingletonBehaviour<DayCycle>.Instance.Season == Season.Summer);
    this._fallDecals.SetActive(SingletonBehaviour<DayCycle>.Instance.Season == Season.Fall);
    this._winterDecals.SetActive(SingletonBehaviour<DayCycle>.Instance.Season == Season.Winter);
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<TreeSaveData>(this.data);
  }

  public override void UpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
    if (!Decoration.DeserializeMeta<TreeSaveData>(decorationData.meta, ref this.data))
    {
      this.data.fallen = false;
      this.data.mushroom = this.data.mushroom || Utilities.Chance(0.04f);
      this.data.cobweb = this.data.cobweb || Utilities.Chance(0.025f);
      this.data.stage = 1;
    }
    else if (this.data.stage <= 2 || Utilities.Chance(0.52f))
      this.data.stage = Mathf.Min(this.data.stage + 1, this.TreeStages.Count + 1);
    try
    {
      this.data.fallen = this.data.fallen;
      this.data.mushroom = this.data.mushroom;
      this.data.cobweb = this.data.cobweb;
      this.data.stage = this.data.stage;
    }
    catch (Exception ex)
    {
      this.data = new TreeSaveData()
      {
        fallen = false,
        stage = this.TreeStages.Count + 1
      };
    }
    SceneSettings sceneSettings;
    bool flag = SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) decorationData.sceneID, out sceneSettings) && sceneSettings.mapType != MapType.Farm;
    if (this.data.fallen && flag)
      this.data.fallen = Utilities.Chance(0.5f);
    if (!this.data.fallen && this.FullyGrown)
    {
      this.data.mushroom = this.data.mushroom || Utilities.Chance(flag ? 0.035f : 11f / 1000f);
      this.data.cobweb = this.data.cobweb || Utilities.Chance(flag ? 0.032f : 0.018f);
    }
    decorationData.meta = ZeroFormatterSerializer.Serialize<TreeSaveData>(this.data);
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    if (!Decoration.DeserializeMeta<TreeSaveData>(newMeta, ref this.data))
    {
      this.data.cobweb = false;
      this.data.mushroom = false;
    }
    this.SaveMeta();
    this.SetupForageables();
  }

  public float Hit(float damage, Vector3 position, bool crit, bool hitFromLocalPlayer = true)
  {
    if (this._dying || !this.Axeable)
      return 0.0f;
    Tween healTween = this.healTween;
    if (healTween != null)
      healTween.Kill();
    if (hitFromLocalPlayer)
    {
      if (this.data.fallen && GameSave.Exploration.GetNode("Exploration4b"))
        damage *= (float) (1.1000000238418579 + 0.10000000149011612 * (double) GameSave.Exploration.GetNodeAmount("Exploration4b"));
      damage *= 1f + Player.Instance.GetStat(StatType.BonusTreeDamage);
    }
    this._currentHealth -= damage;
    AudioManager.Instance.PlayOneShot(this._woodHitSounds[UnityEngine.Random.Range(0, this._woodHitSounds.Length)], this.transform.position, 0.325f, 0.05f, 0.85f, 1.25f);
    if (!hitFromLocalPlayer)
      FloatingTextManager.Instance.SpawnFloatingDamageText((int) Mathf.Min(damage, this._currentHealth), this.HitPosition + new Vector3(0.0f, 1.41421354f, -1.41421354f), DamageType.Player, crit);
    else
      FloatingTextManager.Instance.SpawnFloatingDamageText((int) damage, this.HitPosition + new Vector3(0.0f, 1.41421354f, -1.41421354f), DamageType.Player, crit);
    this._sliderParent.SetActive(true);
    this._healthSlider.DOValue(Mathf.Clamp(this._currentHealth / (this.data.fallen ? this.stumpHealth : this.MaxHealth), 0.0f, 1f), 0.125f).SetUpdate<TweenerCore<float, float, FloatOptions>>(false);
    if (this.data.fallen)
    {
      ParticleManager.Instance.InstantiateParticle(this._barkParticles, this.transform.position + new Vector3(0.5f, 0.6f, -0.7f));
      if ((double) this._currentHealth <= 0.0)
      {
        this.Die(1.25f, position, hitFromLocalPlayer);
      }
      else
      {
        this._stump.transform.DOScale(new Vector3(1.1f, 0.9f, 1f), 0.35f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(false);
        this.healTween = DOVirtual.DelayedCall(12f, (TweenCallback) (() =>
        {
          if (!(bool) (UnityEngine.Object) this._sliderParent)
            return;
          this._sliderParent.SetActive(false);
        }));
      }
    }
    else
    {
      if (this.FullyGrown)
        ParticleManager.Instance.InstantiateParticle(this._treeHitParticle, this.transform.position + new Vector3(0.5f, 2.5f, -2.5f));
      ParticleManager.Instance.InstantiateParticle(this._barkParticles, this.transform.position + new Vector3(0.5f, 0.6f, -0.7f));
      if ((double) this._currentHealth <= 0.0)
      {
        this.Die(2f, position, hitFromLocalPlayer);
      }
      else
      {
        this.graphics.DOKill();
        this.graphics.DOScale(new Vector3(1.1f, 0.9f, 1f), 0.35f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(false);
        this.healTween = DOVirtual.DelayedCall(12f, (TweenCallback) (() =>
        {
          if (!(bool) (UnityEngine.Object) this._sliderParent)
            return;
          this._sliderParent.SetActive(false);
        }));
      }
    }
    return damage;
  }

  public void Die(float duration, Vector3 position, bool hitFromLocalPlayer = true)
  {
    this._sliderParent.SetActive(false);
    if (!this.FullyGrown)
    {
      if (hitFromLocalPlayer)
      {
        this.SpawnDrops((Vector3) (this.Position / 6) + new Vector3(0.0f, this.transform.position.z / 1.41421354f), true);
        Player.Instance.AddEXP(ProfessionType.Exploration, this.exp * this.MultiplierFromStage);
      }
      this.DestroyTree();
    }
    else if (!this.data.fallen)
    {
      this.data.fallen = true;
      this.FallingOver = true;
      this._stump.transform.SetParent((Transform) null);
      this._stump.SetActive(true);
      float direction = Mathf.Sign((position - this.transform.position - new Vector3(0.5f, 0.0f, 0.0f)).x);
      this.graphics.DOKill();
      this.graphics.transform.localScale = new Vector3(1f, 0.707106769f, 1f);
      this.graphics.DOScale(new Vector3(1.1f, 0.6363961f, 1f), 0.35f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(false);
      foreach (Square square in this.Graphics.GetComponent<MeshGenerator>().Squares)
      {
        square.TopRight.z = 0.0f;
        square.TopLeft.z = 0.0f;
      }
      this.Graphics.GetComponent<MeshGenerator>().sprite = this.FallenTreeSprite;
      this.graphics.transform.eulerAngles = new Vector3(-45f, 0.0f, 0.0f);
      this.graphics.transform.DORotate(new Vector3(-45f, 0.0f, (double) direction == 1.0 ? 90f : -90f), duration).SetEase<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(this._fallCurve).SetUpdate<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(false);
      this.graphics.transform.DOLocalMoveY(-0.5f, duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(this._fallCurve).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(false);
      this.graphics.transform.DOLocalMoveZ(-1f, duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(this._fallCurve).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(false);
      Color treeColor = this.Renderer.material.GetColor("_Color");
      DOTween.ToAlpha((DOGetter<Color>) (() => treeColor), (DOSetter<Color>) (x => this.Renderer.material.SetColor("_Color", x)), 0.0f, duration).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InExpo).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(false);
      if (hitFromLocalPlayer)
      {
        if (Utilities.Chance(0.08f))
        {
          GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.butterfly1, this.transform.position + new Vector3(0.5f, 0.6f, -0.8f), Quaternion.identity);
          gameObject.transform.DOBlendableLocalMoveBy(new Vector3(2.75f, 0.0f, 0.0f), 1.3f).SetEase<Tweener>(Ease.Linear).SetUpdate<Tweener>(false);
          gameObject.transform.DOBlendableLocalMoveBy(new Vector3(0.0f, 3.25f, 0.0f), 1.3f).SetEase<Tweener>(Ease.InSine).SetUpdate<Tweener>(false);
          DestroyUtilities.DestroyDebug((UnityEngine.Object) gameObject, 1.3f);
          MeshRenderer butterflyMeshRenderer = gameObject.GetComponentInChildren<MeshRenderer>();
          DOTween.ToAlpha((DOGetter<Color>) (() => treeColor), (DOSetter<Color>) (x => butterflyMeshRenderer.material.SetColor("_Color", x)), 0.0f, 1.3f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InExpo).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(false);
        }
        if (this.data != null)
        {
          Vector3Int position1;
          if (this.data.mushroom)
          {
            position1 = this.Position;
            double x = (double) position1.x / 6.0;
            position1 = this.Position;
            double y = (double) position1.y / 6.0 * 1.4142135381698608;
            double z = (double) this.transform.position.z;
            Pickup.Spawn((float) x, (float) y, (float) z, 3001);
            Player.Instance.AddEXP(ProfessionType.Exploration, 6f);
          }
          if (this.data.cobweb)
          {
            position1 = this.Position;
            double x1 = (double) (position1.x + 1) / 6.0;
            position1 = this.Position;
            double y1 = (double) position1.y / 6.0 * 1.4142135381698608;
            double z1 = (double) this.transform.position.z;
            int id1 = this.silkDrop.id;
            Pickup.Spawn((float) x1, (float) y1, (float) z1, id1);
            if (GameSave.Exploration.GetNode("Exploration3b") && Utilities.Chance((float) ((double) GameSave.Exploration.GetNodeAmount("Exploration3b") * 0.30000001192092896 + 0.10000000149011612)))
            {
              position1 = this.Position;
              double x2 = (double) (position1.x + 1) / 6.0;
              position1 = this.Position;
              double y2 = (double) position1.y / 6.0 * 1.4142135381698608;
              double z2 = (double) this.transform.position.z;
              int id2 = this.silkDrop.id;
              Pickup.Spawn((float) x2, (float) y2, (float) z2, id2);
            }
            Player.Instance.AddEXP(ProfessionType.Exploration, 6f);
          }
          this.data.cobweb = false;
          this.data.mushroom = false;
          this.SetupForageables();
        }
        DOVirtual.DelayedCall(duration - 0.2f, (TweenCallback) (() => this.SpawnDrops((Vector3) (this.Position / 6) + ((double) direction == 1.0 ? new Vector3(-3f, 0.0f) : new Vector3(3f, 0.0f)) + new Vector3(0.0f, this.transform.position.z / 1.41421354f), false))).SetUpdate<Tween>(false);
        Player.Instance.AddEXP(ProfessionType.Exploration, this.exp);
        if (GameSave.Exploration.GetNode("Exploration8b") && SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Exploration8b") < GameSave.Exploration.GetNodeAmount("Exploration8b") * 50)
        {
          SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.AttackDamage, 0.1f);
          SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.SpellDamage, 0.1f);
          SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Exploration8b", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Exploration8b") + 1);
        }
        Profession.AddSkillNodeStat("Exploration9b", StatType.Mana, 50, 50, 0.1f);
        if (GameSave.Exploration.GetNode("Exploration7b"))
          Player.Instance.AddMana((float) (2 + 2 * GameSave.Exploration.GetNodeAmount("Exploration7b")));
      }
      else
      {
        if (this.data != null)
        {
          this.data.cobweb = false;
          this.data.mushroom = false;
          this.SetupForageables();
        }
        DOVirtual.DelayedCall(duration - 0.2f, (TweenCallback) (() => this.graphics.gameObject.SetActive(false)), false).SetUpdate<Tween>(false);
      }
      DOVirtual.DelayedCall(duration, (TweenCallback) (() => this.TreeFall()), false).SetUpdate<Tween>(false);
      this._currentHealth = this.stumpHealth;
    }
    else
    {
      this._dying = true;
      DOVirtual.DelayedCall(duration, new TweenCallback(this.DestroyTree)).SetUpdate<Tween>(false);
      foreach (Behaviour component in this.GetComponents<Collider2D>())
        component.enabled = false;
      foreach (Renderer componentsInChild in this._decals.GetComponentsInChildren<Renderer>())
      {
        Renderer rend = componentsInChild;
        Color treeColor = rend.material.GetColor("_Color");
        rend.GetComponent<MeshGenerator>().shader = SingletonBehaviour<Prefabs>.Instance.fadeMaterial;
        rend.GetComponent<MeshGenerator>().GenerateMesh();
        rend.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        DOTween.ToAlpha((DOGetter<Color>) (() => treeColor), (DOSetter<Color>) (x => rend.material.SetColor("_Color", x)), 0.0f, duration).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.Linear).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(false);
        DOTween.ToAlpha((DOGetter<Color>) (() => treeColor), (DOSetter<Color>) (x => rend.material.SetColor("_Albedo", x)), 0.0f, duration).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.Linear).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(false);
      }
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this._stump);
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this._shadow);
      if (!hitFromLocalPlayer)
        return;
      Player.Instance.AddEXP(ProfessionType.Exploration, (float) ((double) this.exp * 2.0 / 3.0));
      this.SpawnDrops((Vector3) (this.Position / 6) + new Vector3(0.0f, this.transform.position.z / 1.41421354f), true);
    }
  }

  protected void TreeFall()
  {
    this.Renderer.enabled = false;
    this.data.fallen = true;
    this.FallingOver = false;
  }

  public void DestroyTree() => this.StartCoroutine(this.DestroyTreeWhenFallen());

  private IEnumerator DestroyTreeWhenFallen()
  {
    Tree tree = this;
    while (tree.FallingOver)
      yield return (object) null;
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(tree.Position, tree.Size, (int) ScenePortalManager.ActiveSceneIndex);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) tree.gameObject);
  }

  protected void SpawnDrops(Vector3 fallPosition, bool stumpDrop)
  {
    if (!stumpDrop)
      this.graphics.gameObject.SetActive(false);
    if (this.FullyGrown)
    {
      float num1 = 0.0f;
      if (!stumpDrop && GameSave.Exploration.GetNode("Exploration2b"))
        num1 += (float) GameSave.Exploration.GetNodeAmount("Exploration2b");
      float num2 = (float) UnityEngine.Random.Range(this._dropAmounts.x, this._dropAmounts.y) + num1;
      if (stumpDrop)
        num2 /= 2f;
      for (int index = 0; (double) index < (double) num2; ++index)
      {
        float maxInclusive1 = stumpDrop ? 0.5f : 2f;
        float maxInclusive2 = stumpDrop ? 0.25f : 0.35f;
        Vector2 vector2 = new Vector2(UnityEngine.Random.Range(-maxInclusive1, maxInclusive1), UnityEngine.Random.Range(-maxInclusive2, maxInclusive2));
        Pickup.Spawn(fallPosition.x + vector2.x, (float) (((double) fallPosition.y + (double) vector2.y - 0.5) * 1.4142135381698608), 0.0f, this._itemData.id);
      }
      if (this.treeType == TreeType.NelvariTree)
      {
        for (int index = 0; index < (stumpDrop ? UnityEngine.Random.Range(1, 3) : UnityEngine.Random.Range(1, 4)); ++index)
        {
          float maxInclusive3 = stumpDrop ? 0.5f : 2f;
          float maxInclusive4 = stumpDrop ? 0.25f : 0.35f;
          Vector2 vector2 = new Vector2(UnityEngine.Random.Range(-maxInclusive3, maxInclusive3), UnityEngine.Random.Range(-maxInclusive4, maxInclusive4));
          Pickup.Spawn(fallPosition.x + vector2.x, (float) (((double) fallPosition.y + (double) vector2.y - 0.5) * 1.4142135381698608), 0.0f, 60001);
        }
      }
      else if (this.treeType == TreeType.Oak && (double) Time.time - (double) PlayerFarmQuestManager.startTime > 30.0 && Utilities.Chance(0.3f))
        Pickup.Spawn(fallPosition.x, fallPosition.y * 1.41421354f, 0.0f, 60001);
      if (Utilities.Chance(0.3f))
        Pickup.Spawn(fallPosition.x, fallPosition.y * 1.41421354f, 0.0f, 60001);
      if (!stumpDrop)
      {
        for (int index = 0; (double) index < (double) UnityEngine.Random.Range(0.0f, 2.25f); ++index)
        {
          int id = 18020;
          switch (SingletonBehaviour<DayCycle>.Instance.Season)
          {
            case Season.Spring:
              id = 18020;
              break;
            case Season.Summer:
              id = 18021;
              break;
            case Season.Fall:
              id = 18023;
              break;
            case Season.Winter:
              id = 18022;
              break;
          }
          Pickup.Spawn(fallPosition.x, fallPosition.y * 1.41421354f, 0.0f, id);
        }
      }
      if ((bool) (UnityEngine.Object) this.seeds && Utilities.Chance(stumpDrop ? 0.075f : 0.15f))
      {
        float maxInclusive5 = stumpDrop ? 0.5f : 2f;
        float maxInclusive6 = stumpDrop ? 0.25f : 0.35f;
        Vector2 vector2 = new Vector2(UnityEngine.Random.Range(-maxInclusive5, maxInclusive5), UnityEngine.Random.Range(-maxInclusive6, maxInclusive6));
        Pickup.Spawn(fallPosition.x + vector2.x, (float) (((double) fallPosition.y + (double) vector2.y - 0.5) * 1.4142135381698608), 0.0f, this.seeds.id);
      }
      if (!stumpDrop && GameSave.Exploration.GetNode("Exploration10b") && Utilities.Chance(0.05f * (float) GameSave.Exploration.GetNodeAmount("Exploration10b")))
      {
        int amount;
        int randomDrop = this.bonusDrops.RandomItem(out amount).id;
        for (int index = 0; index < amount; ++index)
          DOVirtual.DelayedCall((float) (0.20000000298023224 + 0.11999999731779099 * (double) index), (TweenCallback) (() => Pickup.Spawn(fallPosition.x, (float) (((double) fallPosition.y - 0.5) * 1.4142135381698608), 0.0f, randomDrop)));
      }
      if (!Utilities.Chance(stumpDrop ? 0.02f : 0.035f))
        return;
      int id1 = Tree.explorationMuseumItems.RandomItem<int>();
      Pickup.Spawn(fallPosition.x, (float) (((double) fallPosition.y - 0.5) * 1.4142135381698608), 0.0f, id1);
    }
    else
    {
      if (this.data.stage < 3)
        return;
      for (int index = 0; index < UnityEngine.Random.Range(this.data.stage - 4, this.data.stage - 1); ++index)
      {
        Vector2 vector2 = new Vector2(UnityEngine.Random.Range(-0.6f, 0.6f), UnityEngine.Random.Range(-0.3f, 0.3f));
        Pickup.Spawn(fallPosition.x + vector2.x, (float) (((double) fallPosition.y + (double) vector2.y - 0.5) * 1.4142135381698608), 0.0f, this._itemData.id);
      }
    }
  }

  public void Grow()
  {
    this._stump?.SetActive(false);
    this.graphics.gameObject.SetActive(true);
    this.data.fallen = false;
    this._currentHealth = this.MaxHealth;
  }

  public void Fall()
  {
    this._stump?.SetActive(true);
    this.graphics.gameObject.SetActive(false);
    this.data.fallen = true;
    this.data.mushroom = false;
    this.data.cobweb = false;
    this._currentHealth = this.stumpHealth;
  }

  public void SetupForageables()
  {
    this._mushroom.SetActive(this.FullyGrown && this.data.mushroom);
    this._cobweb.SetActive(this.FullyGrown && this.data.cobweb);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (this.data.mushroom)
    {
      Player.Instance.Pickup(3001);
      Player.Instance.AddEXP(ProfessionType.Exploration, 6f);
      this.data.mushroom = false;
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }
    this.SetupForageables();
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

  public override InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>() { "Pick" },
        canInteract = this.data.mushroom
      };
    }
  }
}
