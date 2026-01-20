// Decompiled with JetBrains decompiler
// Type: Wish.Player
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using PSS;
using QFSW.QC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

public class Player : 
  Entity,
  IAggroGenerator,
  IDamageReceiver,
  IStatUser,
  IInitializeOnSceneLoad,
  IBuffReceiver
{
  public static Player Instance;
  [Header("Player Settings")]
  [SerializeField]
  private float moveSpeed;
  public GameObject playerGraphics;
  [Header("References")]
  [SerializeField]
  private Transform _useItemsContainer;
  [SerializeField]
  private Transform _useItemTransform;
  private UseItem _useItem;
  [SerializeField]
  private Transform _spell1Transform;
  [SerializeField]
  private Transform _spell2Transform;
  [SerializeField]
  private Transform _spell3Transform;
  [SerializeField]
  private Transform _spell4Transform;
  [SerializeField]
  private MeshGenerator _pickup;
  [SerializeField]
  private PlayerInventory _inventory;
  [SerializeField]
  private CameraController _cameraController;
  [SerializeField]
  private QuestList _questList;
  [SerializeField]
  private Transform mountTransform;
  public ControllerOffset controllerOffset;
  [SerializeField]
  private ChatBubbleStack chatBubbleStack;
  private float depthCached;
  private Vector3 positionCachedForDepthCheck = (Vector3) Vector2.zero;
  private Tween chatBubbleTween;
  private PlayerMount mount;
  private float PreviousMaxHealth;
  private float PreviousMaxMana;
  [HideInInspector]
  public HashSet<FloatRef> moveSpeedMultipliers = new HashSet<FloatRef>();
  [HideInInspector]
  public HashSet<FloatRef> jumpMultipliers = new HashSet<FloatRef>();
  [HideInInspector]
  public Direction facingDirection = Direction.South;
  [HideInInspector]
  public Direction northSouthFacingDirection;
  [HideInInspector]
  public Statistics playerStatistics;
  [HideInInspector]
  public bool overrideFacingDirection;
  [HideInInspector]
  public bool rotateChestDirection;
  [HideInInspector]
  public bool inArena;
  [HideInInspector]
  public sbyte partyState;
  private HashSet<string> _pauseObjects = new HashSet<string>();
  private int _pauseCount;
  [Header("Hitbox Interactions")]
  [SerializeField]
  private BoxCollider2D _hitBox;
  [SerializeField]
  private BoxCollider2D _interactCollider;
  [SerializeField]
  private PlayerInteractions _interactions;
  public UnityAction<Vector2> OnPlayerMove;
  public UnityAction OnUnpausePlayer;
  public UnityAction OnDestinationReached;
  public UnityAction OnJump;
  public static UnityAction OnEnterCombat;
  public static UnityAction OnExitCombat;
  public static UnityAction OnObtainedWeapon;
  public UnityAction OnLand;
  [HideInInspector]
  public Rigidbody2D rigidbody;
  private EntityMovement _movement;
  private BoolTimer _hurtTimer;
  public Vector3 targetVelocity;
  private Camera _playerCamera;
  private float _pathMoveSpeed;
  private SkillStats skillStats;
  private PlayerParticles playerParticles;
  [HideInInspector]
  public Vector2 input;
  [HideInInspector]
  public Vector2 lastWalkingDirection;
  public Vector2 inputAdd;
  private bool _paused;
  private float _currentDepth;
  [HideInInspector]
  public byte emote;
  public static UnityAction<Vector2, byte[]> useEvent;
  public static UnityAction<Vector2, byte[]> spell1Event;
  public static UnityAction<Vector2, byte[]> spell2Event;
  public static UnityAction<Vector2, byte[]> spell3Event;
  public static UnityAction<Vector2, byte[]> spell4Event;
  [Header("Animators")]
  [SerializeField]
  private PlayerAnimationLayers _playerAnimationLayers;
  [SerializeField]
  private Animator _bodyAnimator;
  [SerializeField]
  private Animator _armsAnimator;
  [SerializeField]
  private Animator _eyesAnimator;
  [SerializeField]
  private Animator _mouthAnimator;
  public PlayerCostumeHandler costumeHandler;
  [Header("Particles")]
  [SerializeField]
  private GameObject _flashJumpParticle;
  [SerializeField]
  private GameObject _levelUpParticle;
  public GameObject WinterBreath;
  public bool PlayerGraphicsHidden;
  [Header("NetworkComponents")]
  [SerializeField]
  private GameObject[] _objectsToDestroyAsClient;
  [SerializeField]
  private Component[] _componentsToDestroyAsClient;
  private IPlayerOwnerInitialized[] _objectsToInitializeAsOwner;
  [Header("Audio Sources")]
  [SerializeField]
  private AudioClip _grassFootsteps;
  [SerializeField]
  private AudioClip _snowFootsteps;
  [SerializeField]
  private AudioClip _stoneFootsteps;
  [SerializeField]
  private AudioClip _woodFootsteps;
  [SerializeField]
  private AudioClip _dirtFootsteps;
  [SerializeField]
  private AudioClip _nagaFootstep;
  [SerializeField]
  private AudioClip _flashJump;
  [SerializeField]
  private AudioClip levelUpSound;
  [SerializeField]
  private AudioClip wakeUpSound;
  public static UnityAction OnPlayerInitializedAsOwner;
  public static UnityAction onAirSkip;
  public static UnityAction onCompleteSleep;
  public static UnityAction onPassOut;
  public static UnityAction onDying;
  public UnityAction OnSleeping;
  private float _airborneSmoothFactor = 10f;
  public bool UniqueJump;
  public bool EyesClosed;
  public bool Teleporting;
  private float _cameraZoomLevel = 7.5f;
  protected Coroutine _fullPathRoutine;
  private Vector2 _pathingLocation;
  public UnityAction OnBeginOvernightScreen;
  public UnityAction OnStartSleep;
  public CoroutineQueue overnightQueue = new CoroutineQueue();
  [HideInInspector]
  public string currentScene;
  [HideInInspector]
  public Vector2 currentPosition;
  private bool initialized;
  private int calculationCount;
  private static readonly StatType[] statTypes = (StatType[]) Enum.GetValues(typeof (StatType));
  private int statsIncrementalIndex;
  private bool spell1NotCasting;
  private bool spell2NotCasting;
  private bool spell3NotCasting;
  private bool spell4NotCasting;
  private bool useItemNotUsing;
  private Vector2 lastJumpPos;
  private float lastJumpHeight;
  private float jumpZoneHeight;
  private int sleepPauseFrame;
  private float jumpHeight = 1f;
  private Vector3 _cameraPosition;
  private Tween zoomTween;
  private Tween eyesHurtTween;
  private Tween moveSpeedWhenHurtTween;
  private FloatRef moveSpeedWhenHurtFloatRef = new FloatRef()
  {
    value = 1.3f
  };
  public UnityAction<DamageInfo> onPreReceiveDamage;
  public UnityAction<int> onChangeMount;
  public UnityAction<ushort> onSetUseItem;
  public UnityAction<ushort> onSetSpell1;
  public UnityAction<ushort> onSetSpell2;
  public UnityAction<ushort> onSetSpell3;
  public UnityAction<ushort> onSetSpell4;
  private AsyncOperationHandle currentLoadOp;
  private bool loadingItem;
  private Action onLoadedItem;
  private float overcappedHealth;
  private float overcappedMana;
  private Tween _emoteTween;
  private Tween _petTween;
  private Tween _pickupTween;
  private bool _petting;
  private FloatRef petFloatRef = new FloatRef()
  {
    value = 0.0f
  };
  private FloatRef pickupFloatRef = new FloatRef()
  {
    value = 0.0f
  };
  public float lastPickupTime = -100f;
  public float lastPickaxeTime = -100f;
  private Tween passoutSleepTween;
  public UnityAction<DamageInfo, IDamageReceiver> onHit;
  public UnityAction<DamageInfo, IDamageReceiver> onPreHit;
  private bool sentInCombatEvent;
  public UnityAction<PetItem> onSetPet;
  private static HourlyBuff petBuff;
  private Dictionary<BuffType, Buff> _buffs = new Dictionary<BuffType, Buff>();
  private float _footstepsTimer;
  private float _footstepsVol;

  public float MoveSpeed => this.moveSpeed;

  public Transform UseItemsContainer => this._useItemsContainer;

  public Transform UseItemTransform => this._useItemTransform;

  public UseItem UseItem
  {
    get
    {
      if ((bool) (UnityEngine.Object) this.Spell1 && this.Spell1.Casting)
        return (UseItem) this.Spell1;
      if ((bool) (UnityEngine.Object) this.Spell2 && this.Spell2.Casting)
        return (UseItem) this.Spell2;
      if ((bool) (UnityEngine.Object) this.Spell3 && this.Spell3.Casting)
        return (UseItem) this.Spell3;
      return (bool) (UnityEngine.Object) this.Spell4 && this.Spell4.Casting ? (UseItem) this.Spell4 : this._useItem;
    }
  }

  public SpellUseItem Spell1 { get; private set; }

  public SpellUseItem Spell2 { get; private set; }

  public SpellUseItem Spell3 { get; private set; }

  public SpellUseItem Spell4 { get; private set; }

  public Inventory Inventory
  {
    get
    {
      return !(bool) (UnityEngine.Object) ItemIcon.PrimaryInventory ? (Inventory) this._inventory : ItemIcon.PrimaryInventory;
    }
  }

  public PlayerInventory PlayerInventory => this._inventory;

  public CameraController CameraController => this._cameraController;

  public Camera Camera => this._playerCamera;

  public QuestList QuestList => this._questList;

  public float Health { get; set; }

  public float MaxHealth => this.GetStat(StatType.Health);

  private void UpdateMaxHealth()
  {
    float num = this.MaxHealth + this.overcappedHealth;
    if ((double) this.PreviousMaxHealth < (double) num)
      this.Health += num - this.PreviousMaxHealth;
    this.PreviousMaxHealth = num;
  }

  public float HealthPercentage => this.Health / Mathf.Max(1f, this.MaxHealth);

  public float Mana { get; set; }

  public float MaxMana => this.GetStat(StatType.Mana);

  private void UpdateMaxMana()
  {
    float num = this.MaxMana + this.overcappedMana;
    if ((double) this.PreviousMaxMana < (double) num)
      this.Mana += num - this.PreviousMaxMana;
    this.PreviousMaxMana = num;
  }

  public float ManaPercentage => this.Mana / Mathf.Max(1f, this.MaxMana);

  [HideInInspector]
  public bool pause => this._pauseObjects.Count > 0;

  public PlayerInteractions Interactions => this._interactions;

  public bool IsOwner { get; private set; }

  public bool IsMainMenuPlayer { get; private set; }

  public int ID { get; set; }

  public Vector2Int Position
  {
    get
    {
      return new Vector2Int((int) this.transform.position.x, (int) ((double) this.transform.position.y / 1.4142135381698608 + 0.375));
    }
  }

  public Vector2 ExactPosition
  {
    get
    {
      return new Vector2(this.transform.position.x, (float) ((double) this.transform.position.y / 1.4142135381698608 + 0.375 - (double) this.graphics.position.z / 1.4142135381698608));
    }
  }

  public Vector2 ExactGraphicsPosition
  {
    get
    {
      return new Vector2(this.graphics.position.x, (float) ((double) this.graphics.position.y / 1.4142135381698608 + 0.375 - (double) this.graphics.position.z / 1.4142135381698608));
    }
  }

  public Vector2 GraphicsPosition => (Vector2) this.graphics.transform.position;

  public Vector3 OffsetPosition
  {
    get => (Vector3) new Vector2(this.transform.position.x, this.transform.position.y + 0.5f);
  }

  public PlayerAnimationLayers AnimationLayers => this._playerAnimationLayers;

  public bool Grounded { get; set; } = true;

  public bool GroundedRecently
  {
    get
    {
      return this.Grounded || (double) Time.time - (double) this.LastGroundedTime < 0.10000000149011612;
    }
  }

  public float LastGroundedTime { get; set; } = -100f;

  public int AirSkipsUsed { get; set; }

  public int MaxAirSkips { get; set; } = 1;

  public bool Hurt => this._hurtTimer.Value;

  public bool Invincible { get; set; }

  public bool Chewing => false;

  public Vector2 Velocity => this.rigidbody.velocity;

  public bool Male
  {
    get
    {
      return SingletonBehaviour<GameSave>.Instance.CurrentSave == null || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.male;
    }
  }

  public bool HasHelmet => this.PlayerInventory.HasHelmet;

  public bool HasHat => this.PlayerInventory.HasHat;

  public int Item { get; private set; }

  public ItemData ItemData { get; private set; }

  public int Spell1Item { get; private set; }

  public int Spell2Item { get; private set; }

  public int Spell3Item { get; private set; }

  public int Spell4Item { get; private set; }

  public int ItemIndex { get; private set; }

  public Wish.Item CurrentItem
  {
    get
    {
      switch (this.ItemIndex)
      {
        case -4:
        case -3:
        case -2:
        case -1:
          return (Wish.Item) Wish.Item.Empty;
        default:
          return this.Inventory.Items[this.ItemIndex].item;
      }
    }
  }

  public bool Mounted => (bool) (UnityEngine.Object) this.mount && this.mount.OnMount;

  public Stats Stats { get; private set; }

  public Stats FoodStats { get; private set; }

  public Stats RelationshipStats { get; private set; }

  public Stats MiningStats { get; private set; }

  public Stats SavedStats { get; private set; }

  public bool InMineCart => (UnityEngine.Object) this.MineCart != (UnityEngine.Object) null;

  public Cart MineCart { get; set; }

  public bool InJumpZone { get; set; }

  public bool ControlCameraXY { get; set; } = true;

  public bool IsFishing { get; set; }

  public bool Sleeping { get; set; }

  public bool HasGoldenEggRing { get; set; }

  public bool HasHardwoodRing { get; set; }

  public bool PassedOut { get; set; }

  public bool StandingStill { get; private set; }

  public bool CompleteOvernight { get; set; }

  public bool Dying { get; private set; }

  public bool LeftBed { get; set; } = true;

  public bool Pathing { get; set; }

  public bool ReadyToSleep
  {
    get
    {
      if (Cutscene.Active || Cutscene.WithinMultipartCutscene || !this.AbleToSleep || this.InMineCart || GameManager.SceneTransitioning)
        return false;
      return !(bool) (UnityEngine.Object) SingletonBehaviour<QuestRewards>.Instance || !SingletonBehaviour<QuestRewards>.Instance.AcceptingRewards;
    }
  }

  public bool InCutscene => !Cutscene.Active && !Cutscene.WithinMultipartCutscene;

  public bool AbleToSleep { get; set; } = true;

  public float LastHitTime { get; set; } = -1000f;

  public float TimeSinceLastHit => Time.time - this.LastHitTime;

  public float FirstHitWhileOutOfCombat { get; set; }

  public bool InCombat { get; set; }

  public bool Petting => this._petting;

  public Wish.Pet PlayerPet { get; set; }

  public float ActualCameraZoomLevel
  {
    get => !this.OverrideCameraZoomLevel ? this.SettingsCameraZoomLevel : this.CameraZoomLevel;
  }

  public float SettingsCameraZoomLevel { get; set; } = 7.5f;

  public float CameraZoomLevel
  {
    get => this._cameraZoomLevel;
    set
    {
      this._cameraZoomLevel = value;
      Tween zoomTween = this.zoomTween;
      if (zoomTween != null)
        zoomTween.Kill();
      this.zoomTween = (Tween) this._playerCamera.DOOrthoSize(this.ActualCameraZoomLevel, 0.8f).SetEase<TweenerCore<float, float, FloatOptions>>(Ease.OutQuad);
    }
  }

  public bool OverrideCameraZoomLevel { get; set; }

  public bool CameraLowerBound { get; set; }

  public float FinalMovementSpeed { get; private set; } = 1f;

  private bool OverrideAnimation { get; set; }

  private PlayerAnimation Animation { get; set; }

  public bool CanFaceNorthSouth { get; set; } = true;

  public bool FreezeWalkAnimations { get; set; }

  public bool FreezeJumpAnimation { get; set; }

  public FishingRod FishingRod
  {
    get => !(this._useItem is FishingRod useItem) ? (FishingRod) null : useItem;
  }

  public float FishingSkill
  {
    get
    {
      return (float) ((double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Fishing].level + (double) this.GetStat(StatType.FishingSkill) + (this._useItem is FishingRod useItem ? (double) useItem.fishingPower : 0.0));
    }
  }

  public float ExplorationSkill
  {
    get
    {
      return (float) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Exploration].level + this.GetStat(StatType.ExplorationSkill);
    }
  }

  public float MiningSkill
  {
    get
    {
      return (float) ((double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Mining].level + (double) this.GetStat(StatType.MiningSkill) + (this._useItem is Pickaxe useItem ? (double) useItem.miningSkill : 0.0));
    }
  }

  public float WoodcuttingSkill
  {
    get
    {
      return (float) ((double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Exploration].level + (double) this.GetStat(StatType.ExplorationSkill) + (this._useItem is Axe useItem ? (double) useItem.woodcuttingSkill : 0.0));
    }
  }

  public float FarmingSkill
  {
    get
    {
      return (float) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Farming].level + this.GetStat(StatType.FarmingSkill);
    }
  }

  public float SmithingSkill
  {
    get
    {
      return (float) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Mining].level + this.GetStat(StatType.SmithingSkill);
    }
  }

  public float CombatLevel
  {
    get
    {
      return (float) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Combat].level;
    }
  }

  public float MaxLevel(ProfessionType professionType)
  {
    int a = 0;
    if (GameManager.Multiplayer)
    {
      foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in NetworkLobbyManager.Instance.GamePlayers)
      {
        int num;
        a = Mathf.Max(a, gamePlayer.Value.levels.TryGetValue((int) professionType, out num) ? num : 1);
      }
    }
    else
      a = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[professionType].level;
    return (float) a;
  }

  protected override void Awake()
  {
    base.Awake();
    this._hurtTimer = this.gameObject.AddComponent<BoolTimer>().Constructor(false);
    this._playerCamera = this.GetComponentInChildren<Camera>();
    this.rigidbody = this.GetComponent<Rigidbody2D>();
    this._movement = this.GetComponent<EntityMovement>();
    this.skillStats = this.GetComponent<SkillStats>();
    this.playerParticles = this.GetComponent<PlayerParticles>();
    this.playerStatistics = new Statistics();
    this._pickup.gameObject.SetActive(false);
    this.costumeHandler?.RemoveCostume();
    this.ResetPlayerMaterial();
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    Debug.Log((object) "Making player");
  }

  public void SetGraphicsActive(bool active) => this.graphics.gameObject.SetActive(active);

  public void InitializeAsMainMenuPlayer(CharacterData characterData)
  {
    this.IsOwner = true;
    this.IsMainMenuPlayer = true;
    SingletonBehaviour<CharacterClothingStyles>.Instance.SetCharacterStyles(this._playerAnimationLayers, characterData);
    this.SetBaseStats();
  }

  public void InitializeAsOwner(bool host)
  {
    if (this.initialized)
      return;
    Player.Instance = this;
    this.IsOwner = true;
    Debug.Log((object) "Initializing as Owner");
    this.facingDirection = Direction.South;
    if ((bool) (UnityEngine.Object) this.Inventory)
    {
      this.SetSpell((ushort) SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Spell1"), 1);
      this.SetSpell((ushort) SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Spell2"), 2);
      this.SetSpell((ushort) SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Spell3"), 3);
      this.SetSpell((ushort) SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Spell4"), 4);
    }
    this.CalculateProfessionLevels();
    CharacterData.onLevelUp += new UnityAction<ProfessionType, int>(this.LevelUp);
    this._objectsToInitializeAsOwner = this.GetComponentsInChildren<IPlayerOwnerInitialized>(true);
    foreach (IPlayerOwnerInitialized ownerInitialized in this._objectsToInitializeAsOwner)
    {
      try
      {
        ownerInitialized.Initialize();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
    SingletonBehaviour<GameSave>.Instance.LoadGame();
    SingletonBehaviour<CharacterClothingStyles>.Instance.SetCharacterStyles(this._playerAnimationLayers, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData);
    this._playerAnimationLayers.race = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race;
    this._playerAnimationLayers.male = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.male;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.pet != null)
    {
      Debug.Log((object) "Loading player pet");
      SingletonBehaviour<PetManager>.Instance.SpawnPet(this, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.pet);
    }
    this.Initialize();
    this.SetBaseStats();
    UnityAction initializedAsOwner = Player.OnPlayerInitializedAsOwner;
    if (initializedAsOwner != null)
      initializedAsOwner();
    Debug.Log((object) "Setup OnPlayerInitializedAsOwner");
    this.GetStatByNumberEaten();
    this.PreviousMaxHealth = this.MaxHealth;
    this.PreviousMaxMana = this.MaxMana;
    SingletonBehaviour<GameSave>.Instance.LoadPlayerStats();
    if ((double) this.Mana <= 0.0)
      this.Mana = this.GetStat(StatType.Mana);
    if ((double) this.Health <= 0.0)
      this.Health = this.GetStat(StatType.Health);
    this.HandleQuestProgress();
    this.HandlePreviouslyAcquiredAchievements();
    this.HandleMuseumProgress();
    DOTween.KillAll();
    DOTween.Init((bool?) new bool?(), (bool?) new bool?(), (LogBehaviour?) new LogBehaviour?());
    this.initialized = true;
    if (!GameManager.Multiplayer)
      QuantumConsole.Instance.onSentText += (UnityAction<string>) (x =>
      {
        this.DisplayChatBubble(x);
        this.SendChatMessage(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.characterName, x);
      });
    Debug.Log((object) "Finished Player Initialization");
  }

  private void HandleQuestProgress()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("JourneyToWithergate6Quest") && !this.QuestList.HasQuestOrCompletedQuest("ConfrontingDynus1Quest"))
      this.QuestList.StartQuest("ConfrontingDynus1Quest");
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheSunDragonsProtection9Quest") && !this.QuestList.HasQuestOrCompletedQuest("PathToNelvari1Quest"))
      this.QuestList.StartQuest("PathToNelvari1Quest");
    if (this.QuestList.HasQuest("TheMysteryOfNelvari1Quest"))
      this.QuestList.AbandonQuest("TheMysteryOfNelvari1Quest");
    if (this.QuestList.HasQuest("TheMysteryOfNelvari2Quest"))
      this.QuestList.AbandonQuest("TheMysteryOfNelvari2Quest");
    if (this.QuestList.HasQuest("TheMysteryOfNelvari3Quest"))
      this.QuestList.AbandonQuest("TheMysteryOfNelvari3Quest");
    if (this.QuestList.HasQuest("TheMysteryOfNelvari4Quest"))
      this.QuestList.AbandonQuest("TheMysteryOfNelvari4Quest");
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NewJourneyToWithergateCutscene1"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NorthPassOpened", true);
    if (this.QuestList.HasQuest("Intro1Quest"))
    {
      this.QuestList.AbandonQuest("Intro1Quest");
      this.QuestList.StartQuest("WelcomeToSunHaven3Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("Intro2Quest"))
    {
      this.QuestList.AbandonQuest("Intro2Quest");
      this.QuestList.StartQuest("WelcomeToSunHaven4Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("Intro3Quest"))
    {
      this.QuestList.AbandonQuest("Intro3Quest");
      this.QuestList.StartQuest("DealingWithADragon1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("ClearingTheRoad1Quest"))
    {
      this.QuestList.AbandonQuest("ClearingTheRoad1Quest");
      this.QuestList.StartQuest("NewJourneyToWithergate1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("ClearingTheRoad2Quest"))
    {
      this.QuestList.AbandonQuest("ClearingTheRoad2Quest");
      this.QuestList.StartQuest("NewJourneyToWithergate1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("JourneyToWithergate1Quest"))
    {
      this.QuestList.AbandonQuest("JourneyToWithergate1Quest");
      this.QuestList.StartQuest("NewJourneyToWithergate1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("JourneyToWithergate2Quest"))
    {
      this.QuestList.AbandonQuest("JourneyToWithergate2Quest");
      this.QuestList.StartQuest("NewJourneyToWithergate1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("JourneyToWithergate3Quest"))
    {
      this.QuestList.AbandonQuest("JourneyToWithergate3Quest");
      this.QuestList.StartQuest("NewJourneyToWithergate1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("JourneyToWithergate4Quest"))
    {
      this.QuestList.AbandonQuest("JourneyToWithergate4Quest");
      this.QuestList.StartQuest("NewJourneyToWithergate1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("JourneyToWithergate5Quest"))
    {
      this.QuestList.AbandonQuest("JourneyToWithergate5Quest");
      this.QuestList.StartQuest("NewJourneyToWithergate1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuest("JourneyToWithergate6Quest"))
    {
      this.QuestList.AbandonQuest("JourneyToWithergate6Quest");
      this.QuestList.StartQuest("NewJourneyToWithergate1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", false);
    }
    if (this.QuestList.HasQuest("ConfrontingDynus1Quest") || this.QuestList.HasQuest("ConfrontingDynus2Quest") || this.QuestList.HasQuest("ConfrontingDynus3Quest"))
    {
      this.QuestList.AbandonQuest("ConfrontingDynus1Quest");
      this.QuestList.AbandonQuest("ConfrontingDynus2Quest");
      this.QuestList.AbandonQuest("ConfrontingDynus3Quest");
      this.QuestList.StartQuest("TheKingsFavor1Quest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearedDarkSigil", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnakeDefeated", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene13", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene2", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene4", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene2", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene3", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene1", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene2A", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (this.QuestList.HasQuestOrCompletedQuest("ConfrontingDynus4Quest") || this.QuestList.HasQuestOrCompletedQuest("ConfrontingDynus5Quest") || this.QuestList.HasQuestOrCompletedQuest("ConfrontingDynus6Quest"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearedDarkSigil", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene12", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnakeDefeated", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene13", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene2", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene4", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene2", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene3", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene1", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene2A", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CollectedWithergateCrystals"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewCollectedWithergateCrystals", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene3", true);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnwelcomeWelcoming1Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedWithergate", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheKingsFavor8Quest"))
    {
      Player.Instance.QuestList.AbandonQuest("TheKingsFavor7AQuest");
      Player.Instance.QuestList.AbandonQuest("TheKingsFavor7BQuest");
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NivarasLessonGrowthCutscene3"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedWesley", true);
    if (this.MaxLevel() >= 15 && this.QuestList.HasQuest("TheSunDragonsProtection3Quest"))
      DOVirtual.DelayedCall(1.25f, (TweenCallback) (() =>
      {
        MainQuestLineManager objectOfType = UnityEngine.Object.FindObjectOfType<MainQuestLineManager>();
        if (!(bool) (UnityEngine.Object) objectOfType)
          return;
        objectOfType.StartPart2();
      }));
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheSunDragonsProtection3Quest"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedSHTeleport", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", true);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ANewHome5Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedNVTeleport", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnwelcomeWelcoming3Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedWGTeleport", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DarkWaters7Quest"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedBSDTeleport", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", true);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TimeOfNeedCutscene2") && !this.QuestList.HasQuestOrCompletedQuest("TracksToTheCityQuest"))
      Player.Instance.QuestList.StartQuest("TracksToTheCityQuest");
    if (!this.QuestList.HasQuestOrCompletedQuest("SpeakToCristusQuest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedGCApartment", true);
    this.QuestList.AbandonQuest("SpeakToCristusQuest");
  }

  private void HandlePreviouslyAcquiredAchievements()
  {
    List<int> achievementIDs = new List<int>();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AppeasedDynus"))
      achievementIDs.Add(22);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BeatDynus"))
      achievementIDs.Add(23);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarMining"))
      achievementIDs.Add(24);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarFishing"))
      achievementIDs.Add(25);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarFarming"))
      achievementIDs.Add(26);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarForaging"))
      achievementIDs.Add(27);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarGold"))
      achievementIDs.Add(28);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarWithergate"))
      achievementIDs.Add(29);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarFruit"))
      achievementIDs.Add(30);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarCooking"))
      achievementIDs.Add(31 /*0x1F*/);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarRareItems"))
      achievementIDs.Add(32 /*0x20*/);
    bool flag;
    if (SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter("AcceptGloriteThug", out flag))
      achievementIDs.Add(flag ? 37 : 38);
    Utilities.UnlockMultipleAcheivements(achievementIDs);
  }

  private void HandleMuseumProgress()
  {
    if (!GameManager.Host || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FixedMuseumProgress"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("MuseumProgress", SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("MuseumProgress"));
    foreach ((string, int) tuple in MuseumCurator.culturalMuseumProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(tuple.Item1, SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(tuple.Item1));
    foreach ((string, int) tuple in MuseumCurator.aquaticMuseumProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(tuple.Item1, SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(tuple.Item1));
    foreach ((string, int) tuple in MuseumCurator.miningMuseumProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(tuple.Item1, SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(tuple.Item1));
    foreach ((string, int) tuple in AltarRoomRewardCutscene.altarProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(tuple.Item1, SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(tuple.Item1));
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FixedMuseumProgress", true);
  }

  public void InitializeAsClient()
  {
    Debug.Log((object) "Initializing as Client");
    foreach (UnityEngine.Object @object in this._objectsToDestroyAsClient)
      DestroyUtilities.DestroyDebug(@object);
    foreach (UnityEngine.Object @object in this._componentsToDestroyAsClient)
      DestroyUtilities.DestroyDebug(@object);
    this.SetBaseStats();
  }

  public void SetBaseStats()
  {
    this.Stats = new Stats();
    this.Stats.Set(new Stat(StatType.HealthRegen, 0.025f));
    this.Stats.Set(new Stat(StatType.ManaRegen, 0.2f));
    this.Stats.Set(new Stat(StatType.AttackSpeed, 1f));
    this.Stats.Set(new Stat(StatType.SpellAttackSpeed, 1f));
    this.Stats.Set(new Stat(StatType.Movespeed, 1.22f));
    this.Stats.Set(new Stat(StatType.Jump, 1f));
    this.Stats.Set(new Stat(StatType.AttackDamage, 0.0f));
    this.Stats.Set(new Stat(StatType.Health, 30f));
    this.Stats.Set(new Stat(StatType.Mana, 20f));
    this.Stats.Set(new Stat(StatType.Crit, 0.1f));
    this.Stats.Set(new Stat(StatType.MiningCrit, 0.1f));
    this.Stats.Set(new Stat(StatType.WoodcuttingCrit, 0.1f));
    this.FoodStats = new Stats();
    this.RelationshipStats = new Stats();
    this.MiningStats = new Stats();
    this.SavedStats = new Stats();
    this.ResetHealthAndMana();
  }

  private void ResetHealthAndMana()
  {
    this.Health = this.GetStat(StatType.Health);
    this.Mana = this.GetStat(StatType.Mana);
  }

  private void AddHealthAndManaOvernight()
  {
    float num1 = 360f;
    float num2 = (float) (1.0499999523162842 + 0.15000000596046448 * (double) GameSave.Combat.GetNodeAmount("Combat8d"));
    if (GameSave.Combat.GetNode("Combat8d"))
      num1 *= num2;
    this.AddMana((float) ((double) this.GetStat(StatType.ManaRegen) * (double) num1 + (double) this.MaxMana * 0.40000000596046448 * (double) num2));
    this.Heal((float) ((double) this.GetStat(StatType.HealthRegen) * (double) num1 + (double) this.MaxHealth * 0.40000000596046448 * (double) num2));
  }

  public void GetStatByNumberEaten()
  {
    this.FoodStats = new Stats();
    ++this.calculationCount;
    int currentCalculationCount = this.calculationCount;
    foreach (KeyValuePair<int, int> foodStat in SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.foodStats)
      Database.GetData<FoodData>(foodStat.Key, (Action<FoodData>) (data =>
      {
        if (currentCalculationCount != this.calculationCount)
          return;
        data.AddPlayerStatByNumberEaten();
      }));
  }

  public void GetRelationshipStats()
  {
    this.RelationshipStats = new Stats();
    if (!GameSave.Exploration.GetNode("Exploration8d"))
      return;
    int num = 0;
    foreach (KeyValuePair<string, float> relationship in SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships)
    {
      NPCAI npcai;
      if (SingletonBehaviour<NPCManager>.Instance._npcs.TryGetValue(relationship.Key, out npcai) && npcai.Romanceable)
        num += (int) ((double) relationship.Value / 5.0);
    }
    this.RelationshipStats.Add(new Stat(StatType.Mana, Mathf.Min(50f, (float) num * (float) (0.25 + 0.25 * (double) GameSave.Exploration.GetNodeAmount("Exploration8d")))));
  }

  protected virtual void Update()
  {
    if (!this.IsOwner)
      return;
    if (Cutscene.Active || this.Pathing)
    {
      this._interactions.enabled = false;
      this._interactions.ClearInteractables();
      this._hitBox.enabled = false;
    }
    else
    {
      if ((bool) (UnityEngine.Object) this._interactions)
        this._interactions.enabled = true;
      this._hitBox.enabled = true;
      this.HandleInput();
      if ((UnityEngine.Object) Player.Instance == (UnityEngine.Object) this && !UIHandler.InventoryOpen && !this.pause && !this.Sleeping && !GameManager.SceneTransitioning)
      {
        this._useItem = this.UseItemTransform.GetComponentInChildren<UseItem>();
        this.Spell1 = this._spell1Transform.GetComponentInChildren<SpellUseItem>();
        this.Spell2 = this._spell2Transform.GetComponentInChildren<SpellUseItem>();
        this.Spell3 = this._spell3Transform.GetComponentInChildren<SpellUseItem>();
        this.Spell4 = this._spell4Transform.GetComponentInChildren<SpellUseItem>();
        if (MouseVisualManager.UsingController || (bool) (UnityEngine.Object) EventSystem.current && !EventSystem.current.IsPointerOverGameObject() && PlayerInput.AllowChangeActionBarItem)
        {
          this.spell1NotCasting = (UnityEngine.Object) this.Spell1 == (UnityEngine.Object) null || !this.Spell1.Casting;
          this.spell2NotCasting = (UnityEngine.Object) this.Spell2 == (UnityEngine.Object) null || !this.Spell2.Casting;
          this.spell3NotCasting = (UnityEngine.Object) this.Spell3 == (UnityEngine.Object) null || !this.Spell3.Casting;
          this.spell4NotCasting = (UnityEngine.Object) this.Spell4 == (UnityEngine.Object) null || !this.Spell4.Casting;
          this.useItemNotUsing = (UnityEngine.Object) this._useItem == (UnityEngine.Object) null || !this._useItem.Using;
          if (this.useItemNotUsing && this.spell2NotCasting && this.spell3NotCasting && this.spell4NotCasting)
          {
            if (PlayerInput.GetButtonDown(Button.Spell1))
            {
              if ((UnityEngine.Object) this.Spell1 != (UnityEngine.Object) null)
                this.Spell1.UseDown1();
              else
                UIHandler.Instance.OpenInventoryAndStartSettingSpell(0);
            }
            if (PlayerInput.GetButtonUp(Button.Spell1))
              this.Spell1?.UseUp1();
            if (PlayerInput.GetButton(Button.Spell1))
              this.Spell1?.Use1();
          }
          if (this.useItemNotUsing && this.spell1NotCasting && this.spell3NotCasting && this.spell4NotCasting)
          {
            if (PlayerInput.GetButtonDown(Button.Spell2))
            {
              if ((UnityEngine.Object) this.Spell2 != (UnityEngine.Object) null)
                this.Spell2.UseDown1();
              else
                UIHandler.Instance.OpenInventoryAndStartSettingSpell(1);
            }
            if (PlayerInput.GetButtonUp(Button.Spell2))
              this.Spell2?.UseUp1();
            if (PlayerInput.GetButton(Button.Spell2))
              this.Spell2?.Use1();
          }
          if (this.useItemNotUsing && this.spell1NotCasting && this.spell2NotCasting && this.spell4NotCasting)
          {
            if (PlayerInput.GetButtonDown(Button.Spell3))
            {
              if ((UnityEngine.Object) this.Spell3 != (UnityEngine.Object) null)
                this.Spell3.UseDown1();
              else
                UIHandler.Instance.OpenInventoryAndStartSettingSpell(2);
            }
            if (PlayerInput.GetButtonUp(Button.Spell3))
              this.Spell3?.UseUp1();
            if (PlayerInput.GetButton(Button.Spell3))
              this.Spell3?.Use1();
          }
          if (this.useItemNotUsing && this.spell1NotCasting && this.spell2NotCasting && this.spell3NotCasting)
          {
            if (PlayerInput.GetButtonDown(Button.Spell4))
            {
              if ((UnityEngine.Object) this.Spell4 != (UnityEngine.Object) null)
                this.Spell4.UseDown1();
              else
                UIHandler.Instance.OpenInventoryAndStartSettingSpell(3);
            }
            if (PlayerInput.GetButtonUp(Button.Spell4))
              this.Spell4?.UseUp1();
            if (PlayerInput.GetButton(Button.Spell4))
              this.Spell4?.Use1();
          }
          this.spell1NotCasting = (UnityEngine.Object) this.Spell1 == (UnityEngine.Object) null || !this.Spell1.Casting;
          this.spell2NotCasting = (UnityEngine.Object) this.Spell2 == (UnityEngine.Object) null || !this.Spell2.Casting;
          this.spell3NotCasting = (UnityEngine.Object) this.Spell3 == (UnityEngine.Object) null || !this.Spell3.Casting;
          this.spell4NotCasting = (UnityEngine.Object) this.Spell4 == (UnityEngine.Object) null || !this.Spell4.Casting;
          this.useItemNotUsing = (UnityEngine.Object) this._useItem == (UnityEngine.Object) null || !this._useItem.Using;
          if (this.CanUseUseItem)
          {
            if (PlayerInput.GetButtonDown(Button.Swing) || PlayerInput.GetButtonDown("RightSwing") && !this.controllerOffset.PlacementMode)
              this._useItem?.UseDown1();
            if (PlayerInput.GetButtonUp(Button.Swing) || PlayerInput.GetButtonUp("RightSwing") && !this.controllerOffset.PlacementMode)
              this._useItem?.UseUp1();
            if (PlayerInput.GetButton(Button.Swing) || PlayerInput.GetButton("RightSwing") && !this.controllerOffset.PlacementMode)
              this._useItem?.Use1();
            if (!MouseVisualManager.UsingController || !SingletonBehaviour<HelpTooltips>.Instance.HasNotifications)
            {
              if (PlayerInput.GetButton(Button.Use2))
                this._useItem?.Use2();
              if (PlayerInput.GetButtonDown(Button.Use2))
                this._useItem?.UseDown2();
              if (PlayerInput.GetButtonUp(Button.Use2))
                this._useItem?.UseUp2();
            }
          }
        }
        if (PlaySettingsManager.PlaySettings.enableEmotes)
        {
          if (PlayerInput.GetButtonDown("Emote1"))
            this.Emote((byte) 1);
          if (PlayerInput.GetButtonDown("Emote2"))
            this.Emote((byte) 2);
          if (PlayerInput.GetButtonDown("Emote3"))
            this.Emote((byte) 3);
          if (PlayerInput.GetButtonDown("Emote4"))
            this.Emote((byte) 5);
          if (PlayerInput.GetButtonDown("Emote5"))
            this.Emote((byte) 6);
          if (PlayerInput.GetButtonDown("Emote6"))
            this.Emote((byte) 7);
        }
        if (PlayerInput.GetButtonDown(Button.Interact))
          this._interactions.FirstInteractable?.Interact(0);
        if (PlayerInput.GetButtonDown("Pickup"))
          this._interactions.FirstInteractable?.Interact(1);
        if (PlayerInput.AllowInput && PlayerInput.GetButtonDown(Button.Escape, true))
          this.EndInteraction();
      }
      this.UpdateMyStatsIncremental();
    }
    this.FixedUpdateOLD();
    if ((UnityEngine.Object) this.PlayerPet != (UnityEngine.Object) null)
      this.PlayerPet.Graphics.gameObject.SetActive(!Cutscene.Active);
    this.UpdateMaxHealth();
    this.UpdateMaxMana();
    this.Health = Mathf.Clamp(this.Health + this.GetStat(StatType.HealthRegen) * Time.deltaTime, 0.0f, this.MaxHealth + this.overcappedHealth);
    this.Mana = Mathf.Clamp(this.Mana + this.GetStat(StatType.ManaRegen) * Time.deltaTime, 0.0f, this.MaxMana + this.overcappedMana);
  }

  private void UpdateMyStats()
  {
    for (int index = 0; index < Player.statTypes.Length; ++index)
    {
      StatType statType = Player.statTypes[index];
      float myStat = this.GetMyStat(statType);
      this.SavedStats.Set(statType, myStat);
    }
  }

  private void UpdateMyStatsIncremental()
  {
    StatType statType = Player.statTypes[this.statsIncrementalIndex];
    float myStat = this.GetMyStat(statType);
    this.SavedStats.Set(statType, myStat);
    ++this.statsIncrementalIndex;
    if (this.statsIncrementalIndex < Player.statTypes.Length)
      return;
    this.statsIncrementalIndex = 0;
  }

  public void EndInteraction()
  {
    this._interactions.FirstInteractable?.EndInteract(this._interactions.GetInteractionType());
  }

  public bool CanUseUseItem
  {
    get
    {
      return (bool) (UnityEngine.Object) this._useItem && this.spell1NotCasting && this.spell2NotCasting && this.spell3NotCasting && this.spell4NotCasting;
    }
  }

  private void HandleInput()
  {
    this.input = Vector2.zero;
    if (PlayerInput.AllowInput)
    {
      Vector2 vector2;
      if (!this.IsMainMenuPlayer || !MouseVisualManager.UsingController)
      {
        float num1 = PlayerInput.GetAxis("Horizontal");
        float num2 = PlayerInput.GetAxis("Vertical");
        vector2 = new Vector2(num1, num2);
        if (MouseVisualManager.UsingController)
        {
          num1 = (double) Mathf.Abs(num1) > 0.44999998807907104 ? num1 : 0.0f;
          num2 = (double) Mathf.Abs(num2) > 0.44999998807907104 ? num2 : 0.0f;
        }
        this.input = new Vector2(num1, num2);
      }
      else
      {
        vector2 = new Vector2((float) ((PlayerInput.GetButtonDown(Button.MenuLeft) ? -1 : 0) + (PlayerInput.GetButtonDown(Button.MenuRight) ? 1 : 0)), (float) ((PlayerInput.GetButtonDown(Button.MenuUp) ? 1 : 0) + (PlayerInput.GetButtonDown(Button.MenuDown) ? -1 : 0)));
        this.input = vector2;
      }
      this.input = Vector2.Lerp(this.input, this.input.normalized, 0.6666667f);
      if ((double) vector2.magnitude > 0.10000000149011612)
      {
        this.lastWalkingDirection = vector2.normalized;
        if ((bool) (UnityEngine.Object) EventSystem.current)
          EventSystem.current.SetSelectedGameObject((GameObject) null);
      }
      if ((double) this.input.x != 0.0)
        SingletonBehaviour<HelpTooltips>.Instance?.CompleteNotification(8);
    }
    if (this._paused)
    {
      if ((double) this.input.sqrMagnitude <= 0.0099999997764825821)
        this._paused = false;
      else
        this.input = Vector2.zero;
    }
    if (!this._paused && (double) this.rigidbody.velocity.sqrMagnitude <= 0.0099999997764825821)
    {
      if ((double) this.input.sqrMagnitude > 0.0099999997764825821)
      {
        try
        {
          UnityAction onUnpausePlayer = this.OnUnpausePlayer;
          if (onUnpausePlayer != null)
            onUnpausePlayer();
        }
        catch (Exception ex)
        {
          Debug.Log((object) ex);
        }
        this.OnUnpausePlayer = (UnityAction) null;
      }
    }
    this._pauseObjects.RemoveWhere((Predicate<string>) (item => item == null));
    if (this.pause)
      this.input = Vector2.zero;
    this.input.y *= 1.3f;
  }

  private void FixedUpdateOLD()
  {
    if (!this.IsOwner)
      return;
    if (this.Pathing)
    {
      this.Path();
      this.input = this.rigidbody.velocity;
      this.FinalMovementSpeed = 1f;
    }
    else if (Cutscene.Active)
    {
      this.targetVelocity = Vector3.zero;
      this.rigidbody.velocity = (Vector2) this.targetVelocity;
      this.input = this.rigidbody.velocity;
      this.FinalMovementSpeed = 1f;
    }
    else
    {
      this.FinalMovementSpeed = this.moveSpeed * this.GetStat(StatType.Movespeed);
      foreach (FloatRef moveSpeedMultiplier in this.moveSpeedMultipliers)
        this.FinalMovementSpeed *= moveSpeedMultiplier.value;
      this.targetVelocity = (Vector3) ((this.input + this.inputAdd) * this.FinalMovementSpeed);
      float num = !this.Grounded || (double) this.inputAdd.sqrMagnitude >= 0.0099999997764825821 ? this._airborneSmoothFactor : 50f;
      if (this.Hurt)
        num *= 0.3f;
      if (!this.IsMainMenuPlayer && (bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance && this.Grounded)
        this.targetVelocity.y *= SingletonBehaviour<GameManager>.Instance.Normal(this.transform.position).z;
      this.rigidbody.velocity = Vector2.Lerp(this.rigidbody.velocity, (Vector2) this.targetVelocity, Time.deltaTime * num);
      this.StandingStill = (double) this.rigidbody.velocity.magnitude <= 0.0099999997764825821;
      UnityAction<Vector2> onPlayerMove = this.OnPlayerMove;
      if (onPlayerMove != null)
        onPlayerMove((Vector2) this.targetVelocity);
      this.jumpHeight = 1f;
      foreach (FloatRef jumpMultiplier in this.jumpMultipliers)
        this.jumpHeight *= jumpMultiplier.value;
      this._movement.SetJumpMultiplier(this.jumpHeight);
    }
    this.UpdateFacingDirection();
    this.HandleBuffUpdates();
  }

  private void HandleBuffUpdates()
  {
    bool flag = false;
    foreach (KeyValuePair<BuffType, Buff> buff in this._buffs)
    {
      buff.Value.UpdateBuff();
      if (buff.Value.Complete())
        flag = true;
    }
    if (!flag)
      return;
    foreach (KeyValuePair<BuffType, Buff> keyValuePair in this._buffs.ToArray<KeyValuePair<BuffType, Buff>>())
    {
      if (keyValuePair.Value.Complete())
      {
        keyValuePair.Value.FinishBuff();
        this._buffs.Remove(keyValuePair.Key);
      }
    }
  }

  private void LateUpdate()
  {
    if (!this.IsMainMenuPlayer && this.IsOwner)
    {
      if (this.InMineCart)
        this._currentDepth = this.MineCart.transform.position.z;
      float num1;
      if (this.positionCachedForDepthCheck != this.transform.position)
      {
        num1 = SingletonBehaviour<GameManager>.Instance.Depth((Vector2) this.transform.position);
        this.positionCachedForDepthCheck = this.transform.position;
        this.depthCached = num1;
      }
      else
        num1 = this.depthCached;
      float num2 = this.InMineCart || !(bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance ? 0.0f : num1;
      if (this.Grounded && (double) num2 - (this.InJumpZone ? 0.0 : 0.25) > (double) this.graphics.transform.position.z)
      {
        this._movement.Jump(0.0f);
        this.Grounded = false;
      }
      this.graphics.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, this.InMineCart ? this.MineCart.transform.position.z : this._currentDepth - this._movement.JumpHeight);
      if ((double) num2 < (double) this.graphics.transform.position.z)
      {
        this._movement.StopJump();
        if (!this.Grounded)
        {
          if ((double) this._movement.JumpVelocity < 0.20000000298023224)
            AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.playerLand, this.graphics.position, 0.22f, pitchMin: 0.95f, pitchMax: 1.1f);
          UnityAction onLand = this.OnLand;
          if (onLand != null)
            onLand();
        }
        this.Grounded = true;
        this.LastGroundedTime = Time.time;
        this.graphics.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, this.InMineCart ? this.MineCart.transform.position.z : num2 - this._movement.JumpHeight);
      }
      if (this.Grounded)
      {
        if (this.InJumpZone && (double) this.graphics.transform.position.z - 0.30000001192092896 > (double) this.jumpZoneHeight)
        {
          this.ReceiveDamage(new DamageInfo()
          {
            damage = this.MaxHealth * 0.1f,
            damageType = DamageType.Enemy,
            hitPoint = this.transform.position,
            knockBack = 0.0f,
            sender = this.transform,
            trueDamage = true
          });
          this.AddPauseObject("fall");
          DOVirtual.DelayedCall(0.75f, (TweenCallback) (() => this.RemovePauseObject("fall")));
          this.lastJumpHeight = this.jumpZoneHeight;
          this._currentDepth = this.jumpZoneHeight;
          this.transform.position = new Vector3(this.lastJumpPos.x, this.lastJumpPos.y, this.transform.position.z);
          this.graphics.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, this.InMineCart ? this.MineCart.transform.position.z : this.lastJumpHeight - 0.025f);
        }
        else
        {
          this._currentDepth = num2;
          this.lastJumpHeight = this.graphics.position.z;
          this.graphics.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, this.InMineCart ? this.MineCart.transform.position.z : this._currentDepth - this._movement.JumpHeight);
        }
      }
      float z = this._playerCamera.transform.position.z;
      float endValue = (float) ((this.InMineCart ? (double) this.MineCart.transform.position.z : (double) this._currentDepth) - 51.0);
      if (!this.InMineCart && (double) Mathf.Abs(endValue - z) > 1.214213490486145)
        this._playerCamera.transform.DOMoveZ(endValue, 1f);
      if (this.ControlCameraXY)
      {
        this._cameraPosition = Vector3.Lerp(this._cameraPosition, new Vector3((float) Mathf.RoundToInt(this.graphics.transform.position.x * 24f) * 0.0416666679f, (float) Mathf.RoundToInt((float) (((double) this.graphics.transform.position.y - 50.0) * 16.970561981201172)) * 0.0589255653f, this._playerCamera.transform.position.z), 7f * Time.deltaTime);
        this._playerCamera.transform.position = new Vector3(this._cameraPosition.x, this._cameraPosition.y, this._playerCamera.transform.position.z) + this.CameraController.transform.localPosition;
      }
      if ((double) Mathf.Abs(this._playerCamera.orthographicSize - this.ActualCameraZoomLevel) > 0.5 && (this.zoomTween == null || !this.zoomTween.IsActive()))
      {
        Tween zoomTween = this.zoomTween;
        if (zoomTween != null)
          zoomTween.Kill();
        this.zoomTween = (Tween) this._playerCamera.DOOrthoSize(this.ActualCameraZoomLevel, 1.25f).SetEase<TweenerCore<float, float, FloatOptions>>(Ease.Linear);
      }
      if (this.Grounded)
        this.AirSkipsUsed = 0;
      int num3 = this.MaxAirSkips + (GameSave.Exploration.GetNode("Exploration10a") ? 1 : 0);
      if (SingletonBehaviour<GameSave>.Instance.CurrentSave != null && GameSave.Exploration.GetNode("Exploration1a") && (double) num2 - 0.25 > (double) this.graphics.transform.position.z && !this.Petting && !UIHandler.InventoryOpen && this.AirSkipsUsed < num3 && PlayerInput.GetButtonDown(Button.Jump) && !this.UniqueJump)
      {
        int manaCost = this.AirSkipsUsed == 0 ? 5 - GameSave.Exploration.GetNodeAmount("Exploration1a") : 6 - GameSave.Exploration.GetNodeAmount("Exploration10a");
        if ((double) this.Mana >= (double) manaCost)
          this.AirSkip(manaCost);
      }
      if (!Cutscene.Active && !this.Pathing && !this.pause && (double) this.jumpHeight >= 0.34999999403953552 && this.Grounded && !this.UniqueJump && !this.Petting && PlayerInput.GetButton(Button.Jump) && (!MouseVisualManager.UsingController || !UIHandler.UIWasOpenThisFrame))
      {
        this._movement.Jump(this.GetStat(StatType.Jump));
        SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(9);
        SingletonBehaviour<GameSave>.Instance.AddProgressIntCharacter("TimesJumped", 1);
        UnityAction onJump = this.OnJump;
        if (onJump != null)
          onJump();
        this.lastJumpHeight = this.graphics.position.z;
        this.Grounded = false;
      }
      if ((bool) (UnityEngine.Object) this.Inventory)
        this.CurrentItem?.UpdateItem();
      this.CheckForInCombat();
      this.UpdateAudio();
    }
    this.UpdateAnimations();
    if (GameManager.SceneTransitioning && !Cutscene.Active)
    {
      this._armsAnimator.SetFloat("Speed", 0.0f);
      this._bodyAnimator.SetFloat("Speed", 0.0f);
    }
    if (this.IsMainMenuPlayer || !this.IsOwner || !(bool) (UnityEngine.Object) SingletonBehaviour<DayCycle>.Instance || !this.Sleeping || SingletonBehaviour<DayCycle>.Instance.TransitioningDays)
      return;
    this.CheckIfAllPlayersSleeping();
  }

  private void OnDestroy()
  {
    if (!((UnityEngine.Object) Player.Instance == (UnityEngine.Object) this))
      return;
    Player.Instance = (Player) null;
  }

  public Transform Transform => this.transform;

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (Settings.Invincible || this.Invincible || this.Hurt || !this.IsOwner || this.InMineCart || damageInfo.damageType == DamageType.Player || GameManager.SceneTransitioning)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    Boss component;
    if (damageInfo.sender.TryGetComponent<Boss>(out component) && component.partyEventID != Mathf.Abs((int) this.partyState))
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    if (Utilities.Chance(this.GetStat(StatType.Dodge)))
      damageInfo.dodge = true;
    if (GameSave.Combat.GetNode("Combat4d"))
    {
      EnemyAI componentInParent = damageInfo.sender.GetComponentInParent<EnemyAI>();
      if ((bool) (UnityEngine.Object) componentInParent && !componentInParent.Equals((object) null) && damageInfo.canReflect)
      {
        float num = (float) (0.5 + 0.5 * (double) GameSave.Combat.GetNodeAmount("Combat4d"));
        componentInParent.ReceiveDamage(new DamageInfo()
        {
          damage = damageInfo.damage * num,
          damageType = DamageType.Player,
          crit = false,
          hitPoint = Vector3.one * 100000f,
          hitType = HitType.Normal,
          knockBack = 0.0f,
          sender = this.transform,
          canReflect = false
        });
      }
    }
    if (GameSave.Combat.GetNode("Combat5d"))
      this.AddDecayingMoveSpeedBuff(ref this.moveSpeedWhenHurtTween, this.moveSpeedWhenHurtFloatRef, BuffType.Adrenaline, "Adrenaline", (float) (1.1000000238418579 + 0.20000000298023224 * (double) GameSave.Combat.GetNodeAmount("Combat5d", 2)), 3f);
    UnityAction<DamageInfo> preReceiveDamage = this.onPreReceiveDamage;
    if (preReceiveDamage != null)
      preReceiveDamage(damageInfo);
    float damage = damageInfo.trueDamage ? damageInfo.damage : DamageCalculator.CalculateFinalDamage(damageInfo.damage, this.GetStat(StatType.Defense), this.GetStat(StatType.DamageReduction));
    this.Health -= damage;
    if ((double) this.HealthPercentage <= 0.800000011920929 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Armor"))
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Armor_Title, "Taking too much damage? Try crafting some <color=#39CCFF>Copper Armor</color> at an anvil!\n\nSolon's Smithery is also a great place to buy armor.", new List<(Transform, Vector3, Direction)>(), 5, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Armor", true)));
    this.rigidbody.velocity = (Vector2) ((this.transform.position - damageInfo.hitPoint).normalized * 5f * damageInfo.knockBack);
    this._movement.KnockBack(2f);
    if (damageInfo.dodge)
    {
      damageInfo.dodge = true;
      FloatingTextManager.Instance.SpawnFloatingDamageText(0, this.transform.position + Vector3.up * 2.3f, DamageType.Enemy, dodge: true);
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    }
    this.UnMount();
    FloatingTextManager.Instance.SpawnFloatingDamageText((int) damage, this.transform.position + Vector3.up * 3f, damageInfo.damageType, dodge: damageInfo.dodge);
    string animationParameter = (double) this.rigidbody.velocity.x > 0.0 ? "HurtWest" : "HurtEast";
    float num1 = 1f;
    if (GameSave.Combat.GetNode("Combat9d"))
      num1 += (float) (0.10000000149011612 + 0.10000000149011612 * (double) GameSave.Combat.GetNodeAmount("Combat9d"));
    this._hurtTimer.UpdateValue(0.7f * num1, true, (UnityAction) (() => this._eyesAnimator.SetBool(animationParameter, true)), (UnityAction) (() => this._eyesAnimator.SetBool(animationParameter, false)));
    Tween eyesHurtTween = this.eyesHurtTween;
    if (eyesHurtTween != null)
      eyesHurtTween.Kill();
    this.eyesHurtTween = DOVirtual.DelayedCall(0.4f, (TweenCallback) (() => this._eyesAnimator.SetBool(animationParameter, false)));
    this.FlashPlayerRed();
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.playerHurt, this.graphics.position, 0.38f);
    if ((double) this.Health <= 0.0)
      this.Die();
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  private void FlashPlayerRed()
  {
    foreach (Renderer componentsInChild in this._playerAnimationLayers.GetComponentsInChildren<Renderer>())
    {
      Renderer rend = componentsInChild;
      if ((UnityEngine.Object) rend.transform.parent == (UnityEngine.Object) this._playerAnimationLayers.transform && (UnityEngine.Object) rend.transform != (UnityEngine.Object) this._pickup.transform && (bool) (UnityEngine.Object) rend.sharedMaterial && rend.sharedMaterial.HasProperty("_Color"))
        DOVirtual.Float(0.0f, 1f, 0.15f, (TweenCallback<float>) (x =>
        {
          rend.sharedMaterial.SetColor("_Color", new Color(1f, (float) (int) (1.0 - (double) x * 0.6600000262260437), (float) (int) (1.0 - (double) x * 0.6600000262260437)));
          rend.GetComponent<MeshGenerator>().shader.SetColor("_Color", new Color(1f, (float) (1.0 - (double) x * 0.6600000262260437), (float) (1.0 - (double) x * 0.6600000262260437)));
        })).SetLoops<Tweener>(2, LoopType.Yoyo).SetUpdate<Tweener>(UpdateType.Late);
    }
  }

  private void ResetPlayerMaterial()
  {
    foreach (Renderer componentsInChild in this._playerAnimationLayers.GetComponentsInChildren<Renderer>())
    {
      if ((UnityEngine.Object) componentsInChild.transform.parent == (UnityEngine.Object) this._playerAnimationLayers.transform && (UnityEngine.Object) componentsInChild.transform != (UnityEngine.Object) this._pickup.transform && (bool) (UnityEngine.Object) componentsInChild.sharedMaterial && componentsInChild.sharedMaterial.HasProperty("_Color"))
      {
        componentsInChild.sharedMaterial.SetColor("_Color", new Color(1f, 1f, 1f));
        componentsInChild.GetComponent<MeshGenerator>().shader.SetColor("_Color", new Color(1f, 1f, 1f));
      }
    }
  }

  public void AddDecayingMoveSpeedBuff(
    ref Tween tween,
    FloatRef floatRef,
    BuffType buffType,
    string buffName,
    float moveSpeed,
    float duration)
  {
    Tween t = tween;
    if (t != null)
      t.Kill();
    this.moveSpeedMultipliers.Add(floatRef);
    BuffIcon buffIcon = SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(buffType);
    buffIcon.popup.text = buffName;
    buffIcon.popup.description = $"Increase movement speed by {((int) (((double) moveSpeed - 1.0) * 100.0)).ToString()}% decaying over time";
    tween = (Tween) DOVirtual.Float(moveSpeed, 1f, duration, (TweenCallback<float>) (x =>
    {
      floatRef.value = x;
      buffIcon.timer.fillAmount = Mathf.InverseLerp(moveSpeed, 1f, x);
    })).SetEase<Tweener>(Ease.Linear).OnComplete<Tweener>((TweenCallback) (() =>
    {
      this.moveSpeedMultipliers.Remove(floatRef);
      SingletonBehaviour<BuffIconManager>.Instance.RemoveBuffIcon(buffType);
    }));
  }

  public float GetMyStat(StatType stat)
  {
    if (!((UnityEngine.Object) Player.Instance == (UnityEngine.Object) this))
      return this.Stats.GetStat(stat);
    double stat1 = (double) this.Stats.GetStat(stat);
    float stat2 = this.FoodStats.GetStat(stat);
    float stat3 = this.PlayerInventory.GetStat(stat);
    float stat4 = this.RelationshipStats.GetStat(stat);
    float num1;
    float num2 = !SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.StatBonuses.TryGetValue(stat, out num1) ? 0.0f : num1;
    double num3 = (double) stat2;
    float currentAmount = (float) (stat1 + num3) + stat3 + stat4 + num2;
    if ((UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (UnityEngine.Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType == MapType.Mine)
      currentAmount += this.MiningStats.GetStat(stat);
    return currentAmount + this.skillStats.GetStat(stat, currentAmount);
  }

  public float GetStat(StatType stat)
  {
    return (UnityEngine.Object) Player.Instance == (UnityEngine.Object) this ? this.SavedStats.GetStat(stat) : this.Stats.GetStat(stat);
  }

  public float GetStatWithoutSkills(StatType stat)
  {
    float num;
    return (UnityEngine.Object) Player.Instance == (UnityEngine.Object) this ? (float) ((double) this.Stats.GetStat(stat) + (double) this.PlayerInventory.GetStat(stat) + (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.StatBonuses.TryGetValue(stat, out num) ? (double) num : 0.0)) : this.Stats.GetStat(stat);
  }

  public void ChangeMount(PlayerMount playerMount, int id)
  {
    if ((bool) (UnityEngine.Object) this.mount && (bool) (UnityEngine.Object) playerMount && this.mount.id == id)
      return;
    foreach (Component component in this.mountTransform)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    this.mount = (bool) (UnityEngine.Object) playerMount ? UnityEngine.Object.Instantiate<PlayerMount>(playerMount, this.mountTransform) : (PlayerMount) null;
    this.mount.id = id;
    this.mount?.SetPlayer(this);
  }

  public void SummonMount()
  {
    if (!(bool) (UnityEngine.Object) this.mount)
      return;
    this.mount.SummonMount();
    UnityAction<int> onChangeMount = this.onChangeMount;
    if (onChangeMount != null)
      onChangeMount(this.mount.id);
    Utilities.UnlockAcheivement(93);
  }

  public void UnMount()
  {
    this.mount?.UnMount();
    UnityAction<int> onChangeMount = this.onChangeMount;
    if (onChangeMount == null)
      return;
    onChangeMount(0);
  }

  public void Jump(float multiplier = 1f) => this.StartCoroutine(this.LateJumpRoutine(multiplier));

  private IEnumerator LateJumpRoutine(float multiplier = 1f)
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    Player player = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      // ISSUE: explicit non-virtual call
      player._movement.Jump(__nonvirtual (player.GetStat(StatType.Jump)) * multiplier);
      player.lastJumpHeight = player.graphics.position.z;
      player.Grounded = false;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void Die()
  {
    if (this.Dying)
      return;
    Cart.currentRoom = 0;
    Cart.rewardRoom = "";
    if (PlaySettingsManager.PlaySettings.allowDeath)
    {
      this.StartCoroutine(this.DeathRoutine());
    }
    else
    {
      this.Health = this.MaxHealth;
      this.partyState = (sbyte) 0;
    }
  }

  protected IEnumerator DeathRoutine()
  {
    Player player = this;
    player.AddPauseObject("death");
    player.UnMount();
    Utilities.UnlockAcheivement(44);
    player.Dying = true;
    player.Invincible = true;
    SingletonBehaviour<GameSave>.Instance.SetProgressFloatCharacter("DeathCount", SingletonBehaviour<GameSave>.Instance.GetProgressFloatCharacter("DeathCount") + 1f);
    player.overrideFacingDirection = true;
    player.facingDirection = Direction.South;
    for (int i = 0; i < 6; ++i)
    {
      float interval = (float) (0.10000000149011612 * (1.0 - (double) i / 20.0));
      yield return (object) new WaitForSeconds(interval);
      player.facingDirection = Direction.West;
      yield return (object) new WaitForSeconds(interval);
      player.facingDirection = Direction.North;
      yield return (object) new WaitForSeconds(interval);
      player.facingDirection = Direction.East;
      yield return (object) new WaitForSeconds(interval);
      player.facingDirection = Direction.South;
    }
    yield return (object) new WaitForSeconds(0.5f);
    if (Mathf.Abs((int) player.partyState) == 2)
    {
      player.partyState = (sbyte) 0;
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(141.2083f, 255.5013f), "Arena", new UnityAction(player.\u003CDeathRoutine\u003Eb__470_0), fadeType: SceneFadeType.Fade, fadeMultiplier: 2.5f);
    }
    if (CombatDungeon.CurrentFloor > 0)
    {
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(136.48f, 193.92f), "CombatDungeonEntrance", new UnityAction(player.\u003CDeathRoutine\u003Eb__470_1), fadeType: SceneFadeType.Fade, fadeMultiplier: 2.5f);
    }
    else if (SingletonBehaviour<DayCycle>.Instance.CurrentTownType == TownType.Withergate && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Apartment"))
    {
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(63.5f, 54.624f), "WithergatePlayerApartment", new UnityAction(player.\u003CDeathRoutine\u003Eb__470_2), fadeType: SceneFadeType.Fade, fadeMultiplier: 2.5f);
    }
    else if (SingletonBehaviour<DayCycle>.Instance.CurrentTownType == TownType.Nelvari && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NelvariFarm"))
    {
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(51.5f, 54.97755f), "NelvariPlayerHouse", new UnityAction(player.\u003CDeathRoutine\u003Eb__470_3), fadeType: SceneFadeType.Fade, fadeMultiplier: 2.5f);
    }
    else if (SingletonBehaviour<DayCycle>.Instance.CurrentTownType == TownType.GreatCity && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGCApartment"))
    {
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(398.9583f, 536.0945f), "GCMainDistrictPlayerApartment", new UnityAction(player.\u003CDeathRoutine\u003Eb__470_4), fadeType: SceneFadeType.Fade, fadeMultiplier: 2.5f);
    }
    else
    {
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(80.83334f, 65.58415f), "Hospital", new UnityAction(player.\u003CDeathRoutine\u003Eb__470_5), onLoad: (UnityAction) (() =>
      {
        UnityAction onDying = Player.onDying;
        if (onDying == null)
          return;
        onDying();
      }), fadeType: SceneFadeType.Fade, fadeMultiplier: 2.5f);
    }
  }

  private void AddDeathAndSubtractGold()
  {
    int num = Player.AddDeath();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FirstTimePassedOut"))
      return;
    if (num > 0)
      this.AddMoneyAndRegisterSource(-Mathf.Max(200, (int) (0.029999999329447746 * (double) GameSave.Coins)), 60101, 1, MoneySource.Exploration, showNotification: true);
    else
      this.AddMoneyAndRegisterSource(-200, 60101, 1, MoneySource.Exploration, showNotification: true);
  }

  private static int AddDeath()
  {
    int progressIntCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("TimesDied");
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("TimesDied", progressIntCharacter + 1);
    return progressIntCharacter;
  }

  public void SetUseItem(ushort item, int index, bool fromLocal = true)
  {
    foreach (Component component in this.UseItemTransform)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    this._useItem = (UseItem) null;
    if (item == (ushort) 0)
      return;
    Database.GetData<ItemData>((int) item, (Action<ItemData>) (itemData =>
    {
      UseItem useItem1 = itemData.useItem;
      if ((UnityEngine.Object) useItem1 != (UnityEngine.Object) null)
      {
        UseItem useItem2 = UnityEngine.Object.Instantiate<UseItem>(useItem1, this.UseItemTransform.position, useItem1.transform.rotation, this.UseItemTransform);
        useItem2.SetPlayer(this);
        useItem2.SetItemData(itemData);
        this._useItem = useItem2;
      }
      this.Item = (int) item;
      this.ItemIndex = index;
      this.ItemData = itemData;
      if (!fromLocal)
        return;
      UnityAction<ushort> onSetUseItem = this.onSetUseItem;
      if (onSetUseItem == null)
        return;
      onSetUseItem(item);
    }));
  }

  private void OnCompleted(AsyncOperationHandle obj, ItemData itemData)
  {
    if (obj.Status == AsyncOperationStatus.Succeeded)
    {
      GameObject result = obj.Result as GameObject;
      UseItem component = UnityEngine.Object.Instantiate<GameObject>(result, this.UseItemTransform.position, result.transform.rotation, this.UseItemTransform).GetComponent<UseItem>();
      component.SetPlayer(this);
      component.SetItemData(itemData);
      this._useItem = component;
    }
    this.loadingItem = false;
    Action onLoadedItem = this.onLoadedItem;
    if (onLoadedItem != null)
      onLoadedItem();
    this.onLoadedItem = (Action) null;
  }

  public void SetSpell(ushort item, int index, bool fromLocal = true)
  {
    Database.GetData<ItemData>((int) item, (Action<ItemData>) (itemData =>
    {
      if ((UnityEngine.Object) itemData == (UnityEngine.Object) null)
        return;
      switch (index)
      {
        case 2:
          foreach (Component component in this._spell2Transform)
            DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
          this.Spell2 = (SpellUseItem) null;
          if (item != (ushort) 0)
          {
            UseItem useItem1 = itemData.useItem;
            if ((UnityEngine.Object) useItem1 != (UnityEngine.Object) null && useItem1 is SpellUseItem)
            {
              UseItem useItem2 = UnityEngine.Object.Instantiate<UseItem>(useItem1, this._spell2Transform.position, useItem1.transform.rotation, this._spell2Transform);
              useItem2.SetPlayer(this);
              useItem2.SetItemData(itemData);
              this.Spell2 = (SpellUseItem) useItem2;
              this.Spell2.SpellSlot = (byte) 2;
            }
          }
          this.Spell2Item = (int) item;
          if (fromLocal)
          {
            SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Spell2", this.Spell2Item);
            UnityAction<ushort> onSetSpell2 = this.onSetSpell2;
            if (onSetSpell2 != null)
            {
              onSetSpell2(item);
              break;
            }
            break;
          }
          break;
        case 3:
          foreach (Component component in this._spell3Transform)
            DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
          this.Spell3 = (SpellUseItem) null;
          if (item != (ushort) 0)
          {
            UseItem useItem3 = itemData.useItem;
            if ((UnityEngine.Object) useItem3 != (UnityEngine.Object) null && useItem3 is SpellUseItem)
            {
              UseItem useItem4 = UnityEngine.Object.Instantiate<UseItem>(useItem3, this._spell3Transform.position, useItem3.transform.rotation, this._spell3Transform);
              useItem4.SetPlayer(this);
              useItem4.SetItemData(itemData);
              this.Spell3 = (SpellUseItem) useItem4;
              this.Spell3.SpellSlot = (byte) 3;
            }
          }
          this.Spell3Item = (int) item;
          if (fromLocal)
          {
            SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Spell3", this.Spell3Item);
            UnityAction<ushort> onSetSpell3 = this.onSetSpell3;
            if (onSetSpell3 != null)
            {
              onSetSpell3(item);
              break;
            }
            break;
          }
          break;
        case 4:
          foreach (Component component in this._spell4Transform)
            DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
          this.Spell4 = (SpellUseItem) null;
          if (item != (ushort) 0)
          {
            UseItem useItem5 = itemData.useItem;
            if ((UnityEngine.Object) useItem5 != (UnityEngine.Object) null && useItem5 is SpellUseItem)
            {
              UseItem useItem6 = UnityEngine.Object.Instantiate<UseItem>(useItem5, this._spell4Transform.position, useItem5.transform.rotation, this._spell4Transform);
              useItem6.SetPlayer(this);
              useItem6.SetItemData(itemData);
              this.Spell4 = (SpellUseItem) useItem6;
              this.Spell4.SpellSlot = (byte) 4;
            }
          }
          this.Spell4Item = (int) item;
          if (fromLocal)
          {
            SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Spell4", this.Spell4Item);
            UnityAction<ushort> onSetSpell4 = this.onSetSpell4;
            if (onSetSpell4 != null)
            {
              onSetSpell4(item);
              break;
            }
            break;
          }
          break;
        default:
          foreach (Component component in this._spell1Transform)
            DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
          this.Spell1 = (SpellUseItem) null;
          if (item != (ushort) 0)
          {
            UseItem useItem7 = itemData.useItem;
            if ((UnityEngine.Object) useItem7 != (UnityEngine.Object) null && useItem7 is SpellUseItem)
            {
              UseItem useItem8 = UnityEngine.Object.Instantiate<UseItem>(useItem7, this._spell1Transform.position, useItem7.transform.rotation, this._spell1Transform);
              useItem8.SetPlayer(this);
              useItem8.SetItemData(itemData);
              this.Spell1 = (SpellUseItem) useItem8;
              this.Spell1.SpellSlot = (byte) 1;
            }
          }
          this.Spell1Item = (int) item;
          if (fromLocal)
          {
            SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Spell1", this.Spell1Item);
            UnityAction<ushort> onSetSpell1 = this.onSetSpell1;
            if (onSetSpell1 != null)
            {
              onSetSpell1(item);
              break;
            }
            break;
          }
          break;
      }
      if (!fromLocal)
        return;
      this.PlayerInventory.RefreshSpellImages();
    }));
  }

  public void Heal(float health, bool spawnText = true, float overCapAmount = 1f)
  {
    if (Mathf.Approximately(health, 0.0f))
      return;
    this.Health += health;
    float maxHealth = this.MaxHealth;
    this.Health = Mathf.Clamp(this.Health, 0.0f, overCapAmount * maxHealth);
    this.overcappedHealth = Mathf.Max(0.0f, this.Health - maxHealth);
    if (!spawnText)
      return;
    FloatingTextManager.Instance.SpawnFloatingDamageText((int) health, this.transform.position + Vector3.up * 3f, DamageType.Heal);
  }

  public void UseMana(float mana)
  {
    if (Mathf.Approximately(mana, 0.0f))
      return;
    if (GameSave.Combat.GetNode("Combat6a"))
      mana *= (float) (1.0 - 0.039999999105930328 * (double) GameSave.Combat.GetNodeAmount("Combat6a"));
    this.Mana -= mana;
    this.Mana = Mathf.Clamp(this.Mana, 0.0f, this.GetStat(StatType.Mana));
    FloatingTextManager.Instance.SpawnFloatingManaUsageText(Mathf.RoundToInt(-mana), this.graphics.transform.position + new Vector3(0.25f, 3f));
    if ((double) this.Mana > 1.8999999761581421 || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Mana"))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Mana, ScriptLocalization.Tooltips_Mana_Text, new List<(Transform, Vector3, Direction)>(), 23, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Mana", true)));
  }

  public void AddMana(float mana, float overCapAmount = 1f)
  {
    if (Mathf.Approximately(mana, 0.0f))
      return;
    this.Mana += mana;
    float maxMana = this.MaxMana;
    this.Mana = Mathf.Clamp(this.Mana, 0.0f, overCapAmount * maxMana);
    this.overcappedMana = Mathf.Max(0.0f, this.Mana - maxMana);
    FloatingTextManager.Instance.SpawnFloatingManaUsageText((int) mana, this.transform.position + Vector3.up * 3f);
  }

  public void PausePlayerWithDialogue(
    string pauser,
    string dialogue,
    UnityAction onEnd = null,
    string pauserName = "")
  {
    this.AddPauseObject(pauser);
    DialogueController.Instance.SetDefaultBox(pauserName);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>() { dialogue };
    UnityAction onComplete = (UnityAction) (() =>
    {
      this.RemovePauseObject(pauser);
      UnityAction unityAction = onEnd;
      if (unityAction == null)
        return;
      unityAction();
    });
    instance.PushDialogue(dialogue1, onComplete, ignoreDialogueOnGoing: true);
  }

  public void AddPauseObject(string id)
  {
    this.rigidbody.velocity = Vector2.zero;
    this.targetVelocity = (Vector3) Vector2.zero;
    this._pauseObjects.Add(id);
  }

  public void RemovePauseObject(string id) => this._pauseObjects.Remove(id);

  public void UpdateAnimations()
  {
    this._armsAnimator.SetFloat("Speed", GameManager.SceneTransitioning && !Cutscene.Active || this.FreezeWalkAnimations ? 0.0f : this.input.magnitude * (this.IsOwner ? this.FinalMovementSpeed : 1f));
    this._bodyAnimator.SetFloat("Speed", GameManager.SceneTransitioning && !Cutscene.Active || this.FreezeWalkAnimations ? 0.0f : this.input.magnitude * (this.IsOwner ? this.FinalMovementSpeed : 1f));
    this._armsAnimator.SetFloat("WalkSpeed", Mathf.Clamp(this.FinalMovementSpeed / this.moveSpeed, 0.75f, 1.3f));
    this._bodyAnimator.SetFloat("WalkSpeed", Mathf.Clamp(this.FinalMovementSpeed / this.moveSpeed, 0.75f, 1.3f));
    this._armsAnimator.SetBool("Grounded", true);
    this._mouthAnimator.SetInteger("Animation", 0);
    this._armsAnimator.SetFloat("AttackSpeed", 1f);
    this._bodyAnimator.SetFloat("AttackSpeed", 1f);
    this._armsAnimator.SetInteger("Grip", 0);
    if (this.OverrideAnimation)
    {
      if (this.Animation.hideUseItem)
      {
        foreach (Component componentsInChild in this.UseItemTransform.GetComponentsInChildren<Component>())
        {
          if (componentsInChild is Renderer renderer)
            renderer.enabled = false;
          if (componentsInChild is MeshGenerator meshGenerator)
            meshGenerator.enabled = false;
        }
      }
      this.facingDirection = this.Animation.facingDirection;
      this._armsAnimator.SetInteger("Animation", (int) this.Animation.swing);
      this._bodyAnimator.SetInteger("Animation", 0);
      this._armsAnimator.SetInteger("Grip", (int) this.Animation.hold);
    }
    else
    {
      if (this.UseItem is WishBottle useItem5 && !useItem5.CompletedWish)
        this._armsAnimator.SetInteger("Animation", 5);
      else if (this.UseItem is Food useItem4)
      {
        if (useItem4.Eating)
        {
          this.facingDirection = Direction.South;
          this._bodyAnimator.SetFloat("Speed", 0.0f);
          this._bodyAnimator.SetInteger("Animation", 0);
          this.rigidbody.velocity = Vector2.zero;
          this._armsAnimator.SetFloat("Speed", 0.0f);
          this._bodyAnimator.SetFloat("Speed", 0.0f);
          this._armsAnimator.SetInteger("Animation", 4);
        }
        else
          this._armsAnimator.SetInteger("Animation", 5);
      }
      else if (this.UseItem is IAnimationItem useItem3)
      {
        this._armsAnimator.SetInteger("Animation", (int) useItem3.Hold);
        this._bodyAnimator.SetInteger("Animation", 0);
      }
      else if (this.UseItem is KickstarterFood useItem2 && (UnityEngine.Object) useItem2 != (UnityEngine.Object) null)
      {
        if (useItem2.Eating)
        {
          this.facingDirection = Direction.South;
          this._bodyAnimator.SetFloat("Speed", 0.0f);
          this._bodyAnimator.SetInteger("Animation", 0);
          this.rigidbody.velocity = Vector2.zero;
          this._armsAnimator.SetFloat("Speed", 0.0f);
          this._bodyAnimator.SetFloat("Speed", 0.0f);
          this._armsAnimator.SetInteger("Animation", 4);
        }
        else
          this._armsAnimator.SetInteger("Animation", 5);
      }
      else if (this.UseItem is Weapon useItem1)
      {
        if (useItem1.Attacking)
        {
          this._armsAnimator.SetInteger("Animation", (int) useItem1.SwingAnimation);
          switch (useItem1.SwingAnimation)
          {
            case SwingAnimation.None:
              this._bodyAnimator.SetInteger("Animation", 0);
              break;
            case SwingAnimation.HorizontalSlash:
              this._bodyAnimator.SetInteger("Animation", this.Grounded ? 1 : 0);
              this._bodyAnimator.SetFloat("Speed", 0.0f);
              break;
            case SwingAnimation.VerticalSlash:
              this._bodyAnimator.SetInteger("Animation", this.Grounded ? 1 : 0);
              this._bodyAnimator.SetFloat("Speed", 0.0f);
              break;
            case SwingAnimation.SpellCast:
              this._bodyAnimator.SetInteger("Animation", this.Grounded ? 1 : 0);
              this._bodyAnimator.SetFloat("Speed", 0.0f);
              break;
            case SwingAnimation.SpellCharge:
              this._bodyAnimator.SetInteger("Animation", 0);
              this._bodyAnimator.SetFloat("Speed", 0.0f);
              break;
            case SwingAnimation.Water:
              this._bodyAnimator.SetInteger("Animation", this.Grounded ? 3 : 0);
              this._bodyAnimator.SetFloat("Speed", 0.0f);
              break;
            case SwingAnimation.Pull:
              this._bodyAnimator.SetInteger("Animation", 0);
              this._bodyAnimator.SetFloat("Speed", 0.0f);
              break;
          }
          if (useItem1.WeaponHold == WeaponHold.NeutralGrip)
            this._armsAnimator.SetInteger("Animation", 1);
          this._armsAnimator.SetFloat("AttackSpeed", useItem1.AttackSpeed());
          this._bodyAnimator.SetFloat("AttackSpeed", useItem1.AttackSpeed());
        }
        else
        {
          this._armsAnimator.SetInteger("Grip", 0);
          this._armsAnimator.SetInteger("Animation", 0);
          this._bodyAnimator.SetInteger("Animation", 0);
        }
        this._armsAnimator.SetInteger("Grip", (int) useItem1.WeaponHold);
      }
      else
      {
        this._armsAnimator.SetInteger("Grip", 0);
        this._armsAnimator.SetInteger("Animation", 0);
        this._bodyAnimator.SetInteger("Animation", 0);
      }
      if (this._petting)
        this._armsAnimator.SetInteger("Animation", 9);
    }
    Direction chestDirection = this.GetChestDirection();
    this.SetAnimatorBool(this._armsAnimator, chestDirection);
    this.SetAnimatorBool(this._bodyAnimator, chestDirection);
    this.SetAnimatorBool(this._eyesAnimator, this.facingDirection);
    this.SetAnimatorBool(this._mouthAnimator, this.facingDirection);
    this._armsAnimator.SetBool("Grounded", this.FreezeJumpAnimation || this.Grounded);
    this._bodyAnimator.SetBool("Grounded", this.FreezeJumpAnimation || this.Grounded);
    if (this.Sleeping || this.Dying || this.EyesClosed)
    {
      this._eyesAnimator.SetInteger("Animation", 30);
    }
    else
    {
      if (this.emote == (byte) 2)
      {
        double magnitude = (double) this.rigidbody.velocity.magnitude;
      }
      this._eyesAnimator.SetInteger("Animation", (int) this.emote);
    }
    this._eyesAnimator.SetBool("Hurt", this.Hurt);
  }

  public Direction GetChestDirection()
  {
    Direction chestDirection = this.facingDirection;
    if (this.rotateChestDirection)
    {
      switch (chestDirection)
      {
        case Direction.North:
          chestDirection = Direction.West;
          break;
        case Direction.South:
          chestDirection = Direction.East;
          break;
        case Direction.East:
          chestDirection = Direction.North;
          break;
        case Direction.West:
          chestDirection = Direction.South;
          break;
      }
    }
    return chestDirection;
  }

  public void UpdateFacingDirection()
  {
    Vector2 input = this.input;
    if (!this.Pathing && PlayerInput.AllowArrowKeys && !Cutscene.Active)
      this.input += new Vector2((float) ((Input.GetKey(KeyCode.LeftArrow) ? -1 : 0) + (Input.GetKey(KeyCode.RightArrow) ? 1 : 0)), (float) ((Input.GetKey(KeyCode.UpArrow) ? 1 : 0) + (Input.GetKey(KeyCode.DownArrow) ? -1 : 0)));
    if (!this.overrideFacingDirection && (double) this.input.sqrMagnitude > 0.0099999997764825821 && (double) this.FinalMovementSpeed > 1.0 / 1000.0)
    {
      if (this.CanFaceNorthSouth)
      {
        if ((double) this.input.y > 0.01)
        {
          this.facingDirection = Direction.North;
          this.northSouthFacingDirection = Direction.North;
        }
        if ((double) this.input.y < -0.01)
        {
          this.facingDirection = Direction.South;
          this.northSouthFacingDirection = Direction.South;
        }
      }
      if ((double) Mathf.Abs(this.input.x) + 0.0099999997764825821 > (double) Mathf.Abs(this.input.y) / 1.4142135381698608)
      {
        if ((double) this.input.x > 0.0099999997764825821)
          this.facingDirection = Direction.East;
        if ((double) this.input.x < -0.0099999997764825821)
          this.facingDirection = Direction.West;
      }
    }
    if (!this.CanFaceNorthSouth && (this.facingDirection == Direction.South || this.facingDirection == Direction.North))
      this.facingDirection = Direction.East;
    this.input = input;
    if (!(bool) (UnityEngine.Object) this._interactCollider)
      return;
    this._interactCollider.size = this.Mounted ? new Vector2(1.25f, 2.25f) : new Vector2(1.25f, 1.65f);
    this._interactCollider.offset = this.Mounted ? new Vector2(0.0f, 0.75f) : new Vector2(0.0f, 0.425f);
  }

  public void Emote(byte emote)
  {
    Tween emoteTween = this._emoteTween;
    if (emoteTween != null)
      emoteTween.Kill();
    this.emote = emote;
    this._emoteTween = DOVirtual.DelayedCall(2f, (TweenCallback) (() => this.emote = (byte) 0));
  }

  public void EmoteSurprised(float yOffset = 0.0f)
  {
    DestroyUtilities.DestroyDebug((UnityEngine.Object) UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.aggroParticles, this.graphics.transform.position + new Vector3(0.0f, 1.69705641f + yOffset, -1.94705641f - yOffset), Quaternion.identity, this.graphics), SingletonBehaviour<Prefabs>.Instance.HeartAnimation.length);
  }

  public void CancelEmote()
  {
    Tween emoteTween = this._emoteTween;
    if (emoteTween != null)
      emoteTween.Kill();
    this.emote = (byte) 0;
  }

  public void Pet()
  {
    this.moveSpeedMultipliers.Remove(this.petFloatRef);
    this.moveSpeedMultipliers.Add(this.petFloatRef);
    Tween petTween = this._petTween;
    if (petTween != null)
      petTween.Kill();
    this._petting = true;
    this._petTween = DOVirtual.DelayedCall(0.9f, (TweenCallback) (() =>
    {
      this._petting = false;
      this.moveSpeedMultipliers.Remove(this.petFloatRef);
    }));
  }

  public void Pickup(int item, int amount = 1, bool rollForExtra = false)
  {
    this.moveSpeedMultipliers.Remove(this.pickupFloatRef);
    this.moveSpeedMultipliers.Add(this.pickupFloatRef);
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.pickupSound, 0.4f);
    Tween pickupTween = this._pickupTween;
    if (pickupTween != null)
      pickupTween.Kill();
    Database.GetData<ItemData>(item, (Action<ItemData>) (data =>
    {
      this._pickup.gameObject.SetActive(true);
      this._pickup.sprite = data.icon;
      switch (this.facingDirection)
      {
        case Direction.North:
          this._pickup.transform.localPosition = new Vector3(0.0f, 0.676f, -0.656f);
          goto case Direction.Any;
        case Direction.South:
          this._pickup.transform.localPosition = new Vector3(0.0f, 0.323f, -0.343f);
          goto case Direction.Any;
        case Direction.East:
          this._pickup.transform.localPosition = new Vector3(0.5f, 0.49f, -0.51f);
          goto case Direction.Any;
        case Direction.West:
          this._pickup.transform.localPosition = new Vector3(-0.5f, 0.49f, -0.51f);
          goto case Direction.Any;
        case Direction.Any:
          this.SetPlayerAnimation(new PlayerAnimation()
          {
            facingDirection = this.facingDirection,
            hideUseItem = true,
            hold = WeaponHold.NoGrip,
            swing = SwingAnimation.Push
          });
          this._pickupTween = DOVirtual.DelayedCall(0.13f, (TweenCallback) (() =>
          {
            this.SetPlayerAnimation(new PlayerAnimation()
            {
              facingDirection = this.facingDirection,
              hideUseItem = true,
              hold = WeaponHold.NoGrip,
              swing = SwingAnimation.SpellCharge
            });
            if (rollForExtra)
            {
              if (GameSave.Exploration.GetNode("Exploration1c") && Utilities.Chance((float) ((double) GameSave.Exploration.GetNodeAmount("Exploration1c") * 0.10000000149011612 + 0.10000000149011612)))
                ++amount;
              if (Utilities.Chance(this.GetStat(StatType.ExtraForageableChance)))
                ++amount;
            }
            this.Inventory.AddItem(data.GenerateItem(), amount, 0, true);
            this._pickup.transform.localPosition = new Vector3(0.0f, 1.24f, -1.26f);
            DOVirtual.DelayedCall(0.4f, (TweenCallback) (() =>
            {
              this.CancelPlayerAnimation();
              this.moveSpeedMultipliers.Remove(this.pickupFloatRef);
              this._pickup.gameObject.SetActive(false);
            })).SetUpdate<Tween>(false);
          })).SetUpdate<Tween>(false);
          break;
        default:
          this._pickup.transform.localPosition = new Vector3(-0.5f, 0.49f, -0.51f);
          goto case Direction.Any;
      }
    }));
    this.lastPickupTime = Time.time;
  }

  public void Infuse()
  {
    this.moveSpeedMultipliers.Remove(this.pickupFloatRef);
    this.moveSpeedMultipliers.Add(this.pickupFloatRef);
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.pickupSound);
    Tween pickupTween = this._pickupTween;
    if (pickupTween != null)
      pickupTween.Kill();
    this.SetPlayerAnimation(new PlayerAnimation()
    {
      facingDirection = this.facingDirection,
      hideUseItem = true,
      hold = WeaponHold.NoGrip,
      swing = SwingAnimation.SpellCharge
    });
    this._pickupTween = DOVirtual.DelayedCall(0.1f, (TweenCallback) (() =>
    {
      this.SetPlayerAnimation(new PlayerAnimation()
      {
        facingDirection = this.facingDirection,
        hideUseItem = true,
        hold = WeaponHold.NoGrip,
        swing = SwingAnimation.SpellCast
      });
      DOVirtual.DelayedCall(0.3f, (TweenCallback) (() =>
      {
        this.CancelPlayerAnimation();
        this.moveSpeedMultipliers.Remove(this.pickupFloatRef);
      }));
    }));
  }

  public void Pause() => this._paused = true;

  public void SetPosition(Vector3 position, bool resetPlayerCamera = true)
  {
    this.transform.position = position;
    this._currentDepth = SingletonBehaviour<GameManager>.Instance.Depth((Vector2) this.transform.position);
    this._movement.StopJump();
    this.OnLand = (UnityAction) null;
    this.Grounded = true;
    this.LastGroundedTime = Time.time;
    if ((UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (UnityEngine.Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.interior)
      this.UnMount();
    this.graphics.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, this._currentDepth);
    if (resetPlayerCamera)
    {
      this.InJumpZone = false;
      this.ResetPlayerCamera();
    }
    this.PlayerPet?.Initialize();
  }

  public void RequestSleep(
    Bed bed,
    bool isMarriageBed = false,
    MarriageOvernightCutscene marriageOvernightCutscene = null,
    bool isCutsceneComplete = false)
  {
    if (SingletonBehaviour<DayCycle>.Instance.Time.Hour >= 18 || SingletonBehaviour<DayCycle>.Instance.Time.Hour < 6)
    {
      if (!isMarriageBed)
      {
        DialogueController.Instance.SetDefaultBox();
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.SleepRequest
          },
          responses = new Dictionary<int, Response>()
          {
            {
              0,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.Yes),
                action = (UnityAction) (() => this.StartSleep(bed))
              }
            },
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.No),
                action = (UnityAction) (() =>
                {
                  DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
                  this.Sleeping = false;
                })
              }
            }
          }
        });
      }
      else if (!isCutsceneComplete)
      {
        DialogueController.Instance.SetDefaultBox();
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.SleepRequestSpouse
          },
          responses = new Dictionary<int, Response>()
          {
            {
              0,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.Yes),
                action = (UnityAction) (() => marriageOvernightCutscene.Begin())
              }
            },
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.No),
                action = (UnityAction) (() =>
                {
                  DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
                  this.Sleeping = false;
                })
              }
            }
          }
        });
      }
      else
        this.StartSleep(bed);
    }
    else
    {
      DialogueController.Instance.SetDefaultBox();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.TooEarlyToSleep
        }
      });
    }
    this._paused = true;
    this.OnUnpausePlayer += (UnityAction) (() =>
    {
      DialogueController.Instance.CancelDialogue();
      this.Sleeping = false;
    });
  }

  public void PassOut()
  {
    if (this.Sleeping)
      return;
    DialogueController.Instance.CancelDialogue(false);
    UIHandler.Instance?.CloseExternalUI();
    this._pauseObjects.Clear();
    this.AddPauseObject("passout");
    DialogueController.Instance.SetDefaultBox();
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.passOutSound);
    Cart.currentRoom = 0;
    Cart.rewardRoom = "";
    CombatDungeon.CurrentFloor = 0;
    Utilities.UnlockAcheivement(83);
    this.EndInteraction();
    try
    {
      UnityAction onPassOut = Player.onPassOut;
      if (onPassOut != null)
        onPassOut();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    this.partyState = (sbyte) 0;
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.YouPassedOut
    };
    UnityAction onComplete = (UnityAction) (() => this.PassOutSleep());
    instance.PushDialogue(dialogue, onComplete);
    this.passoutSleepTween = DOVirtual.DelayedCall(4f, (TweenCallback) (() => this.PassOutSleep()));
  }

  private void PassOutSleep()
  {
    this.PassedOut = true;
    Tween passoutSleepTween = this.passoutSleepTween;
    if (passoutSleepTween != null)
      passoutSleepTween.Kill();
    DialogueController.Instance.CancelDialogue();
    int progressIntCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("TimesPassedOut");
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("TimesPassedOut", progressIntCharacter + 1);
    if (SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType != MapType.House && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FirstTimePassedOut"))
    {
      if (progressIntCharacter > 0)
        this.AddMoneyAndRegisterSource(-Mathf.Max(300, (int) (0.05000000074505806 * (double) GameSave.Coins)), 60101, 1, MoneySource.Exploration, showNotification: true);
      else
        this.AddMoneyAndRegisterSource(-300, 60101, 1, MoneySource.Exploration, showNotification: true);
    }
    this.StartSleep((Bed) null);
  }

  public void SkipSleep()
  {
    SingletonBehaviour<GameSave>.Instance.SaveGame();
    SingletonBehaviour<GameSave>.Instance.WriteCharacterToFile();
    SingletonBehaviour<DayCycle>.Instance.GoToNextDay();
    SingletonBehaviour<WorldController>.Instance.UpdateCharacterOvernight();
    if (!GameManager.Multiplayer || GameManager.Host)
      SingletonBehaviour<WorldController>.Instance.UpdateWorldForOverNight();
    SingletonBehaviour<GameSave>.Instance.SaveGame();
    UnityAction onCompleteSleep = Player.onCompleteSleep;
    if (onCompleteSleep != null)
      onCompleteSleep();
    SingletonBehaviour<DayCycle>.Instance.TransitioningDays = false;
    this.AddMoneyOvernight();
    this.FinishSleeping();
  }

  private void AddMoneyOvernight()
  {
    this.AddMoneyAndRegisterSource(Mathf.RoundToInt(this.GetStat(StatType.MoneyPerDay)), 60101, 1, MoneySource.Exploration, false);
    this.AddTicketsAndRegisterSource(Mathf.RoundToInt(this.GetStat(StatType.TicketsPerDay)), 60100, 1, MoneySource.Exploration, false);
    this.AddOrbsAndRegisterSource(Mathf.RoundToInt(this.GetStat(StatType.OrbsPerDay)), 60100, 1, MoneySource.Exploration, false);
    if (GameManager.Owner && GameSave.Mining.GetNode("Mining10c"))
      this.AddMoneyAndRegisterSource((int) ((double) Mathf.Min((float) (GameSave.Mining.GetNodeAmount("Mining10c") * 400), (float) GameSave.Coins * 0.02f) * (1.0 + (double) GameSave.Mining.GetNodeAmount("Mining8c") * 0.10000000149011612)), 60101, 1, MoneySource.Exploration, false);
    if (GameManager.Owner && GameSave.Farming.GetNode("Farming5d"))
      this.AddMoneyAndRegisterSource(10 + (SingletonBehaviour<NPCManager>.Instance.animals.Count + SingletonBehaviour<NPCManager>.Instance.pets.Count) * GameSave.Farming.GetNodeAmount("Farming5d") * 10, 60101, 1, MoneySource.Exploration, false);
    if (GameSave.Exploration.GetNode("Exploration5d"))
    {
      int num = 0;
      foreach (KeyValuePair<string, float> relationship in SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships)
      {
        NPCAI npcai;
        if (SingletonBehaviour<NPCManager>.Instance._npcs.TryGetValue(relationship.Key, out npcai) && npcai.Romanceable)
          num += (int) ((double) relationship.Value / 5.0);
      }
      this.AddMoneyAndRegisterSource(Mathf.Min(500, num * (5 + GameSave.Exploration.GetNodeAmount("Exploration5d") * 5)), 60101, 1, MoneySource.Exploration, false);
    }
    if (!GameSave.Mining.GetNode("Mining7c"))
      return;
    HashSet<Decoration> decorationSet = new HashSet<Decoration>();
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
      decorationSet.Add(keyValuePair.Value);
    this.AddMoneyAndRegisterSource((int) ((double) (Mathf.Min(decorationSet.Count, 40 * GameSave.Mining.GetNodeAmount("Mining7c") - 20) * 4) * (1.0 + (double) GameSave.Mining.GetNodeAmount("Mining8c") * 0.10000000149011612)), 60101, 1, MoneySource.Exploration, false);
  }

  public void SetJumpZone(float jumpHeight)
  {
    this.lastJumpHeight = jumpHeight;
    this.jumpZoneHeight = jumpHeight;
  }

  public void SetJumpZoneSpot(Transform spot)
  {
    this.lastJumpPos = (Vector2) spot.transform.position;
  }

  public void AddEXP(ProfessionType profession, float amount)
  {
    if ((double) amount <= 0.0)
      return;
    float num = 0.0f;
    switch (profession)
    {
      case ProfessionType.Farming:
        num = this.GetStat(StatType.BonusFarmingEXP);
        break;
      case ProfessionType.Exploration:
        num = this.GetStat(StatType.BonusWoodcuttingEXP);
        break;
    }
    amount = (float) ((double) amount * (1.0 + (double) this.GetStat(StatType.BonusExperience)) * (1.0 + (double) num));
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddExp(profession, amount);
    UIHandler.Instance.endOfDayScreen.RegisterXP(profession, amount);
  }

  public void SetEXP(ProfessionType profession, float amount)
  {
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].experience = amount;
    this.RecalculateProfessionLevel(profession);
  }

  public int MaxLevel()
  {
    int num = 1;
    foreach (KeyValuePair<ProfessionType, Profession> profession in SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions)
    {
      int level = profession.Value.level;
      if (level > num)
        num = level;
    }
    return num;
  }

  public void AddMoney(int amount, bool playAudio = true, bool showNotification = false, bool spawnText = true)
  {
    if (amount == 0)
      return;
    if (amount > 0)
    {
      amount = (int) ((1.0 + (double) this.GetStat(StatType.GoldGain)) * (double) amount);
      SingletonBehaviour<GameSave>.Instance.AddProgressIntCharacter("GoldCollected", amount);
    }
    SingletonBehaviour<GameSave>.Instance.AddCoins(this.ID, amount, 1, 1, MoneySource.ShippingPortal, playAudio: playAudio);
    if (spawnText)
      FloatingTextManager.Instance.SpawnFloatingGoldText(amount, this.graphics.transform.position + new Vector3(0.0f, 3f, 0.0f));
    if (!showNotification)
      return;
    SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.Coins_Name, 60000, amount);
  }

  public void AddMoneyAndRegisterSource(
    int amount,
    int itemID,
    int itemAmount,
    MoneySource source,
    bool playAudio = true,
    bool showNotification = false)
  {
    if (amount == 0)
      return;
    if (amount > 0)
    {
      amount = (int) ((1.0 + (double) this.GetStat(StatType.GoldGain)) * (double) amount);
      SingletonBehaviour<GameSave>.Instance.AddProgressIntCharacter("GoldCollected", amount);
    }
    SingletonBehaviour<GameSave>.Instance.AddCoins(this.ID, amount, itemID, itemAmount, source, playAudio: playAudio);
    FloatingTextManager.Instance.SpawnFloatingGoldText(amount, this.graphics.transform.position + new Vector3(0.0f, 3f, 0.0f));
    if (amount > 0)
      UIHandler.Instance.endOfDayScreen.RegisterMoney(GoldType.Gold, amount, itemID, itemAmount, source);
    if (!showNotification)
      return;
    SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.Coins_Name, 60000, amount);
  }

  public void AddOrbs(int amount)
  {
    if (amount == 0)
      return;
    if (amount > 0)
    {
      amount = (int) ((1.0 + (double) this.GetStat(StatType.GoldGain)) * (double) amount);
      SingletonBehaviour<GameSave>.Instance.AddProgressIntCharacter("OrbsCollected", amount);
    }
    SingletonBehaviour<GameSave>.Instance.AddOrbs(this.ID, amount, 1, 1, MoneySource.ShippingPortal);
    FloatingTextManager.Instance.SpawnFloatingOrbsText(amount, this.graphics.transform.position + new Vector3(0.0f, 3f, 0.0f));
  }

  public void AddOrbsAndRegisterSource(
    int amount,
    int itemID,
    int itemAmount,
    MoneySource source,
    bool playAudio = true,
    bool showNotification = false)
  {
    if (amount == 0)
      return;
    if (amount > 0)
    {
      amount = (int) ((1.0 + (double) this.GetStat(StatType.GoldGain)) * (double) amount);
      SingletonBehaviour<GameSave>.Instance.AddProgressIntCharacter("OrbsCollected", amount);
    }
    SingletonBehaviour<GameSave>.Instance.AddOrbs(this.ID, amount, itemID, itemAmount, source, playAudio: playAudio);
    FloatingTextManager.Instance.SpawnFloatingOrbsText(amount, this.graphics.transform.position + new Vector3(0.0f, 3f, 0.0f));
    if (amount > 0)
      UIHandler.Instance.endOfDayScreen.RegisterMoney(GoldType.Orbs, amount, itemID, itemAmount, source);
    if (showNotification)
      SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.ManaOrbs_Name, 60001, amount);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ManaOrbs"))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.ManaOrbs_Name, ScriptLocalization.Tooltips_ManaOrbs_Text, new List<(Transform, Vector3, Direction)>(), 15, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ManaOrbs", true)));
  }

  public void AddTickets(int amount)
  {
    if (amount == 0)
      return;
    if (amount > 0)
    {
      amount = (int) ((1.0 + (double) this.GetStat(StatType.GoldGain)) * (double) amount);
      SingletonBehaviour<GameSave>.Instance.AddProgressIntCharacter("TicketsCollected", amount);
    }
    SingletonBehaviour<GameSave>.Instance.AddTickets(this.ID, amount, 1, 1, MoneySource.ShippingPortal);
    FloatingTextManager.Instance.SpawnFloatingTicketsText(amount, this.graphics.transform.position + new Vector3(0.0f, 3f, 0.0f));
  }

  public void AddTicketsAndRegisterSource(
    int amount,
    int itemID,
    int itemAmount,
    MoneySource source,
    bool playAudio = true,
    bool showNotification = false)
  {
    if (amount == 0)
      return;
    if (amount > 0)
    {
      amount = (int) ((1.0 + (double) this.GetStat(StatType.GoldGain)) * (double) amount);
      SingletonBehaviour<GameSave>.Instance.AddProgressIntCharacter("TicketsCollected", amount);
    }
    SingletonBehaviour<GameSave>.Instance.AddTickets(this.ID, amount, itemID, itemAmount, source, playAudio: playAudio);
    FloatingTextManager.Instance.SpawnFloatingTicketsText(amount, this.graphics.transform.position + new Vector3(0.0f, 3f, 0.0f));
    if (amount > 0)
      UIHandler.Instance.endOfDayScreen.RegisterMoney(GoldType.Tickets, amount, itemID, itemAmount, source);
    if (showNotification)
      SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.Tickets, 60002, amount);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Tickets"))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tickets, ScriptLocalization.Tooltips_Tickets_Text, new List<(Transform, Vector3, Direction)>(), 16 /*0x10*/, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Tickets", true)));
  }

  public void SetPlayerAnimation(PlayerAnimation animation)
  {
    this.OverrideAnimation = true;
    this.Animation = animation;
  }

  public void CancelPlayerAnimation()
  {
    this.OverrideAnimation = false;
    foreach (Component componentsInChild in this.UseItemTransform.GetComponentsInChildren<Component>())
    {
      if (componentsInChild is Renderer renderer)
        renderer.enabled = true;
      if (componentsInChild is MeshGenerator meshGenerator)
        meshGenerator.enabled = true;
    }
  }

  public void SetFullPath(List<PathDescription> path, float pathMoveSpeed, UnityAction onComplete = null)
  {
    if (this._fullPathRoutine != null)
      this.StopCoroutine(this._fullPathRoutine);
    this._fullPathRoutine = this.StartCoroutine(this.FullPathRoutine(path, pathMoveSpeed, onComplete));
  }

  public void CancelPath()
  {
    if (this._fullPathRoutine == null)
      return;
    this.StopCoroutine(this._fullPathRoutine);
  }

  public void ResetPlayerCamera()
  {
    this._playerCamera.transform.localPosition = new Vector3(0.0f, -50f, this._currentDepth - 51f);
    this._cameraPosition = this._playerCamera.transform.position;
    this.OverrideCameraZoomLevel = false;
    this.SetZoom((float) Settings.Zoom, true);
  }

  public void ResetPlayerCamera(Vector3 from, float duration = 2.5f)
  {
    this.ControlCameraXY = false;
    this._playerCamera.transform.position = from;
    Vector3 endValue = new Vector3(0.0f, -50f, this._currentDepth - 51f);
    if ((double) duration <= 1.0 / 1000.0)
    {
      this._playerCamera.transform.localPosition = endValue;
      this.ControlCameraXY = true;
      this._cameraPosition = this._playerCamera.transform.position;
    }
    else
      this._playerCamera.transform.DOLocalMove(endValue, duration).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
      {
        this.ControlCameraXY = true;
        this._cameraPosition = this._playerCamera.transform.position;
      }));
  }

  public void SetYVelocity(float velocity)
  {
    this.rigidbody.velocity = new Vector2(this.rigidbody.velocity.x, velocity);
  }

  public void AirSkip(int manaCost)
  {
    if (this.IsOwner)
    {
      this._movement.Jump(this.GetStat(StatType.Jump) * 0.75f);
      if ((double) this.input.magnitude < 0.10000000149011612)
      {
        switch (this.facingDirection)
        {
          case Direction.North:
            this.rigidbody.velocity = new Vector2(0.0f, 0.8f) * 14f * (float) (1.0 + (double) this.GetStat(StatType.Movespeed) / 3.0);
            break;
          case Direction.South:
            this.rigidbody.velocity = new Vector2(0.0f, -0.8f) * 14f * (float) (1.0 + (double) this.GetStat(StatType.Movespeed) / 3.0);
            break;
          case Direction.East:
            this.rigidbody.velocity = new Vector2(0.8f, 0.0f) * 14f * (float) (1.0 + (double) this.GetStat(StatType.Movespeed) / 3.0);
            break;
          case Direction.West:
            this.rigidbody.velocity = new Vector2(-0.8f, 0.0f) * 14f * (float) (1.0 + (double) this.GetStat(StatType.Movespeed) / 3.0);
            break;
        }
      }
      else
        this.rigidbody.velocity = this.input.normalized * 14f * (float) (1.0 + (double) this.GetStat(StatType.Movespeed) / 3.0);
      this.targetVelocity = (Vector3) this.rigidbody.velocity;
      DOVirtual.Float(2f, 10f, 0.65f, (TweenCallback<float>) (value => this._airborneSmoothFactor = value)).SetEase<Tweener>(Ease.InQuad);
      if (!Utilities.Chance(this.GetStat(StatType.FreeAirSkipChance)))
        this.UseMana((float) manaCost);
      ++this.AirSkipsUsed;
      SingletonBehaviour<GameSave>.Instance.AddProgressIntCharacter("TimesAirSkipped", 1);
      UnityAction onAirSkip = Player.onAirSkip;
      if (onAirSkip != null)
        onAirSkip();
    }
    if (!(bool) (UnityEngine.Object) ParticleManager.Instance || !(bool) (UnityEngine.Object) AudioManager.Instance)
      return;
    GameObject gameObject = ParticleManager.Instance.InstantiateAnimation(this._flashJumpParticle, this.graphics.position + new Vector3(0.0f, 0.65f, -0.65f));
    gameObject.transform.rotation = Utilities.RotationFromDirection(this.facingDirection);
    gameObject.transform.localScale = Utilities.ScaleFromDirection(this.facingDirection);
    AudioManager.Instance.PlayOneShot(this._flashJump, this.graphics.position, 0.2f, 0.0f);
  }

  private void LevelUp(ProfessionType professionType, int level)
  {
    ParticleManager.Instance.InstantiateAnimation(this._levelUpParticle, this.graphics.position + new Vector3(0.0f, -0.25f, 0.0f), this.graphics.transform);
    AudioManager.Instance.PlayOneShot(this.levelUpSound, this.graphics.transform.position, 0.4f);
  }

  private void SetAnimatorBool(Animator animator, Direction direction)
  {
    animator.SetBool("North", direction == Direction.North);
    animator.SetBool("South", direction == Direction.South);
    animator.SetBool("East", direction == Direction.East);
    animator.SetBool("West", direction == Direction.West);
  }

  private IEnumerator PauseCoroutine(float duration)
  {
    this.AddPauseObject("pause");
    yield return (object) new WaitForSeconds(duration);
    this.RemovePauseObject("pause");
  }

  private void StartSleep(Bed bed)
  {
    Debug.Log((object) "Sleeping!");
    this.CompleteOvernight = false;
    this.LeftBed = false;
    this.Sleeping = true;
    this.facingDirection = Direction.South;
    if (!(bool) (UnityEngine.Object) bed)
      return;
    this.transform.position = bed.SleepingSpot;
  }

  private void CheckIfAllPlayersSleeping()
  {
    if (GameManager.Multiplayer)
    {
      foreach (NetworkGamePlayer networkGamePlayer in NetworkLobbyManager.Instance.GamePlayers.Values)
      {
        if (!networkGamePlayer.sleeping)
          return;
      }
      this.Sleep();
    }
    else
      this.Sleep();
  }

  private void Sleep()
  {
    this.Sleeping = true;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Overnight", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("OvernightRoutine", false);
    Debug.Log((object) "Sleeping now!");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Slept", true);
    SingletonBehaviour<DayCycle>.Instance.MiddleOfNight = true;
    CutsceneProgressManager.HandleCutsceneProgress();
    this.Sleeping = true;
    UnityAction onStartSleep = this.OnStartSleep;
    if (onStartSleep != null)
      onStartSleep();
    PlayerInput.DisableInput("sleep");
    this.CompleteOvernight = false;
    SingletonBehaviour<DayCycle>.Instance.TransitioningDays = true;
    UIHandler.Instance.OnCompleteOvernight += new UnityAction(this.CompleteSleep);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, 100f, (UnityAction) (() =>
    {
      SingletonBehaviour<GameSave>.Instance.SaveGame();
      SingletonBehaviour<GameSave>.Instance.WriteCharacterToFile();
      SingletonBehaviour<GameSave>.Instance.WriteCharacterRollingBackupToFile();
      Shader.SetGlobalFloat("_GlobalLightIntensity", 1f);
      if (this.PassedOut)
      {
        if (SingletonBehaviour<DayCycle>.Instance.CurrentTownType == TownType.Withergate && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Apartment"))
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(63.5f, 54.624f), "WithergatePlayerApartment", (UnityAction) (() => this.Overnight()), fadeType: SceneFadeType.None);
        else if (SingletonBehaviour<DayCycle>.Instance.CurrentTownType == TownType.Nelvari && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NelvariFarm"))
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(51.5f, 54.97755f), "NelvariPlayerHouse", (UnityAction) (() => this.Overnight()), fadeType: SceneFadeType.None);
        else if (SingletonBehaviour<DayCycle>.Instance.CurrentTownType == TownType.GreatCity && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGCApartment"))
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(398.9583f, 536.0945f), "GCMainDistrictPlayerApartment", (UnityAction) (() => this.Overnight()), fadeType: SceneFadeType.None);
        else
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(80.83334f, 65.58415f), "Hospital", (UnityAction) (() => this.Overnight()), fadeType: SceneFadeType.None);
      }
      else if (!(bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings || SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType != MapType.House)
      {
        if (SingletonBehaviour<DayCycle>.Instance.CurrentTownType == TownType.Withergate)
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(63.5f, 54.624f), "WithergatePlayerApartment", (UnityAction) (() => this.Overnight()), fadeType: SceneFadeType.None);
        else if (SingletonBehaviour<DayCycle>.Instance.CurrentTownType == TownType.Nelvari)
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(51.5f, 54.97755f), "NelvariPlayerHouse", (UnityAction) (() => this.Overnight()), fadeType: SceneFadeType.None);
        else if (SingletonBehaviour<DayCycle>.Instance.CurrentTownType == TownType.GreatCity && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGCApartment"))
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(398.9583f, 536.0945f), "GCMainDistrictPlayerApartment", (UnityAction) (() => this.Overnight()), fadeType: SceneFadeType.None);
        else
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(48f, 68f), "Tier1House0", (UnityAction) (() => this.Overnight()), fadeType: SceneFadeType.None);
      }
      else
        this.Overnight();
    }));
  }

  private void CompleteSleep()
  {
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 100f, (UnityAction) (() => this.StartCoroutine(this.CompleteOvernightRoutine())));
    SingletonBehaviour<DayCycle>.Instance.TransitioningDays = false;
    SingletonBehaviour<DayCycle>.Instance.DayEnding = false;
    SingletonBehaviour<DayCycle>.Instance.MiddleOfNight = false;
  }

  private IEnumerator CompleteOvernightRoutine()
  {
    yield return (object) null;
    UnityAction onCompleteSleep = Player.onCompleteSleep;
    if (onCompleteSleep != null)
      onCompleteSleep();
    yield return (object) SingletonBehaviour<ScenePortalManager>.Instance.InitializeScene();
  }

  private void Overnight() => this.StartCoroutine(this.OvernightRoutine());

  private IEnumerator OvernightRoutine()
  {
    bool host = !GameManager.Multiplayer || GameManager.Host;
    SingletonBehaviour<DayCycle>.Instance.GoToNextDay();
    SingletonBehaviour<WorldController>.Instance.UpdateCharacterOvernight();
    if (host)
    {
      SingletonBehaviour<WorldController>.Instance.UpdateWorldForOverNight();
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Overnight", true);
    }
    this.AddMoneyOvernight();
    this.AddHealthAndManaOvernight();
    UnityAction beginOvernightScreen = this.OnBeginOvernightScreen;
    if (beginOvernightScreen != null)
      beginOvernightScreen();
    if (GameManager.Multiplayer)
      yield return (object) new WaitForSeconds(3f);
    yield return (object) this.overnightQueue.ProcessCoroutines();
    if (host)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(nameof (OvernightRoutine), true);
    yield return (object) new WaitForSeconds(2.5f);
    AsyncOperation unloadResources = Resources.UnloadUnusedAssets();
    while (unloadResources != null && !unloadResources.isDone)
      yield return (object) null;
    UIHandler.Instance.ShowOvernightUI();
    UnityAction onSleeping = this.OnSleeping;
    if (onSleeping != null)
      onSleeping();
  }

  public void FinishSleeping()
  {
    Debug.Log((object) "Finish sleeping");
    this.Sleeping = false;
    this.PassedOut = false;
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCQuestsAndCycles(true);
    AudioManager.Instance.PlayAudio(this.wakeUpSound, 0.8f, 1f);
    PlayerInput.EnableInput("sleep");
    this.RemovePauseObject("passout");
    if (this.IsOwner && GameSave.Exploration.GetNode("Exploration9d"))
    {
      float num = 0.0f;
      foreach (KeyValuePair<string, float> relationship in SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships)
      {
        num += relationship.Value;
        if ((double) num >= 50.0)
          break;
      }
      if ((double) num >= 50.0)
        this.Inventory.AddItem(18013, GameSave.Exploration.GetNodeAmount("Exploration9d"), true);
    }
    if (this.IsOwner && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Saving"))
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Saving_Title, ScriptLocalization.Tooltips_Saving_Text, new List<(Transform, Vector3, Direction)>(), 24, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Saving", true)));
    int amount = Mathf.RoundToInt(this.GetStat(StatType.CommunityTokenPerDay));
    if (amount <= 0)
      return;
    this.Inventory.AddItem(18013, amount, true);
  }

  private void CalculateProfessionLevels()
  {
    foreach (ProfessionType profession in (ProfessionType[]) Enum.GetValues(typeof (ProfessionType)))
      this.RecalculateProfessionLevel(profession);
  }

  private void RecalculateProfessionLevel(ProfessionType profession)
  {
    if (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions.ContainsKey(profession))
      return;
    int levelFromExp = Profession.GetLevelFromExp(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].experience);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].level = levelFromExp;
    Skills.SetLevelProgress(profession, levelFromExp);
  }

  private IEnumerator FullPathRoutine(
    List<PathDescription> path,
    float pathMoveSpeed,
    UnityAction onComplete)
  {
    Player player = this;
    if (path.Count > 0)
    {
      player.Pathing = true;
      bool destinationReached = false;
      player.SetTarget(path[0].location, pathMoveSpeed);
      if (path[0].teleport)
        player.transform.position = (Vector3) path[0].location;
      player.OnDestinationReached += (UnityAction) (() => destinationReached = true);
      if (path.Count > 1)
      {
        for (int i = 0; i < path.Count - 1; ++i)
        {
          while (!destinationReached)
            yield return (object) null;
          int num = i;
          player.SetTarget(path[num + 1].location, pathMoveSpeed);
          if (path[num + 1].teleport)
            player.transform.position = (Vector3) path[num + 1].location;
          if (num == path.Count - 2)
            player.OnDestinationReached += (UnityAction) (() =>
            {
              this.Pathing = false;
              UnityAction unityAction = onComplete;
              if (unityAction == null)
                return;
              unityAction();
            });
          destinationReached = false;
          player.OnDestinationReached += (UnityAction) (() => destinationReached = true);
        }
      }
      else
        player.OnDestinationReached += (UnityAction) (() =>
        {
          this.Pathing = false;
          UnityAction unityAction = onComplete;
          if (unityAction == null)
            return;
          unityAction();
        });
    }
  }

  public void StopPath()
  {
    this.Pathing = false;
    if (this._fullPathRoutine == null)
      return;
    this.StopCoroutine(this._fullPathRoutine);
  }

  private void Path()
  {
    Vector2 vector2 = this._pathingLocation - new Vector2(this.transform.position.x, this.transform.position.y);
    if ((double) vector2.sqrMagnitude > 0.032999999821186066)
    {
      this.targetVelocity = (Vector3) (vector2.normalized * this._pathMoveSpeed);
      this.rigidbody.velocity = (Vector2) this.targetVelocity;
      this.input = this.rigidbody.velocity;
    }
    else
    {
      this.transform.position = new Vector3(this._pathingLocation.x, this._pathingLocation.y, this.transform.position.z);
      this.rigidbody.velocity = Vector2.zero;
      this.targetVelocity = (Vector3) Vector2.zero;
      this.input = this.rigidbody.velocity;
      UnityAction destinationReached = this.OnDestinationReached;
      if (destinationReached != null)
        destinationReached();
      this.OnDestinationReached = (UnityAction) null;
    }
  }

  public void SetTarget(Vector2 targetLocation, float pathMoveSpeed)
  {
    this._pathMoveSpeed = pathMoveSpeed;
    this._pathingLocation = targetLocation;
    Vector2 vector2 = this._pathingLocation - new Vector2(this.transform.position.x, this.transform.position.y);
    if ((double) vector2.sqrMagnitude <= 1.0 / 1000.0)
      return;
    this.targetVelocity = (Vector3) (vector2.normalized * this._pathMoveSpeed);
  }

  public void Hit(float time, DamageInfo damageInfo, IDamageReceiver damageReceiver)
  {
    this.LastHitTime = time;
    if (!this.InCombat)
    {
      this.FirstHitWhileOutOfCombat = time;
      this.InCombat = true;
    }
    UnityAction<DamageInfo, IDamageReceiver> onHit = this.onHit;
    if (onHit == null)
      return;
    onHit(damageInfo, damageReceiver);
  }

  public void PreHit(DamageInfo damageInfo, IDamageReceiver damageReceiver)
  {
    UnityAction<DamageInfo, IDamageReceiver> onPreHit = this.onPreHit;
    if (onPreHit == null)
      return;
    onPreHit(damageInfo, damageReceiver);
  }

  public void Hit(float time)
  {
    this.LastHitTime = time;
    if (this.InCombat)
      return;
    this.FirstHitWhileOutOfCombat = time;
    this.InCombat = true;
  }

  private void CheckForInCombat()
  {
    if (this.InCombat && (double) this.TimeSinceLastHit > 7.0)
    {
      if (this.sentInCombatEvent)
      {
        UnityAction onExitCombat = Player.OnExitCombat;
        if (onExitCombat != null)
          onExitCombat();
      }
      this.sentInCombatEvent = false;
      this.InCombat = false;
    }
    if (this.sentInCombatEvent || !this.InCombat || (double) this.FirstHitWhileOutOfCombat + 4.0 >= (double) Time.time || (double) this.TimeSinceLastHit >= 1.0)
      return;
    this.sentInCombatEvent = true;
    UnityAction onEnterCombat = Player.OnEnterCombat;
    if (onEnterCombat == null)
      return;
    onEnterCombat();
  }

  public void ShowGraphics()
  {
    this.graphics.Find("Layers").gameObject.SetActive(true);
    if (!((UnityEngine.Object) this.PlayerPet != (UnityEngine.Object) null))
      return;
    this.PlayerPet.gameObject.SetActive(true);
  }

  public void HideGraphics()
  {
    this.graphics.Find("Layers").gameObject.SetActive(false);
    if (!((UnityEngine.Object) this.PlayerPet != (UnityEngine.Object) null))
      return;
    this.PlayerPet.gameObject.SetActive(false);
  }

  public void ShowPetGraphics()
  {
    if (!((UnityEngine.Object) this.PlayerPet != (UnityEngine.Object) null))
      return;
    this.PlayerPet.gameObject.SetActive(true);
  }

  public void HidePetGraphics()
  {
    if (!((UnityEngine.Object) this.PlayerPet != (UnityEngine.Object) null))
      return;
    this.PlayerPet.gameObject.SetActive(false);
  }

  public void SetZoom(float zoomLevel, bool immediate = false)
  {
    float num = 22.5f / zoomLevel;
    this.SettingsCameraZoomLevel = num;
    if (!immediate || this.OverrideCameraZoomLevel)
      return;
    Tween zoomTween = this.zoomTween;
    if (zoomTween != null)
      zoomTween.Kill();
    this._playerCamera.orthographicSize = num;
  }

  public void SetPet(Wish.Pet pet)
  {
    this.PlayerPet = pet;
    if (!this.IsOwner)
      return;
    if ((UnityEngine.Object) pet != (UnityEngine.Object) null)
    {
      if (GameSave.Farming.GetNode("Farming7d"))
      {
        Player.petBuff.entity = (Entity) this;
        float expAmount = 2f * (float) GameSave.Farming.GetNodeAmount("Farming7d");
        Player.petBuff.onHourChange = (UnityAction<int, int>) ((hour, minute) =>
        {
          if (minute != 0)
            return;
          this.AddEXP(ProfessionType.Exploration, expAmount);
        });
        int num = GameSave.Farming.GetNodeAmount("Farming7d");
        switch (num)
        {
          case 1:
            num = 1;
            break;
          case 2:
            num = 3;
            break;
          case 3:
            num = 5;
            break;
        }
        Player.petBuff.buffDescription = $"Receive <color=#B7FFA3>{expAmount.ToString()} {ProfessionType.Exploration.ToString()} experience</color> every hour and grants a <color=#B7FFA3>bonus movement speed of {num.ToString()}</color>.";
        this.ReceiveBuff(BuffType.PetParade, (Buff) Player.petBuff);
      }
    }
    else
      this.FinishBuff(BuffType.PetParade);
    UnityAction<PetItem> onSetPet = this.onSetPet;
    if (onSetPet != null)
    {
      PetItem petItem;
      if (!(bool) (UnityEngine.Object) pet)
        petItem = new PetItem() { id = -1 };
      else
        petItem = pet.petItem;
      onSetPet(petItem);
    }
    Debug.Log((object) ("On Set Pet " + ((bool) (UnityEngine.Object) pet ? pet.petItem.id : -1).ToString()));
  }

  public void DisplayChatBubble(string text) => this.chatBubbleStack.SendNotification(text);

  public void SendChatMessage(string characterName, string message)
  {
    QuantumConsole.Instance.LogPlayerText($"<color=#3969ff>{characterName}:</color> " + message);
  }

  public void SendChatMessage(string message) => QuantumConsole.Instance.LogPlayerText(message);

  public void SendMail(MailAsset mail, bool forceRepeatSend = false)
  {
    if ((UnityEngine.Object) mail == (UnityEngine.Object) null || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Mail.ContainsKey(mail.name) || !forceRepeatSend && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(mail.name))
      return;
    List<ItemAmount> items = (List<ItemAmount>) null;
    if (mail.items2 != null && mail.items2.Count > 0)
    {
      items = new List<ItemAmount>();
      foreach (SerializedItemDataAmount serializedItemDataAmount in mail.items2)
      {
        SerializedItemDataAmount mailItem = serializedItemDataAmount;
        if (mailItem != null)
          Database.GetData<ItemData>(mailItem.id, (Action<ItemData>) (data => items.Add(new ItemAmount()
          {
            amount = mailItem.amount,
            item = data.GenerateItem()
          })));
      }
    }
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Mail[mail.name] = new MailData()
    {
      items = (IList<ItemAmount>) items
    };
  }

  public void CancelOutOfEverythingAndPrepareForCutscene()
  {
    DialogueController.Instance.CancelDialogue(false);
  }

  public void Initialize()
  {
    if (!this.IsOwner || !((UnityEngine.Object) Player.Instance == (UnityEngine.Object) this))
      return;
    this.ResetPlayerCamera();
    this.Inventory.RemoveAll(1250);
    this.Inventory.RemoveAll(1259);
    if (this.Sleeping)
      return;
    this.LeftBed = true;
  }

  public int Order => 1;

  public Vector3 HitPosition => this.transform.position;

  public void ReceiveBuff(BuffType buffType, Buff buff)
  {
    if (this._buffs.ContainsKey(buffType))
      this._buffs[buffType].FinishBuff();
    this._buffs[buffType] = buff;
    buff.StartBuff();
  }

  public void FinishBuff(BuffType buffType)
  {
    if (!this._buffs.ContainsKey(buffType))
      return;
    this._buffs[buffType].FinishBuff();
    this._buffs.Remove(buffType);
  }

  public void JumpRopeJump(float jumpMultiplier)
  {
    this._movement.Jump(jumpMultiplier);
    SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(9);
    UnityAction onJump = this.OnJump;
    if (onJump != null)
      onJump();
    this.lastJumpHeight = this.graphics.position.z;
    this.Grounded = false;
  }

  public void SaveCurrentPosition()
  {
    this.currentScene = ScenePortalManager.ActiveSceneName;
    this.currentPosition = (Vector2) this.transform.position;
    Debug.Log((object) $"Save Player Position: {this.currentScene} {this.currentPosition.ToString()}");
  }

  public string CheckAmariType()
  {
    if ((UnityEngine.Object) this._playerAnimationLayers.tail.sprite == (UnityEngine.Object) null)
      return "Cat";
    if (this._playerAnimationLayers.tail.sprite.name.Contains("Fish") || this._playerAnimationLayers.tail.sprite.name.Contains("fish") || this._playerAnimationLayers.tail.sprite.name.Contains("merfolk"))
    {
      Debug.Log((object) "Player is fish");
      return "Aquatic";
    }
    if (this._playerAnimationLayers.tail.sprite.name.Contains("Cat") || this._playerAnimationLayers.tail.sprite.name.Contains("cat"))
    {
      Debug.Log((object) "Player is cat");
      return "Cat";
    }
    if (this._playerAnimationLayers.tail.sprite.name.Contains("Dog") || this._playerAnimationLayers.tail.sprite.name.Contains("dog"))
    {
      Debug.Log((object) "Player is dog");
      return "Dog";
    }
    if (this._playerAnimationLayers.tail.sprite.name.Contains("Bird") || this._playerAnimationLayers.tail.sprite.name.Contains("bird"))
    {
      Debug.Log((object) "Player is bird");
      return "Bird";
    }
    if (!this._playerAnimationLayers.tail.sprite.name.Contains("Lizard") && !this._playerAnimationLayers.tail.sprite.name.Contains("lizard"))
      return (string) null;
    Debug.Log((object) "Player is lizard");
    return "Lizard";
  }

  public string CheckElementalType()
  {
    if (this._playerAnimationLayers.head.sprite.name.Contains("Head_Elemental") || this._playerAnimationLayers.head.sprite.name.Contains("head_elemental"))
    {
      Debug.Log((object) "Player is fire");
      return "Fire";
    }
    if (!this._playerAnimationLayers.head.sprite.name.Contains("Head18") && !this._playerAnimationLayers.head.sprite.name.Contains("head18"))
      return (string) null;
    Debug.Log((object) "Player is water");
    return "Water";
  }

  public string CheckSkinTone()
  {
    if (this._playerAnimationLayers.head.sprite.name.Contains("Head01") || this._playerAnimationLayers.head.sprite.name.Contains("head01") || this._playerAnimationLayers.head.sprite.name.Contains("Head02") || this._playerAnimationLayers.head.sprite.name.Contains("head02") || this._playerAnimationLayers.head.sprite.name.Contains("Head3") || this._playerAnimationLayers.head.sprite.name.Contains("head3") || this._playerAnimationLayers.head.sprite.name.Contains("Head4") || this._playerAnimationLayers.head.sprite.name.Contains("head4"))
    {
      Debug.Log((object) "Player skin tone is light");
      return "Light";
    }
    if (this._playerAnimationLayers.head.sprite.name.Contains("Head5") || this._playerAnimationLayers.head.sprite.name.Contains("head5") || this._playerAnimationLayers.head.sprite.name.Contains("Head6") || this._playerAnimationLayers.head.sprite.name.Contains("head6") || this._playerAnimationLayers.head.sprite.name.Contains("Head7") || this._playerAnimationLayers.head.sprite.name.Contains("head7"))
    {
      Debug.Log((object) "Player skin tone is medium light");
      return "Medium Light";
    }
    if (this._playerAnimationLayers.head.sprite.name.Contains("Head8") || this._playerAnimationLayers.head.sprite.name.Contains("head8") || this._playerAnimationLayers.head.sprite.name.Contains("Head9") || this._playerAnimationLayers.head.sprite.name.Contains("head9") || this._playerAnimationLayers.head.sprite.name.Contains("Head10") || this._playerAnimationLayers.head.sprite.name.Contains("head10"))
    {
      Debug.Log((object) "Player skin tone is medium dark");
      return "Medium Dark";
    }
    if (!this._playerAnimationLayers.head.sprite.name.Contains("Head11") && !this._playerAnimationLayers.head.sprite.name.Contains("head11") && !this._playerAnimationLayers.head.sprite.name.Contains("Head12") && !this._playerAnimationLayers.head.sprite.name.Contains("head12"))
      return (string) null;
    Debug.Log((object) "Player skin tone is dark");
    return "Dark";
  }

  private void UpdateAudio()
  {
    this._footstepsTimer -= Time.deltaTime;
    if ((double) this._footstepsTimer > 0.0 || !this.Grounded || this.Mounted || this.FreezeWalkAnimations || (double) this.rigidbody.velocity.sqrMagnitude <= 0.019999999552965164)
      return;
    AudioManager.Instance.PlayAudio(this.GetFootstepsAudio(), this._footstepsVol);
    this._footstepsTimer = (float) (0.32499998807907104 / ((double) this.FinalMovementSpeed / (double) this.moveSpeed) * (GameSave.CurrentCharacter.race == (byte) 3 ? 1.7999999523162842 : 1.0));
  }

  private AudioClip GetFootstepsAudio()
  {
    this._footstepsVol = 0.3f;
    if (GameSave.CurrentCharacter.race == (byte) 3)
      return this._nagaFootstep;
    switch (SingletonBehaviour<TileManager>.Instance.GetTileInfo(this.Position))
    {
      case TileInfo.Wood:
      case TileInfo.WoodenPlank:
      case TileInfo.OakPlank:
      case TileInfo.DiagonalDarkOak:
      case TileInfo.OvergrownWoodenSlat:
      case TileInfo.SimpleWoven:
      case TileInfo.WoodenSteppingStone:
      case TileInfo.MismatchedWooden:
        this._footstepsVol = 0.4f;
        return this._woodFootsteps;
      case TileInfo.Stone:
      case TileInfo.Workshop:
      case TileInfo.Brick:
      case TileInfo.WhiteStone:
      case TileInfo.Patterned:
      case TileInfo.OceanBrick:
      case TileInfo.Brinestones:
      case TileInfo.Rainbow:
      case TileInfo.SeashellCheckered:
      case TileInfo.TeddyBear:
      case TileInfo.GoldenMoon:
      case TileInfo.PurpleMoon:
      case TileInfo.SpookyFloor:
      case TileInfo.CherryAndStrawberry:
      case TileInfo.BlueSkull:
      case TileInfo.BlackSkull:
      case TileInfo.OvergrownPinkBrick:
      case TileInfo.PinkBrick:
      case TileInfo.MottledBrownStone:
      case TileInfo.MottledPinkStone:
      case TileInfo.BrownTiledFloor:
      case TileInfo.SimpleStones:
      case TileInfo.LightFloralStone:
      case TileInfo.ChiseledFloralStone:
      case TileInfo.GrassyStoney:
      case TileInfo.RoundedStone:
      case TileInfo.DarkFloralStone:
      case TileInfo.SteppingStone:
      case TileInfo.RoseStone:
      case TileInfo.HeartCheckered:
      case TileInfo.StitchedSpookyFloor:
      case TileInfo.OrangeGilded:
      case TileInfo.SteelPlate:
        return this._stoneFootsteps;
      case TileInfo.SandFloor:
      case TileInfo.BeachSand:
        return this._dirtFootsteps;
      case TileInfo.GrassyFlower:
        return this._grassFootsteps;
      default:
        switch (SingletonBehaviour<TileManager>.Instance.GetFootstepType(this.Position))
        {
          case FootstepType.Grass:
            SceneSettings sceneSettings;
            return SingletonBehaviour<DayCycle>.Instance.Season == Season.Winter && SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings) && sceneSettings.hasSnow ? this._snowFootsteps : this._grassFootsteps;
          case FootstepType.Stone:
            return this._stoneFootsteps;
          case FootstepType.Wood:
            this._footstepsVol = 0.4f;
            return this._woodFootsteps;
          default:
            return this._dirtFootsteps;
        }
    }
  }

  static Player()
  {
    HourlyBuff hourlyBuff = new HourlyBuff();
    hourlyBuff.entity = (Entity) Player.Instance;
    hourlyBuff.duration = 6000000f;
    hourlyBuff.buffType = BuffType.PetParade;
    hourlyBuff.buffName = "Promenade";
    hourlyBuff.buffDescription = "Gives exp over time";
    Player.petBuff = hourlyBuff;
  }
}
