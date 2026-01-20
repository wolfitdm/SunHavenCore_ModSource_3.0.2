// Decompiled with JetBrains decompiler
// Type: Wish.Crop
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Crop : Decoration, IDamageReceiver, IInteractable
{
  [Header("Crop Settings")]
  [SerializeField]
  public MeshGenerator _growthStage;
  [SerializeField]
  public GameObject _shadow;
  [SerializeField]
  public SeedData _seedItem;
  [SerializeField]
  public ItemData _cropItem;
  [SerializeField]
  private GameObject pickupItem;
  private GameObject _fertilized;
  private int _stage;
  protected bool _swaying;
  public CropSaveData data;
  protected Tween growTween;
  public static UnityAction<int> onCropWatered;
  public static UnityAction<int> onCropInfused;
  public static UnityAction<int> onCropPickedUp;

  protected bool FullyGrown => this.data.stage >= this._seedItem.cropStages.Length - 1;

  public bool CheckGrowth => this.FullyGrown;

  public int DaysLeft
  {
    get
    {
      return this.AdjustedDaysToGrow(this._seedItem.cropStages.Length - 2) - this.TimePassedSincePlanted();
    }
  }

  protected bool Fertilized => this._fertilized.activeInHierarchy;

  protected bool ManaInfused => this.data.manaInfused;

  public SeedData SeedData => this._seedItem;

  public float PercentGrown
  {
    get => (float) this.data.stage / ((float) this._seedItem.cropStages.Length - 1f);
  }

  public override bool Pickaxeable => this.data != null && this.data.frozen;

  public override bool Axeable => this.data != null && this.data.entangled;

  public override void OnDestroyed()
  {
    this.UnFreeze();
    this.UnEntangle();
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    bool flag = true;
    if (!Decoration.DeserializeMeta<CropSaveData>(decorationData.meta, ref this.data))
    {
      this.data.scareCrowEffects = (IList<ScareCrowEffect>) new List<ScareCrowEffect>();
      this.data.dayPlanted = DayCycle.Day;
      this.data.stage = 0;
      int num = this.data.watered ? 1 : 0;
      this.data.watered = SingletonBehaviour<GameSave>.Instance.GetFarmingInfo(new Vector2Int(this.Position.x / 6, this.Position.y / 6), decorationData.sceneID) == FarmingTileInfo.Watered;
      if (num == 0 && this.data.watered)
      {
        UnityAction<int> onCropWatered = Crop.onCropWatered;
        if (onCropWatered != null)
          onCropWatered(this._seedItem.id);
      }
      flag = this.data.watered;
    }
    if (this.data.stolen)
      DOVirtual.DelayedCall(UnityEngine.Random.Range(0.6f, 1.25f), (TweenCallback) (() =>
      {
        this.SpawnPestToStealCrop();
        SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) decorationData.sceneID);
      }));
    if (this.data.stage == 0)
      flag = this.data.watered;
    this._stage = this.StageFromTimePlanted();
    if (this.growTween == null || this.growTween.IsComplete())
      this.SetCropSprite();
    this.SetInfusionParticles();
    this.Fertilize(this.data.fertilizerType, false);
    if (((this.FullyGrown ? 0 : (this._stage > this.data.stage ? 1 : 0)) & (flag ? 1 : 0)) != 0)
      this.Grow();
    this.SetCompleteParticles();
  }

  public void DebugCrop()
  {
    Debug.Log((object) ("stage " + this.data.stage.ToString()));
    Debug.Log((object) ("day planted " + this.data.dayPlanted.ToString()));
    Debug.Log((object) ("watered " + this.data.watered.ToString()));
    Debug.Log((object) ("fertilizerType " + this.data.fertilizerType.ToString()));
    Debug.Log((object) ("onFire " + this.data.onFire.ToString()));
  }

  public override void SaveMeta()
  {
    CropSaveData data = this.data;
    GameSave instance = SingletonBehaviour<GameSave>.Instance;
    Vector3Int position1 = this.Position;
    int x = position1.x / 6;
    position1 = this.Position;
    int y = position1.y / 6;
    Vector2Int position2 = new Vector2Int(x, y);
    int sceneId = (int) this.sceneID;
    int num = instance.GetFarmingInfo(position2, (short) sceneId) == FarmingTileInfo.Watered ? 1 : 0;
    data.watered = num != 0;
    this.meta = ZeroFormatterSerializer.Serialize<CropSaveData>(this.data);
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
    this.SetMeta(new DecorationPositionData()
    {
      id = this.id,
      meta = newMeta,
      sceneID = this.sceneID,
      x = (ushort) this.Position.x,
      y = (ushort) this.Position.y,
      z = (sbyte) this.Position.z
    });
  }

  protected override void Awake()
  {
    base.Awake();
    this.Graphics.GetComponent<MeshGenerator>().OnMeshGenerated += (UnityAction) (() =>
    {
      this.graphics.GetComponent<Renderer>().material.SetFloat("_xOffset", this.transform.position.x);
      this.graphics.GetComponent<Renderer>().material.SetFloat("_yOffset", this.transform.position.y);
      this.graphics.GetComponent<Renderer>().material.SetFloat("_ZVal", this.transform.position.z);
    });
    this._growthStage.transform.position += new Vector3(0.0f, (float) (9.9999997473787516E-06 * (double) this.transform.position.x % 10.0 + 0.00800000037997961), (float) (-9.9999997473787516E-06 * (double) this.transform.position.x % 10.0 - 0.00800000037997961));
  }

  protected int TimePassedSincePlanted() => DayCycle.Day - this.data.dayPlanted;

  protected int StageFromTimePlanted()
  {
    this._stage = 0;
    if ((UnityEngine.Object) this._seedItem == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Error: _seedItem is null");
      return this._stage;
    }
    if (this._seedItem.cropStages == null)
    {
      Debug.LogError((object) "Error: _seedItem.cropStages is null");
      return this._stage;
    }
    for (int i = 0; i < this._seedItem.cropStages.Length - 1 && this.TimePassedSincePlanted() - this.AdjustedDaysToGrow(i) >= 0; ++i)
      ++this._stage;
    return Mathf.Clamp(this._stage, 0, this._seedItem.cropStages.Length - 1);
  }

  private int AdjustedDaysToGrow(int i)
  {
    float daysToGrow = (float) this._seedItem.cropStages[Mathf.Clamp(i + 1, 0, this._seedItem.cropStages.Length - 1)].daysToGrow;
    float num = 1f;
    if (this.data != null)
    {
      if (this.data.scareCrowEffects != null && this.data.scareCrowEffects.Count > 0)
        num += (float) this.data.scareCrowEffects.Count<ScareCrowEffect>((Func<ScareCrowEffect, bool>) (effect => effect == ScareCrowEffect.Fire)) * 0.15f;
      if (this.data.fertilizerType == FertilizerType.Fire1 || this.data.fertilizerType == FertilizerType.Magic1)
        num += 0.3f;
      else if (this.data.fertilizerType == FertilizerType.Fire2 || this.data.fertilizerType == FertilizerType.Magic2)
        num += 0.5f;
      daysToGrow /= num;
    }
    return Mathf.CeilToInt(daysToGrow);
  }

  public bool IsOnFire => this.data.onFire;

  public void Water()
  {
    this.data.watered = true;
    this._stage = this.StageFromTimePlanted();
    if (!this.FullyGrown && this._stage > this.data.stage)
      this.Grow(0.1f);
    this.data.stage = this._stage;
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public void Fertilize(FertilizerType fertilizerType, bool sendMeta = true)
  {
    if ((bool) (UnityEngine.Object) this._fertilized)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this._fertilized);
    ParticleSystem original;
    switch (fertilizerType)
    {
      case FertilizerType.Fire1:
        original = SingletonBehaviour<Prefabs>.Instance.fertilizedParticlesFire1;
        break;
      case FertilizerType.Water1:
        original = SingletonBehaviour<Prefabs>.Instance.fertilizedParticlesWater1;
        break;
      case FertilizerType.Earth2:
      case FertilizerType.Magic2:
        original = SingletonBehaviour<Prefabs>.Instance.fertilizedParticlesEarth2;
        break;
      case FertilizerType.Fire2:
        original = SingletonBehaviour<Prefabs>.Instance.fertilizedParticlesFire2;
        break;
      case FertilizerType.Water2:
        original = SingletonBehaviour<Prefabs>.Instance.fertilizedParticlesWater2;
        break;
      case FertilizerType.Sand:
        original = SingletonBehaviour<Prefabs>.Instance.fertilizedParticlesWater1;
        break;
      case FertilizerType.Slime:
        original = SingletonBehaviour<Prefabs>.Instance.fertilizedParticlesSlime;
        break;
      default:
        original = SingletonBehaviour<Prefabs>.Instance.fertilizedParticlesEarth1;
        break;
    }
    this._fertilized = UnityEngine.Object.Instantiate<ParticleSystem>(original, this.transform).gameObject;
    this.data.fertilizerType = fertilizerType;
    if (fertilizerType == FertilizerType.None)
    {
      this._fertilized.SetActive(false);
    }
    else
    {
      this._fertilized.SetActive(true);
      this.SetFertilizerPosition();
    }
    if (!sendMeta)
      return;
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public bool FertilizeFromPlayer(FertilizerType fertilizerType)
  {
    if (this.data.fertilizerType == fertilizerType || this.data.stage > 1)
      return false;
    this.Fertilize(fertilizerType);
    return true;
  }

  protected void SetFertilizerPosition()
  {
    this._fertilized.transform.position = this.transform.position + new Vector3(0.5f, 0.125f, (float) (-(double) this._seedItem.cropStages[this._stage].height / 24.0));
  }

  protected void Grow(float stage1GrowTime = 0.75f)
  {
    this._stage = this.StageFromTimePlanted();
    float delay = this.data.stage == 0 ? stage1GrowTime : UnityEngine.Random.Range(2f, 3f);
    this.data.stage = this._stage;
    Tween growTween = this.growTween;
    if (growTween != null)
      growTween.Kill();
    this.growTween = DOVirtual.DelayedCall(delay, (TweenCallback) (() =>
    {
      this.SetCropSprite();
      this.SetFertilizerPosition();
      this.transform.DOScale(new Vector3(1f, 1.2f, 1f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.cropPopupSound, this.Center);
      this.growTween = (Tween) null;
    }));
  }

  public void GrowToMax()
  {
    this._stage = this._seedItem.cropStages.Length - 1;
    this._stage = Mathf.Clamp(this._stage + 1, 0, this._seedItem.cropStages.Length - 1);
    this.meta = BitConverter.GetBytes(this._stage);
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      this.SetCropSprite();
      this.SetFertilizerPosition();
      this.transform.DOScale(new Vector3(1f, 1.15f, 1f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
    }));
  }

  protected void SetCropSprite()
  {
    this._growthStage.gameObject.SetActive(true);
    Animator component = this._growthStage.GetComponent<Animator>();
    if (this.data.stage >= this._seedItem.cropStages.Length)
      this.data.stage = this._seedItem.cropStages.Length - 1;
    CropStage cropStage = this.data.dead ? this._seedItem.deadStage : this._seedItem.cropStages[this.data.stage];
    if ((bool) (UnityEngine.Object) component)
      component.runtimeAnimatorController = cropStage.animator;
    this._growthStage.sprite = cropStage.sprite;
    this._growthStage.transform.localPosition = new Vector3(this._growthStage.transform.localPosition.x, (float) ((double) cropStage.offset / 24.0 * 1.4142135381698608), this._growthStage.transform.localPosition.z);
    this._growthStage.SetDefault();
    this._growthStage.Squares[0].TopLeft = new Vector3(this._growthStage.Squares[0].TopLeft.x, cropStage.height, cropStage.height);
    this._growthStage.Squares[0].TopRight = new Vector3(this._growthStage.Squares[0].TopRight.x, cropStage.height, cropStage.height);
    this._growthStage.Flatten(false);
    this._growthStage.GenerateMesh();
    this._shadow.SetActive(false);
    this.SetInfusionParticles();
    this.SetFrozenParticles();
    this.SetOnFireParticles();
    this.SetEntangledParticles();
  }

  public void SetCompleteParticles()
  {
    Transform transform = this.transform.Find("CropCompleteParticle");
    if ((bool) (UnityEngine.Object) transform)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) transform.gameObject);
    if (!this.FullyGrown || this._seedItem.isFlower || Settings.DisableCropDoneParticles)
      return;
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.cropCompleteParticles, this.transform);
    gameObject.transform.localPosition = new Vector3(0.5f, -0.33f, -0.75f);
    gameObject.name = "CropCompleteParticle";
  }

  private void SetFrozenParticles()
  {
    Transform transform = this.transform.Find("FrozenCropParticles");
    if ((bool) (UnityEngine.Object) transform)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) transform.gameObject);
    if (!this.data.frozen)
      return;
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.frozenCropParticles, this.transform);
    gameObject.transform.localPosition = new Vector3(0.5f, -11f / 1000f, -11f / 1000f);
    gameObject.name = "FrozenCropParticles";
  }

  private void SetOnFireParticles()
  {
    Transform transform = this.transform.Find("OnFireCropParticles");
    if ((bool) (UnityEngine.Object) transform)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) transform.gameObject);
    if (!this.data.onFire)
      return;
    if (!SingletonBehaviour<DayCycle>.Instance.WorldRaining)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.onFireCropParticles, this.transform);
      gameObject.transform.localPosition = new Vector3(0.5f, -11f / 1000f, -11f / 1000f);
      gameObject.name = "OnFireCropParticles";
    }
    else
      this.data.onFire = false;
  }

  private void SetEntangledParticles()
  {
    Transform transform = this.transform.Find("EntangledCropParticles");
    if ((bool) (UnityEngine.Object) transform)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) transform.gameObject);
    if (!this.data.entangled)
      return;
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.entangledCropParticles, this.transform);
    gameObject.transform.localPosition = new Vector3(0.5f, -11f / 1000f, -11f / 1000f);
    gameObject.name = "EntangledCropParticles";
  }

  private void SetInfusionParticles()
  {
    Transform transform = this.transform.Find("ManaInfusionParticles");
    if ((bool) (UnityEngine.Object) transform)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) transform.gameObject);
    if (this.data.manaInfused)
    {
      ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(SingletonBehaviour<Prefabs>.Instance.infusedParticles, this.transform);
      particleSystem.transform.localPosition = new Vector3(0.5f, -0.33f, -0.75f);
      particleSystem.name = "ManaInfusionParticles";
    }
    this.StartCoroutine(this.DelaySetInfusionGraphics());
  }

  private IEnumerator DelaySetInfusionGraphics()
  {
    yield return (object) null;
    Renderer component = this._growthStage.GetComponent<Renderer>();
    if (this._seedItem.manaInfusable)
    {
      if (this.data.manaInfused)
        component.material.SetFloat("_Saturation", 1.25f);
      else
        component.material.SetFloat("_Saturation", 0.5f);
    }
  }

  protected new void OnTriggerStay2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (this._swaying || !((UnityEngine.Object) component != (UnityEngine.Object) null) || (double) component.Velocity.sqrMagnitude <= 0.10000000149011612)
      return;
    this._swaying = true;
    float x1 = (this.transform.position + Vector3.right * 0.5f - component.transform.position).x;
    float num = 1.4f;
    float direction = (double) Mathf.Abs(component.Velocity.x) <= (double) Mathf.Abs(component.Velocity.y) ? Mathf.Sign(x1) * (1f - Mathf.Abs(x1)) * num : (float) ((double) Mathf.Sign(x1) * (double) num * 0.85000002384185791);
    if (!((UnityEngine.Object) this.Renderer != (UnityEngine.Object) null))
      return;
    DOVirtual.Float(0.0f, 0.45f * direction, 0.16f, (TweenCallback<float>) (x => this.Renderer.material.SetFloat("_Sway", x))).SetLoops<Tweener>(2, LoopType.Yoyo).SetEase<Tweener>(Ease.OutSine).OnComplete<Tweener>((TweenCallback) (() => DOVirtual.Float(0.0f, -0.125f * direction, 0.1f, (TweenCallback<float>) (x => this.Renderer.material.SetFloat("_Sway", x))).SetLoops<Tweener>(2, LoopType.Yoyo).SetEase<Tweener>(Ease.Linear).OnComplete<Tweener>((TweenCallback) (() =>
    {
      this.Renderer.material.SetFloat("_Sway", 0.0f);
      this._swaying = false;
    }))));
  }

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (this.data.onFire || this.data.entangled || this.data.frozen || damageInfo.hitType != HitType.Scythe || this._seedItem.pickUpAble || this.data.dead)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    if (!this.FullyGrown)
    {
      int daysLeft = this.DaysLeft;
      if (daysLeft == 1)
        SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.UI_Notifications_CropDone_Tomorrow);
      else
        SingletonBehaviour<NotificationStack>.Instance.SendNotification(Regex.Replace(ScriptLocalization.CropGrow, "1111", daysLeft.ToString()));
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    }
    float dropAmount = this.GetDropAmount();
    for (int index = 0; (double) index < (double) dropAmount - 1.0; ++index)
      Pickup.Spawn(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z, this._cropItem.id);
    this.DropToken();
    if (this._cropItem.id == 11021)
    {
      float num = UnityEngine.Random.Range(0.01f, 1.08f);
      for (int index = 0; (double) index < (double) num; ++index)
        Pickup.Spawn(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z, 12021);
    }
    if (this._cropItem.id == 12083)
    {
      float num = UnityEngine.Random.Range(0.01f, 1.08f);
      for (int index = 0; (double) index < (double) num; ++index)
        Pickup.Spawn(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z, 12083);
    }
    int nodeAmount = GameSave.Farming.GetNodeAmount("Farming10a");
    if (nodeAmount > 0 && Utilities.Chance(0.25f))
    {
      if (Utilities.Chance(0.5f))
        Player.Instance.AddOrbsAndRegisterSource(nodeAmount, -1, 1, MoneySource.Exploration);
      else
        Player.Instance.AddTicketsAndRegisterSource(nodeAmount, -1, 1, MoneySource.Exploration);
    }
    Player.Instance.AddEXP(ProfessionType.Farming, this._seedItem.exp);
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.cropHit, this.transform.position, 0.22f, 0.15f);
    this.AddScarecrowEffects();
    if (this.SeedData.regrowable && this.RegrowIfInCorrectSeason())
    {
      this.data.daysGeneratingGold = 0;
      this.data.dayPlanted += this.SeedData.daysToRegrow;
      --this.data.stage;
      this._stage = this.data.stage;
      this.SaveMeta();
      this.SendNewMeta(this.meta);
      this.SetCropSprite();
      this.SetCompleteParticles();
    }
    else
    {
      SingletonBehaviour<TileManager>.Instance.Farm(new Vector2Int(this.Position.x, this.Position.y) / 6);
      SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex);
    }
    UnityAction<int> onCropPickedUp = Crop.onCropPickedUp;
    if (onCropPickedUp != null)
      onCropPickedUp(this._seedItem.id);
    return new DamageHit() { hit = true, damageTaken = 1f };
  }

  private bool RegrowIfInCorrectSeason()
  {
    string str = "";
    SceneSettings sceneSettings;
    if (SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) this.sceneID, out sceneSettings))
      str = sceneSettings.sceneName;
    if (!this.SeedData.isFlower && this.StageFromTimePlanted() < this.SeedData.cropStages.Length - 1)
    {
      bool flag1 = false;
      bool flag2 = false;
      if (str.Contains("GreenHouse"))
      {
        flag2 = true;
        if (str.Contains("Spring") && this.SeedData.seasons.Contains(Season.Spring))
          flag1 = true;
        if (str.Contains("Summer") && this.SeedData.seasons.Contains(Season.Summer))
          flag1 = true;
        if (str.Contains("Fall") && this.SeedData.seasons.Contains(Season.Fall))
          flag1 = true;
        if (str.Contains("Winter") && this.SeedData.seasons.Contains(Season.Winter))
          flag1 = true;
      }
      if (!flag2 && !this.SeedData.seasons.Contains(SingletonBehaviour<DayCycle>.Instance.Season) || flag2 && !flag1)
        return false;
    }
    return true;
  }

  private void AddScarecrowEffects()
  {
    Player.Instance.AddMoneyAndRegisterSource(this.data.daysGeneratingGold * 2, 60101, 1, MoneySource.Exploration, showNotification: true);
    if (this.data.scareCrowEffects == null)
      return;
    foreach (int scareCrowEffect in (IEnumerable<ScareCrowEffect>) this.data.scareCrowEffects)
    {
      if (scareCrowEffect == 12)
        Player.Instance.AddEXP(ProfessionType.Farming, 2f);
      if (scareCrowEffect == 16 /*0x10*/)
        Player.Instance.AddEXP(ProfessionType.Fishing, 2f);
      if (scareCrowEffect == 15)
        Player.Instance.AddEXP(ProfessionType.Combat, 2f);
      if (scareCrowEffect == 13)
        Player.Instance.AddEXP(ProfessionType.Exploration, 2f);
      if (scareCrowEffect == 14)
        Player.Instance.AddEXP(ProfessionType.Mining, 2f);
    }
  }

  private void DropToken()
  {
    if (!Utilities.Chance(0.5f))
      return;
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
    Pickup.Spawn(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z, id);
  }

  private float GetDropAmount()
  {
    float num = (float) ((double) UnityEngine.Random.Range(this._seedItem.dropRange.x, this._seedItem.dropRange.y) + (this.data.fertilizerType == FertilizerType.Earth1 || this.data.fertilizerType == FertilizerType.Magic1 ? 0.15000000596046448 : 0.0) + (this.data.fertilizerType == FertilizerType.Earth2 || this.data.fertilizerType == FertilizerType.Magic2 ? 0.25 : 0.0) + (this.data.fertilizerType == FertilizerType.Slime ? 0.05000000074505806 : 0.0));
    if (this.data.scareCrowEffects != null)
      num += (float) this.data.scareCrowEffects.Count<ScareCrowEffect>((Func<ScareCrowEffect, bool>) (effect => effect == ScareCrowEffect.Spring)) * 0.04f;
    int nodeAmount = GameSave.Farming.GetNodeAmount("Farming8a");
    if (nodeAmount > 0 && this.data.fertilizerType != FertilizerType.None)
      num += 0.04f * (float) nodeAmount;
    if (GameSave.Farming.GetNodeAmount("Farming6a") > 0)
      num += (float) (0.019999999552965164 + 0.019999999552965164 * (double) nodeAmount);
    return num + Player.Instance.GetStat(StatType.ExtraCropChance);
  }

  public void DropSeeds()
  {
    switch (this._seedItem.id)
    {
      case 12023:
      case 12024:
      case 12025:
        Pickup.Spawn(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z, 12120);
        break;
      default:
        Pickup.Spawn(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z, this._seedItem.id);
        break;
    }
  }

  public void DestroyCrop()
  {
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex);
  }

  public void UnFreeze()
  {
    if (!this.data.frozen)
      return;
    this.data.frozen = false;
    this.SetFrozenParticles();
  }

  public void PutOutFire()
  {
    if (!this.data.onFire)
      return;
    this.data.onFire = false;
    this.SetOnFireParticles();
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public void UnEntangle()
  {
    if (!this.data.entangled)
      return;
    this.data.entangled = false;
    this.SetEntangledParticles();
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (this.data.dead)
    {
      Player.Instance.Pickup(11100);
      UnityAction<int> onCropPickedUp = Crop.onCropPickedUp;
      if (onCropPickedUp != null)
        onCropPickedUp(this._seedItem.id);
      SingletonBehaviour<TileManager>.Instance.Farm(new Vector2Int(this.Position.x, this.Position.y) / 6);
      SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex);
    }
    else if (this._seedItem.manaInfusable && !this.ManaInfused && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ManaInfusion"))
    {
      if ((double) Player.Instance.Mana >= 5.0)
      {
        this.data.manaInfused = true;
        UnityAction<int> onCropInfused = Crop.onCropInfused;
        if (onCropInfused != null)
          onCropInfused(this._seedItem.id);
        this.SaveMeta();
        this.SendNewMeta(this.meta);
        Player.Instance.Infuse();
        Player.Instance.UseMana(5f);
        this.SetInfusionParticles();
      }
      else
      {
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
        SingletonBehaviour<NotificationStack>.Instance.SendNotification("Requires 5 mana.");
      }
    }
    else
    {
      Player.Instance.Pickup(this._cropItem.id, (int) this.GetDropAmount());
      UnityAction<int> onCropPickedUp = Crop.onCropPickedUp;
      if (onCropPickedUp != null)
        onCropPickedUp(this._seedItem.id);
      this.DropToken();
      this.AddScarecrowEffects();
      Player.Instance.AddEXP(ProfessionType.Farming, this._seedItem.exp);
      SingletonBehaviour<TileManager>.Instance.Farm(new Vector2Int(this.Position.x, this.Position.y) / 6);
      SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex);
    }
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
        interactionText = new List<string>()
        {
          this.InteractionText
        },
        canInteract = this.data.dead || this._seedItem.manaInfusable && !this.ManaInfused && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ManaInfusion") || this._seedItem.pickUpAble && this.FullyGrown
      };
    }
  }

  private string InteractionText
  {
    get
    {
      if (this.data.dead)
        return "Remove";
      return this._seedItem.manaInfusable && !this.ManaInfused && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ManaInfusion") ? "Infuse" : "Harvest";
    }
  }

  protected void OnDestroy()
  {
    if (this.data == null || !this.FullyGrown || !(bool) (UnityEngine.Object) this.pickupItem || GameManager.ApplicationQuitting || GameManager.SceneTransitioning)
      return;
    this.SpawnPickupToWalkAway();
  }

  private void SpawnPickupToWalkAway()
  {
    GameObject pickup = UnityEngine.Object.Instantiate<GameObject>(this.pickupItem, this.transform.position, Quaternion.identity);
    bool right = (double) this.transform.position.x > 105.0;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) pickup.gameObject, 4f);
    if (right)
    {
      MeshGenerator componentInChildren = pickup.GetComponentInChildren<MeshGenerator>();
      if ((bool) (UnityEngine.Object) componentInChildren)
        componentInChildren.flip = true;
    }
    DOVirtual.DelayedCall(2.5f, (TweenCallback) (() =>
    {
      Color color = Color.white;
      DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => pickup.transform.Find("Graphics").GetComponent<Renderer>().material.SetColor("_Color", x)), 0.0f, 1.5f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late);
    }));
    DOVirtual.DelayedCall(1.4f, (TweenCallback) (() => pickup.transform.DOBlendableMoveBy(new Vector3(right ? -3.5f : 3.5f, 0.0f, 0.0f), 2.3f).SetEase<Tweener>(Ease.InOutSine)));
  }

  private void SpawnPestToStealCrop()
  {
    GameObject original = SingletonBehaviour<Prefabs>.Instance.springPest;
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        original = SingletonBehaviour<Prefabs>.Instance.springPest;
        break;
      case Season.Summer:
        original = SingletonBehaviour<Prefabs>.Instance.summerPest;
        break;
      case Season.Fall:
        original = SingletonBehaviour<Prefabs>.Instance.fallPest;
        break;
      case Season.Winter:
        original = SingletonBehaviour<Prefabs>.Instance.winterPest;
        break;
    }
    bool right = Utilities.Chance(0.5f);
    GameObject pickup = UnityEngine.Object.Instantiate<GameObject>(original, this.transform.position + Vector3.right * (right ? 0.75f : 0.25f) + new Vector3(0.0f, UnityEngine.Random.Range(-0.15f, 0.15f)), Quaternion.identity);
    float delay = 3.4f;
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        delay = 4f;
        break;
      case Season.Summer:
        delay = 4f;
        break;
      case Season.Fall:
        delay = 3.4f;
        break;
      case Season.Winter:
        delay = 4.45f;
        break;
    }
    DestroyUtilities.DestroyDebug((UnityEngine.Object) pickup.gameObject, delay + 2.5f);
    if (right)
    {
      MeshGenerator componentInChildren = pickup.GetComponentInChildren<MeshGenerator>();
      if ((bool) (UnityEngine.Object) componentInChildren)
        componentInChildren.flip = true;
    }
    DOVirtual.DelayedCall(delay + 1f, (TweenCallback) (() =>
    {
      Color color = Color.white;
      DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => pickup.transform.Find("Graphics").GetComponent<Renderer>().material.SetColor("_Color", x)), 0.0f, 1.5f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late);
    }));
    DOVirtual.DelayedCall(delay, (TweenCallback) (() => pickup.transform.DOBlendableMoveBy(new Vector3(right ? -5f : 5f, 0.0f, 0.0f), 2.5f).SetEase<Tweener>(Ease.InOutSine)));
  }

  public void GetNearbyScarecrowEffects()
  {
    float x = 9.75f;
    foreach (RaycastHit2D raycastHit2D in Physics2D.BoxCastAll((Vector2) this.RealCenter, new Vector2(x, x * 1.41421354f), 0.0f, Vector2.zero))
    {
      Scarecrow component = raycastHit2D.transform.GetComponent<Scarecrow>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        component.ApplyEffectsToCrop(this);
    }
  }

  public override void OnPlaced()
  {
    base.OnPlaced();
    this.GetNearbyScarecrowEffects();
  }

  public bool CanBePlacedBecauseScarecrowNearby(Vector2 position, Vector3Int placementPosition)
  {
    float x = 11.75f;
    foreach (RaycastHit2D raycastHit2D in Physics2D.BoxCastAll((Vector2) this.GetCenter((Vector3) position), new Vector2(x, x * 1.41421354f), 0.0f, Vector2.zero))
    {
      Scarecrow component = raycastHit2D.transform.GetComponent<Scarecrow>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && (component.scareCrowEffect == ScareCrowEffect.SunHaven && this.SeedData.farmType == FarmType.Normal || component.scareCrowEffect == ScareCrowEffect.Nelvari && this.SeedData.farmType == FarmType.Nelvari || component.scareCrowEffect == ScareCrowEffect.Withergate && this.SeedData.farmType == FarmType.Withergate) && component.WithinRange(placementPosition))
        return true;
    }
    return false;
  }
}
