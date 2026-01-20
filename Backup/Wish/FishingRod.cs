// Decompiled with JetBrains decompiler
// Type: Wish.FishingRod
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using PSS;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class FishingRod : Tool
{
  [Header("Fishing Settings")]
  public int fishingPower;
  public int fishAttractionRate = 1;
  public float throwDistance = 4f;
  public float powerIncreaseSpeed = 1f;
  public FishingRodType fishingRodType;
  [SerializeField]
  private Bobber _bobber;
  [SerializeField]
  private AnimationCurve _bobberCurve;
  [SerializeField]
  private Transform _bobberStart;
  [SerializeField]
  private LineRenderer _lineRenderer;
  [SerializeField]
  private ParticleSystem _bobberHitWaterParticles;
  [SerializeField]
  private ParticleSystem _waterDistortionParticles;
  [SerializeField]
  private CatenaryLineRenderer _catenary;
  [SerializeField]
  private Slider _powerSlider;
  [SerializeField]
  private List<Image> _sliderImages;
  [SerializeField]
  private Image _powerSliderFillImage;
  [SerializeField]
  private AudioClip bobberHitWaterSound;
  [SerializeField]
  private AudioClip pullFishSound;
  private bool _fishing;
  private float _duration = 1.25f;
  private bool _fishingAnimationComplete;
  private float _power;
  private bool _startCastingLine;
  private bool _canUseFishingRod = true;
  private bool _collectingReward;
  private Vector2 offset;
  public static UnityAction winMiniGame;
  private bool wonMiniGame;
  private float hitSweetSpot;
  public static readonly List<int> fishingMuseumItems = new List<int>()
  {
    20150,
    20151,
    20152,
    20153,
    20154,
    20155,
    20156,
    20157,
    20158,
    20159,
    20160
  };
  private static Tween moveSpeedOnCatchFishTween;
  private static FloatRef moveSpeedOnCatchFishFloatRef = new FloatRef()
  {
    value = 1.3f
  };

  protected override float AttackAnimationDuration
  {
    get => !this._fishing ? -1f : this._attackAnimation.length / this.AttackSpeed();
  }

  protected override float ActionDelay
  {
    get => !this._fishing ? 1.375f / this.AttackSpeed() : this._actionDelay;
  }

  public bool ReadyForFish { get; set; }

  public Fish CurrentFish { get; set; }

  public Fish CurrentFishBeingCaught { get; set; }

  public Fish TargetFish { get; set; }

  public bool Reeling { get; private set; }

  public float ThrowDistance
  {
    get => this.throwDistance + 0.1f * (float) GameSave.Fishing.GetNodeAmount("Fishing5b");
  }

  protected override void Awake()
  {
    base.Awake();
    this._bobber.FishingRod = this;
    this._fishing = false;
    this._fishingAnimationComplete = true;
    this._bobber.gameObject.SetActive(false);
    this._lineRenderer.gameObject.SetActive(false);
    this.DisableFishingPowerSlider();
  }

  protected override void LateUpdate()
  {
    if (GameManager.SceneTransitioning || !(bool) (UnityEngine.Object) this._bobber)
      return;
    if (this._fishingAnimationComplete)
    {
      this._bobber.transform.DOBlendableMoveBy(new Vector3(0.0f, 0.0f, -0.09f), 2f).SetLoops<Tweener>(-1, LoopType.Yoyo).SetEase<Tweener>(Ease.InOutQuad);
      this._fishingAnimationComplete = false;
      this.ReadyForFish = true;
      this._bobber.Bobbing(true);
    }
    if ((bool) (UnityEngine.Object) this.player)
      this.player.IsFishing = this._fishing || this._bobber.MiniGameInProgress || this._collectingReward;
    this._animator.SetInteger("Direction", (int) this.player.facingDirection);
    this._animator.SetBool("Swinging", this.Attacking);
    this._animator.SetBool("Fishing", this._startCastingLine || this._fishing);
    this._animator.SetFloat("AttackSpeed", this.AttackSpeed());
  }

  protected override void OnDisable()
  {
    if (GameManager.ApplicationQuitting)
      return;
    base.OnDisable();
    Player.Instance.RemovePauseObject("fishingrod");
    if ((bool) (UnityEngine.Object) this._bobber.gameObject)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this._bobber.gameObject);
    this.player.IsFishing = false;
  }

  protected override void Action(Vector2Int position)
  {
    if (this.player.IsOwner)
    {
      this._bobber.ResetMiniGame();
      if (this.wonMiniGame && (bool) (UnityEngine.Object) this.CurrentFish)
        this.WinMiniGame(this.hitSweetSpot);
    }
    this.CurrentFish = (Fish) null;
    this.TargetFish = (Fish) null;
    this.Reeling = false;
    this._fishingAnimationComplete = false;
    this._bobber.gameObject.SetActive(this._fishing);
    this._lineRenderer.gameObject.SetActive(this._fishing);
    this._bobber.transform.DOKill();
    if (this._fishing)
    {
      this._bobber.Bobbing(false);
      this._swingAnimation = SwingAnimation.VerticalSlash;
      this._bobber.transform.position = this._bobberStart.position;
      float bobberHeight = this.GetBobberHeight((Vector2) this.player.transform.position);
      float duration = this._duration - (float) (((double) this._bobberStart.transform.position.z - (double) bobberHeight) / 3.0);
      this._bobber.transform.DOBlendableMoveBy(new Vector3(this.offset.x * this.ThrowDistance * this._power, (float) ((double) this.offset.y * (double) this.ThrowDistance * (double) this._power * 1.4142135381698608), 0.0f), duration).SetEase<Tweener>(Ease.OutCubic).SetUpdate<Tweener>(UpdateType.Normal);
      this._bobber.transform.DOBlendableMoveBy(new Vector3(0.0f, 0.0f, this._bobberStart.transform.position.z - bobberHeight), duration - 0.5f).SetEase<Tweener>(this._bobberCurve).OnComplete<Tweener>((TweenCallback) (() => this._fishingAnimationComplete = true)).SetUpdate<Tweener>(UpdateType.Normal);
      DOVirtual.DelayedCall(duration - 1f, (TweenCallback) (() =>
      {
        if (!((UnityEngine.Object) this._bobber != (UnityEngine.Object) null))
          return;
        AudioManager.Instance.PlayOneShot(this.bobberHitWaterSound, this._bobber.transform.position);
      }), false);
      this._bobber.transform.localEulerAngles = new Vector3(0.0f, 0.0f, -45f);
      this._bobber.transform.DOLocalRotate(new Vector3(0.0f, 0.0f, -165f), duration - 1f);
      this._bobber.transform.DOLocalRotate(new Vector3(0.0f, 0.0f, 0.0f), 0.75f).SetDelay<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(duration - 1f);
      DOVirtual.DelayedCall(duration - 1f, (TweenCallback) (() => ParticleManager.Instance.InstantiateParticle(this._bobberHitWaterParticles, this._bobber.transform.position)));
      DOVirtual.DelayedCall(duration - 1f, (TweenCallback) (() => ParticleManager.Instance.InstantiateParticle(this._waterDistortionParticles, this._bobber.transform.position + new Vector3(0.0f, 0.9f, 0.0f))));
      DOVirtual.Float(-0.1f, -0.8f, duration - 1f, (TweenCallback<float>) (x => this._catenary.midOffset = x)).SetEase<Tweener>(Ease.InCubic);
    }
    else
    {
      this._swingAnimation = SwingAnimation.Pull;
      this._bobber.transform.SetParent(this.transform);
    }
  }

  public override void Use1()
  {
    if (!this.player.IsOwner || !this._canUseFishingRod || this.Reeling || this._fishing || !this._startCastingLine)
      return;
    this._power += (float) (0.33000001311302185 * (double) Time.deltaTime * (double) this.powerIncreaseSpeed * (1.0 + 0.079999998211860657 * (double) GameSave.Fishing.GetNodeAmount("Fishing3b")));
    this._power = Mathf.Clamp(this._power, 0.33f, 1f);
    this._powerSlider.value = (float) (((double) this._power - 0.33000001311302185) * 1.5);
    Color color = Color.Lerp(Color.red, Color.green, this._powerSlider.value);
    this._powerSliderFillImage.color = new Color(color.r, color.g, color.b, this._powerSliderFillImage.color.a);
  }

  private void ReelInFish()
  {
    this._frameRate = 8f;
    this.ReadyForFish = false;
    this.Reeling = true;
    this._fishing = !this._fishing;
    this._swingAnimation = this._fishing ? SwingAnimation.VerticalSlash : SwingAnimation.Pull;
    Vector2Int mousePos = this.pos;
    DOVirtual.DelayedCall(this.ActionDelay / this.AttackSpeed(), (TweenCallback) (() => this.Action(mousePos)), false);
    this.SendFishingState((byte) 3);
  }

  public override void ReceiveUseEvent(Vector2 offset, byte[] meta)
  {
    FishingData data;
    if (!UseItem.DeserializeMeta<FishingData>(meta, out data))
      return;
    this.offset = offset;
    this.pos = data.position.ToVector2Int();
    switch (data.state)
    {
      case 0:
        this.Attack(offset, true);
        this.StartCast();
        break;
      case 1:
        this._power = data.power;
        this.CastLine();
        break;
      case 2:
        this.CancelFishingAnimation();
        break;
      case 3:
        this.Attack(offset, true);
        this.ReelInFish();
        break;
    }
  }

  public override void UseDown1()
  {
    if (!this.player.IsOwner || !this._canUseFishingRod || this.Reeling)
      return;
    if (this._fishing)
    {
      if (!this.ReadyForFish)
        return;
      Vector2 offset = this.GetOffset();
      if ((bool) (UnityEngine.Object) this.CurrentFish)
      {
        if (!this._bobber.MiniGameInProgress)
        {
          this._bobber.StartMiniGame(this.CurrentFish.fishData);
          this.CurrentFish.StartMinigame();
        }
        else
        {
          if (!this.Attack(offset, true))
            return;
          float sweetSpot;
          bool miniGameComplete;
          if (this._bobber.FinishMiniGame(out sweetSpot, out miniGameComplete))
          {
            if (!miniGameComplete)
              return;
            this.wonMiniGame = true;
            this.hitSweetSpot = sweetSpot;
            this.ReelInFish();
          }
          else
          {
            this.wonMiniGame = false;
            this.hitSweetSpot = 0.0f;
            this._bobber.ResetMiniGame();
            this.CancelFishingAnimation();
            Player.Instance.AddEXP(ProfessionType.Fishing, 5f);
          }
        }
      }
      else
      {
        this.wonMiniGame = false;
        this.hitSweetSpot = 0.0f;
        this._bobber.ResetMiniGame();
        this.CancelFishingAnimation();
      }
    }
    else
    {
      if (!this.AttemptToUseTool())
        return;
      Vector2 offset = this.GetOffset();
      if (this._startCastingLine || !this.Attack(offset))
        return;
      this.StartCast();
    }
  }

  private void StartCast()
  {
    this._startCastingLine = true;
    this._frameRate = 0.0f;
    this._power = 0.33f;
    this._fishing = false;
    this._swingAnimation = SwingAnimation.VerticalSlash;
    this._powerSliderFillImage.color = Color.red;
    this.offset = this.GetOffset();
    this.EnableFishingPowerSlider();
    this._powerSlider.value = 0.0f;
    this.SendFishingState((byte) 0);
  }

  public override void UseUp1()
  {
    if (!this.player.IsOwner || !this._canUseFishingRod || this.Reeling || this._fishing)
      return;
    if (this._startCastingLine)
    {
      this.DisableFishingPowerSliderWithAnimation();
      if (this.CheckForWater((Vector2) this._bobberStart.position))
        this.CastLine();
      else
        this.CancelFishingAnimation();
    }
    this._startCastingLine = false;
  }

  private void CastLine()
  {
    this._frameRate = 8f;
    this.ReadyForFish = false;
    this.Reeling = false;
    this._swingAnimation = SwingAnimation.VerticalSlash;
    Vector2Int mousePos = this.pos;
    this._fishing = true;
    if (this.player.IsOwner)
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.castLine, 0.55f);
    DOVirtual.DelayedCall(this.ActionDelay / this.AttackSpeed(), (TweenCallback) (() => this.Action(mousePos)), false);
    this.SendFishingState((byte) 1);
  }

  private void SendFishingState(byte state)
  {
    if (!this.player.IsOwner)
      return;
    UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
    if (useEvent == null)
      return;
    useEvent(this.offset, ZeroFormatterSerializer.Serialize<FishingData>(new FishingData()
    {
      state = state,
      position = new SerializedVector2Int(this.pos.x, this.pos.y),
      power = this._power
    }));
  }

  protected void CancelFishingAnimation()
  {
    this.FinishAttackAnimation();
    this.CurrentFish = (Fish) null;
    this.TargetFish = (Fish) null;
    this.Reeling = false;
    this._fishing = false;
    this._canAttack = true;
    this._fishingAnimationComplete = true;
    this._startCastingLine = false;
    if ((bool) (UnityEngine.Object) this._bobber)
    {
      this._bobber.gameObject.SetActive(this._fishing);
      this._bobber.transform.DOKill();
      this._bobber.transform.SetParent(this.transform);
    }
    this._lineRenderer.gameObject.SetActive(this._fishing);
    if (this.gameObject.activeInHierarchy)
      this.StartCoroutine(this.ResetFishingRodRoutine());
    this.SendFishingState((byte) 2);
  }

  protected override Direction GetAttackDirection(Vector2 mousePos)
  {
    return base.GetAttackDirection(mousePos);
  }

  public void HasFish(Fish fish) => this.CurrentFish = fish;

  public void WinMiniGame(float hitSweetSpot)
  {
    AudioManager.Instance.PlayOneShot(this.pullFishSound, this._bobber.transform.position, 0.2f);
    this._canUseFishingRod = false;
    PlayerInput.AllowChangeActionBarItem = false;
    Player.Instance.AddPauseObject("fishingrod");
    foreach (AI ai in Utilities.NPCCast((Vector2) this.transform.position, 500f))
    {
      if (ai.name.Contains("Cow") || ai.name.Contains("Chicken"))
        ai.SetAnimationStateFromTester(2);
    }
    FishData fishData = this.CurrentFish.fishData;
    FishItem fish = fishData.GenerateFish(hitSweetSpot, rodType: this.fishingRodType);
    int amount = GameSave.Fishing.GetNode("Fishing2a") ? (Utilities.Chance((float) GameSave.Fishing.GetNodeAmount("Fishing2a") * 0.03f) ? 2 : 1) : 1;
    int id = fish.id;
    this.CurrentFishBeingCaught = this.CurrentFish;
    bool caughtFish;
    if (Utilities.Chance(Mathf.Lerp(0.15f, 0.0f, Player.Instance.FishingSkill / 10f)))
    {
      float num = UnityEngine.Random.value;
      if ((double) num < 0.33000001311302185)
        id = 15047;
      else if ((double) num < 0.6600000262260437)
        id = 15048;
      caughtFish = false;
      Database.GetData<ItemData>(id, (System.Action<ItemData>) (data =>
      {
        this.CatchFishWithDialogue(id, amount, data.GenerateItem(), fishData, caughtFish);
        this.CurrentFishBeingCaught.Catch();
        DestroyUtilities.DestroyDebug((UnityEngine.Object) this.CurrentFishBeingCaught.gameObject);
        this.CurrentFishBeingCaught = (Fish) null;
      }));
    }
    else
    {
      Item obj = (Item) fish;
      caughtFish = true;
      this.CatchFishWithDialogue(id, amount, obj, fishData, caughtFish);
      this.CurrentFishBeingCaught.Catch();
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.CurrentFishBeingCaught.gameObject);
      this.CurrentFishBeingCaught = (Fish) null;
    }
  }

  public void CatchFishWithDialogue(
    int id,
    int amount,
    Item item,
    FishData fishData,
    bool caughtFish)
  {
    Pickup fishPickup = Pickup.SpawnInternal(this.CurrentFishBeingCaught.transform.position.x, this.CurrentFishBeingCaught.transform.position.y, this.CurrentFishBeingCaught.transform.position.z, item, amount, true, 0.08f, Pickup.BounceAnimation.Fish, playerID: Player.Instance.ID, scene: ScenePortalManager.ActiveSceneIndex);
    int extraItem = 0;
    if (Utilities.Chance(0.05f))
      extraItem = FishingRod.fishingMuseumItems.RandomItem<int>();
    this._collectingReward = true;
    fishPickup.OnReachedPlayer += (UnityAction) (() =>
    {
      if (!((UnityEngine.Object) this.player == (UnityEngine.Object) Player.Instance))
        return;
      DialogueController.Instance.CancelDialogue(false);
      DialogueController.Instance.SetDefaultBox();
      List<string> dialogueText = new List<string>();
      switch (id)
      {
        case 15047:
          dialogueText.Add($"{ScriptLocalization.Minigames_Fishing_Text01} {ScriptLocalization.TinCan_Name}...");
          break;
        case 15048:
          dialogueText.Add($"{ScriptLocalization.Minigames_Fishing_Text02} {ScriptLocalization.AppleCore_Name}...");
          break;
        default:
          dialogueText.Add($"{ScriptLocalization.Minigames_Fishing_Text01} {fishData.FormattedName}!");
          break;
      }
      if (extraItem != 0)
        Database.GetData<ItemData>(extraItem, (System.Action<ItemData>) (data =>
        {
          dialogueText.Add($"{ScriptLocalization.Minigames_Fishing_Text04} {data.FormattedName}{ScriptLocalization.Minigames_Fishing_Text05}");
          DialogueController instance = DialogueController.Instance;
          DialogueNode dialogue = new DialogueNode();
          dialogue.dialogueText = dialogueText;
          UnityAction onComplete = (UnityAction) (() =>
          {
            Player.Instance.CancelPlayerAnimation();
            Player.Instance.Inventory.AddItem(extraItem);
            fishPickup.DestroyPickup();
            this._canUseFishingRod = true;
            PlayerInput.AllowChangeActionBarItem = true;
            PlayerInput.AllowMovement = true;
            Player.Instance.RemovePauseObject("fishingrod");
            UnityAction winMiniGame = FishingRod.winMiniGame;
            if (winMiniGame != null)
              winMiniGame();
            if (caughtFish)
              FishingRod.ApplyBonuses(this.hitSweetSpot, item as FishItem, fishData);
            this.HandleFishingRodReward();
            this._collectingReward = false;
          });
          instance.PushDialogue(dialogue, onComplete);
        }));
      else
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = dialogueText
        }, (UnityAction) (() =>
        {
          Player.Instance.CancelPlayerAnimation();
          fishPickup.DestroyPickup();
          this._canUseFishingRod = true;
          PlayerInput.AllowChangeActionBarItem = true;
          PlayerInput.AllowMovement = true;
          Player.Instance.RemovePauseObject("fishingrod");
          UnityAction winMiniGame = FishingRod.winMiniGame;
          if (winMiniGame != null)
            winMiniGame();
          if (caughtFish)
            FishingRod.ApplyBonuses(this.hitSweetSpot, item as FishItem, fishData);
          this.HandleFishingRodReward();
          this._collectingReward = false;
        }));
      if (!caughtFish || fishData.rarity != ItemRarity.Legendary)
        return;
      Utilities.UnlockAcheivement(33);
    });
  }

  public static void ApplyBonuses(float hitSweetSpot, FishItem fishItem, FishData fishData)
  {
    float num1 = 0.0f;
    if (GameSave.Fishing.GetNode("Fishing3a"))
      num1 = (float) (1 + 2 * GameSave.Fishing.GetNodeAmount("Fishing3a"));
    if (GameSave.Fishing.GetNode("Fishing6a"))
      Player.Instance.AddMana((float) (3.0 + (double) GameSave.Fishing.GetNodeAmount("Fishing6a") * 2.0));
    if (GameSave.Fishing.GetNode("Fishing4a") && Utilities.Chance((float) (0.0099999997764825821 + (double) GameSave.Fishing.GetNodeAmount("Fishing4a") * 0.019999999552965164)))
      Player.Instance.Inventory.AddItem(18006, 1, true);
    if (GameSave.Fishing.GetNode("Fishing5a") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FirstCatch"))
    {
      float num2 = 0.5f + (float) GameSave.Fishing.GetNodeAmount("Fishing5a");
      Player.Instance.AddMoneyAndRegisterSource((int) ((double) fishItem.SellPrice(1) * (double) num2), 60101, 1, MoneySource.Exploration, false);
      Player.Instance.AddTicketsAndRegisterSource((int) ((double) fishItem.TicketSellPrice(1) * (double) num2), 60002, 1, MoneySource.Exploration, false);
      Player.Instance.AddOrbsAndRegisterSource((int) ((double) fishItem.OrbSellPrice(1) * (double) num2), 60001, 1, MoneySource.Exploration, false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FirstCatch", true);
    }
    Player.Instance.AddEXP(ProfessionType.Fishing, ((double) hitSweetSpot > 0.0 ? 1.3f : 1f) * fishData.experience + num1);
    if (!GameSave.Fishing.GetNode("Fishing9a"))
      return;
    Player.Instance.AddDecayingMoveSpeedBuff(ref FishingRod.moveSpeedOnCatchFishTween, FishingRod.moveSpeedOnCatchFishFloatRef, BuffType.CelebrateSuccess, "Celebrate Success", (float) (1.0 + 0.20000000298023224 * (double) GameSave.Fishing.GetNodeAmount("Fishing9a")), 8f);
  }

  private float GetBobberHeight(Vector2 currentPosition)
  {
    Vector2 vector2_1 = currentPosition;
    float num = this._power + 0.175f;
    this.offset = Vector2.Lerp(this.GetOffset().normalized, this.offset.normalized, 0.66f);
    this.offset.Normalize();
    Vector2 vector2_2 = new Vector2(this.offset.x * this.ThrowDistance * num, (float) ((double) this.offset.y * (double) this.ThrowDistance * (double) num * 1.4142135381698608));
    RaycastHit2D[] raycastHit2DArray = Physics2D.CircleCastAll(vector2_1 + vector2_2, 0.25f, Vector2.zero, 0.0f, 1 << LayerMask.NameToLayer("Water"));
    if (raycastHit2DArray.Length == 0)
      return 0.0f;
    float bobberHeight = 99999f;
    foreach (RaycastHit2D raycastHit2D in raycastHit2DArray)
    {
      if ((double) raycastHit2D.collider.transform.position.z < (double) bobberHeight)
        bobberHeight = raycastHit2D.collider.transform.position.z;
    }
    return bobberHeight;
  }

  private bool CheckForWater(Vector2 currentPosition)
  {
    Vector2 vector2_1 = currentPosition;
    float num = this._power + 0.175f;
    this.offset = Vector2.Lerp(this.GetOffset().normalized, this.offset.normalized, 0.66f);
    this.offset.Normalize();
    Vector2 vector2_2 = vector2_1 + new Vector2(this.offset.x * this.ThrowDistance * num, (float) ((double) this.offset.y * (double) this.ThrowDistance * (double) num * 1.4142135381698608));
    return SingletonBehaviour<GameManager>.Instance.HasWater(new Vector2Int((int) vector2_2.x, (int) ((double) vector2_2.y / 1.4142135381698608)));
  }

  private static float QualityExperienceMultiplier(ItemQuality quality)
  {
    switch (quality)
    {
      case ItemQuality.Rare:
        return 1.25f;
      case ItemQuality.Epic:
        return 1.5f;
      case ItemQuality.Legendary:
        return 1.75f;
      default:
        return 1f;
    }
  }

  private void EnableFishingPowerSlider()
  {
    if (!this.player.IsOwner)
      return;
    this._powerSlider.gameObject.SetActive(true);
    foreach (Image sliderImage in this._sliderImages)
    {
      Color color = sliderImage.color;
      sliderImage.color = new Color(color.r, color.g, color.b, 0.0f);
      DOTweenModuleUI.DOColor(sliderImage, new Color(color.r, color.g, color.b, 1f), 0.25f);
    }
  }

  private void DisableFishingPowerSlider()
  {
    this._powerSlider.gameObject.SetActive(false);
    foreach (Image sliderImage in this._sliderImages)
    {
      Color color = sliderImage.color;
      sliderImage.color = new Color(color.r, color.g, color.b, 0.0f);
    }
  }

  private void DisableFishingPowerSliderWithAnimation()
  {
    this._powerSlider.transform.DOShakePosition(0.4f, new Vector3(0.2f * this._power, 0.1f * this._power), 45).OnComplete<Tweener>((TweenCallback) (() => this._powerSlider.gameObject.SetActive(false)));
    foreach (Image sliderImage in this._sliderImages)
    {
      Color color = sliderImage.color;
      sliderImage.color = new Color(color.r, color.g, color.b, 1f);
      DOTweenModuleUI.DOColor(sliderImage, new Color(color.r, color.g, color.b, 0.0f), 0.5f).SetDelay<TweenerCore<Color, Color, ColorOptions>>(0.25f);
    }
  }

  private IEnumerator ResetFishingRodRoutine()
  {
    this._canUseFishingRod = false;
    yield return (object) new WaitForSeconds(0.5f);
    this._canUseFishingRod = true;
  }

  public void HandleFishingRodReward()
  {
    if (this.fishingRodType != FishingRodType.Golden)
      return;
    float num = UnityEngine.Random.Range(1f, 4.64f);
    Player.Instance.Inventory.AddItem(60000, (int) ((double) num * (double) num * (double) num), true);
  }
}
