// Decompiled with JetBrains decompiler
// Type: Wish.NPCAI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using PSS;
using Sirenix.Utilities;
using SunHaven.DataSystems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NPCAI : EnemyAI, IInteractable
{
  [Header("NPC Settings")]
  [SerializeField]
  protected string _npcName;
  [SerializeField]
  protected string _overrideNPCName;
  [SerializeField]
  protected string npcNameKey;
  [SerializeField]
  public string title;
  [SerializeField]
  public string titleKey;
  [SerializeField]
  protected bool _romanceable;
  [SerializeField]
  protected bool _shopKeeper;
  [SerializeField]
  public GameObject ui;
  [SerializeField]
  public bool canInteract = true;
  [SerializeField]
  public Vector2 interactionOffset = Vector2.zero;
  [HideInInspector]
  public bool temporary;
  [SerializeField]
  public bool canIntroduce = true;
  [SerializeField]
  public string questLocation = "";
  [SerializeField]
  private NPCWalkCycle walkCycle;
  [SerializeField]
  private bool hasSeasonalWalkCycles;
  [SerializeField]
  private List<NPCWalkCycle> seasonalWalkCycle;
  [SerializeField]
  private NPCGiftTable giftTable;
  public ProgressBasedAnimations progressAnimator;
  [SerializeField]
  private bool hasSeasonalSprites;
  [SerializeField]
  private NPCAnimatorLoader seasonAnimatorLoader;
  [SerializeField]
  private EnableDisableEvents enableDisableEvents;
  [SerializeField]
  private bool isBSDSluggedNPC;
  [SerializeField]
  private bool isSluggedDuringGNQ;
  [Header("Dialogue Settings")]
  [SerializeField]
  protected Sprite npcImage;
  [SerializeField]
  public Vector2 _bustOffset;
  [SerializeField]
  protected List<DialogueSelection> _oneLiners;
  [SerializeField]
  protected List<DialogueCycle> _dialogueCycles;
  [SerializeField]
  protected List<DialogueCycle> _datingCycles;
  [SerializeField]
  protected List<DialogueCycle> _platonicCycles;
  [SerializeField]
  protected List<DialogueCycle> _marriedCycles;
  [SerializeField]
  protected List<QuestAsset> _quests;
  public DialogueDataType _currentCycle;
  protected DialogueDataType _currentQuest;
  protected NPCQuestIcons questIcons;
  protected string _currentDialogueKey = "00";
  protected string _currentDialogueChunk = "00";
  public bool _talking;
  public bool _walkingTalk;
  [HideInInspector]
  public bool watchingPlayer;
  protected Tween watchPlayerTween;
  public DialogueTree dialogueTree;
  public LocalizedDialogueTree localizedDialogueTree;
  protected Direction previousFacingDirection;
  public UnityAction onQuestStart;
  protected bool startedQuest;
  public bool gaveGiftForDay;
  protected bool hasCycle;
  protected float timeSpentWatchingPlayer;
  protected FloatRef moveSpeedIncreaseToCatchUpToWalkPath = new FloatRef()
  {
    value = 2.1f
  };
  protected int currentScene;
  public bool overrideText;
  public DialogueNode dialogueOverride;
  protected bool uiOpen;
  private int randomID;
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("NPCAI.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("NPCAI.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("NPCAI.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("NPCAI.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("NPCAI.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("NPCAI.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("NPCAI.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("NPCAI.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("NPCAI.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("NPCAI.Step10");
  private static readonly ProfilerMarker s_Step11PerfMarker = new ProfilerMarker("NPCAI.Step11");
  private static readonly ProfilerMarker s_Step12PerfMarker = new ProfilerMarker("NPCAI.Step12");
  public UnityAction onInteract;
  public UnityAction onEndTalking;
  private Coroutine shopRoutine;

  [SerializeField]
  protected List<DialogueCycle> DialogueCycles
  {
    get
    {
      if (this.Romanceable)
      {
        if (this.IsMarriedToPlayer() && this._marriedCycles != null && this._marriedCycles.Count > 0)
          return this._marriedCycles;
        if (this.IsDatingPlayer() && this._dialogueCycles != null && this._dialogueCycles.Count > 0 && DialogueSelector.FinishedDialogue(this._dialogueCycles.Last<DialogueCycle>()) && this._datingCycles != null && this._datingCycles.Count > 0)
          return this._datingCycles;
        if (!this.IsDatingPlayer() && this._dialogueCycles != null && this._dialogueCycles.Count > 0 && DialogueSelector.FinishedDialogue(this._dialogueCycles.Last<DialogueCycle>()) && this._platonicCycles != null && this._platonicCycles.Count > 0)
          return this._platonicCycles;
      }
      return this._dialogueCycles;
    }
  }

  public Sprite Bust => (Sprite) null;

  public Sprite NPCImage => this.npcImage;

  public string OriginalName => this._npcName;

  public string NPCName => $"{this.LocalizedActualNPCName}+{this._npcName}";

  public string ActualNPCName
  {
    get => !this._overrideNPCName.IsNullOrWhitespace() ? this._overrideNPCName : this._npcName;
  }

  public string LocalizedActualNPCName
  {
    get => LocalizeText.TranslateText(this.npcNameKey, this.ActualNPCName);
  }

  public string LocalizedTitle => LocalizeText.TranslateText(this.titleKey, this.title);

  public NPCPath NPCPath { get; private set; }

  public bool InstantiatedNPC { get; set; }

  public bool CanTurnInQuests { get; set; } = true;

  public bool LoadAnimatorToStart { get; set; } = true;

  public bool Romanceable => this._romanceable;

  public bool ShopKeeper => this._shopKeeper;

  public bool IsBrinestoneDeepNPC => this.isBSDSluggedNPC;

  public string QuestToTurnIn => this.localizedDialogueTree.questToTurnIn;

  protected bool InActiveScene => this.currentScene == (int) ScenePortalManager.ActiveSceneIndex;

  protected string currentQuest => this.localizedDialogueTree.CurrentQuest;

  protected override void Awake()
  {
    base.Awake();
    this.questIcons = this.GetComponentInChildren<NPCQuestIcons>();
    this.questIcons?.NoQuest();
    this.localizedDialogueTree = new LocalizedDialogueTree()
    {
      QuestIcons = this.questIcons,
      npc = this
    };
    this.localizedDialogueTree.OnEnd += (UnityAction) (() =>
    {
      if (this.uiOpen)
        return;
      this.EndInteract(0);
    });
    this.localizedDialogueTree.TextFunction += new UnityAction<DialogueBlock>(this.HandleTextFunction);
    if ((bool) (UnityEngine.Object) Player.Instance)
    {
      this.GenerateQuestAndCycle();
      this.GetDialogueTree();
    }
    else
      Player.OnPlayerInitializedAsOwner += (UnityAction) (() =>
      {
        this.GenerateQuestAndCycle();
        this.GetDialogueTree();
      });
    this.SetDefaultHearts();
    this.giftTable?.SetupNPCGiftTable();
    if ((bool) (UnityEngine.Object) this.enableDisableEvents)
    {
      this.enableDisableEvents.OnEnableEvent += new UnityAction(this.LoadSeasonAnimators);
      this.enableDisableEvents.OnDisableEvent += new UnityAction(this.UnloadAnimators);
    }
    this.randomID = UnityEngine.Random.Range(0, 5);
  }

  private void Start()
  {
    if (!this.LoadAnimatorToStart)
      return;
    this.LoadSeasonAnimators();
  }

  protected override void FixedUpdateOLD()
  {
    base.FixedUpdateOLD();
    if (!(bool) (UnityEngine.Object) this.questIcons)
      return;
    int num = string.IsNullOrEmpty(this.currentQuest) ? 1 : 0;
    bool flag = false;
    if (num == 0)
      flag = Player.Instance.QuestList.HasQuest(this.currentQuest);
    if ((num | (flag ? 1 : 0)) != 0)
    {
      if (!string.IsNullOrEmpty(this.localizedDialogueTree.questToTurnIn))
        this.questIcons.QuestComplete();
      else
        this.questIcons.NoQuest();
    }
    else
      this.questIcons.QuestReady();
  }

  private void Update()
  {
    this.FixedUpdateOLD();
    if (!this.InstantiatedNPC)
      return;
    if (this.watchingPlayer && this._aiState == AIState.Pathing)
      this.timeSpentWatchingPlayer += Time.deltaTime;
    else
      this.timeSpentWatchingPlayer -= Time.deltaTime / 2f;
    this.timeSpentWatchingPlayer = Mathf.Max(0.0f, this.timeSpentWatchingPlayer);
    if ((double) this.timeSpentWatchingPlayer > 0.0)
      this._moveSpeedMultiplier = 1.5f;
    else
      this._moveSpeedMultiplier = 1f;
  }

  private void LateUpdate()
  {
    if (!(bool) (UnityEngine.Object) this._renderer)
      return;
    this._renderer.enabled = (UnityEngine.Object) this.animator.runtimeAnimatorController != (UnityEngine.Object) null;
  }

  protected virtual void OnEnable()
  {
    DOVirtual.DelayedCall(0.25f, (TweenCallback) (() => this.GetSeasonalControllers()));
    UIHandler.OnInventoryClosed += new UnityAction(this.CloseUI);
  }

  protected virtual void OnDisable()
  {
    UIHandler.OnInventoryClosed -= new UnityAction(this.CloseUI);
  }

  public virtual void Interact(int interactType)
  {
    if (interactType != 0 || DialogueController.Instance.DialogueOnGoing && !this._talking)
      return;
    if (!this.overrideText)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedTo" + this.OriginalName, true);
    if (!this._talking)
    {
      DialogueController.Instance.ResetDialogue();
      this.localizedDialogueTree.readyToTurnInQuest = true;
      if ((UnityEngine.Object) this._currentCycle == (UnityEngine.Object) null)
        this.GenerateCycle();
      if (this.hasCycle && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this._currentCycle.name))
        this.GenerateCycle();
      this.GetDialogueTree();
      if (!this.watchingPlayer)
        this.previousFacingDirection = this.FacingDirection;
    }
    Tween watchPlayerTween = this.watchPlayerTween;
    if (watchPlayerTween != null)
      watchPlayerTween.Kill();
    this.watchingPlayer = true;
    this._talking = true;
    bool isMarriageBust = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MarriedTo" + this.OriginalName) && ScenePortalManager.ActiveSceneName.Equals("EventCenter");
    bool isSwimsuitBust = ScenePortalManager.ActiveSceneName.Equals("SummerBBQ");
    bool isHalloweenBust = ScenePortalManager.ActiveSceneName.Equals("Halloween");
    bool isWitherballBust = ScenePortalManager.ActiveSceneName.Equals("WithergateBall");
    DialogueController.Instance.SetDialogueBustVisualsOptimized(this._bustOffset, this.NPCName, isMarriageBust: isMarriageBust, isSwimsuitBust: isSwimsuitBust, isHalloweenBust: isHalloweenBust, isWitherballBust: isWitherballBust);
    DialogueController.Instance.ConsiderDatingButton(this, (UnityAction) (() =>
    {
      if (this.uiOpen)
        return;
      this.EndInteract(0);
    }));
    if (this.overrideText)
      DialogueController.Instance.PushDialogue(this.dialogueOverride);
    else
      this.localizedDialogueTree.Talk(this._currentDialogueKey, false);
    Player.Instance.Pause();
    UnityAction onInteract = this.onInteract;
    if (onInteract == null)
      return;
    onInteract();
  }

  public void EndInteract(int interactType)
  {
    if (this._talking && !this._walkingTalk)
      DialogueController.Instance.CancelDialogue(onComplete: (UnityAction) (() =>
      {
        if (this.startedQuest)
        {
          UnityAction onQuestStart = this.onQuestStart;
          if (onQuestStart != null)
            onQuestStart();
          this.onQuestStart = (UnityAction) null;
        }
        this.startedQuest = false;
      }));
    this._talking = false;
    this.CloseUI();
    if (this.watchingPlayer)
      this.watchPlayerTween = DOVirtual.DelayedCall(1.5f, (TweenCallback) (() =>
      {
        this.FacingDirection = this.previousFacingDirection;
        this.watchingPlayer = false;
        UnityAction onEndTalking = this.onEndTalking;
        if (onEndTalking != null)
          onEndTalking();
        this.onEndTalking = (UnityAction) null;
      }));
    Player.Instance.RemovePauseObject("gifting");
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public Transform Transform => this.transform;

  private Vector3 CalculateInteractionPoint()
  {
    return this.interactionOffset != Vector2.zero ? this.graphics.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f) : this.graphics.position + new Vector3(0.5f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f);
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.CalculateInteractionPoint(),
        interactionText = new List<string>()
        {
          this.OriginalName != "Kid" ? this.LocalizedActualNPCName : SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("PlayerKidName")
        },
        canInteract = this.canInteract && this.Graphics.gameObject.activeInHierarchy
      };
    }
  }

  public override DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    return new DamageHit()
    {
      damageTaken = 0.0f,
      hit = false
    };
  }

  public void GetDialogueTree()
  {
    if (this.DialogueCycles == null || (UnityEngine.Object) this._currentCycle == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this._currentQuest == (UnityEngine.Object) null)
      this.localizedDialogueTree.ParseTextAsset(this._currentCycle);
    else
      this.localizedDialogueTree.ParseTextAsset(this._currentQuest);
  }

  public virtual void HandleTextFunction(DialogueBlock dialogueBlock)
  {
    if (dialogueBlock.optionEmotion != EmoteType.None)
      DialogueController.Instance.Emote(dialogueBlock.optionEmotion);
    if ((double) dialogueBlock.optionHearts != 0.0)
      this.AddRelationship(dialogueBlock.optionHearts);
    if ((UnityEngine.Object) dialogueBlock.optionQuest != (UnityEngine.Object) null)
    {
      QuestAsset quest = SingletonBehaviour<QuestManager>.Instance.GetQuest(dialogueBlock.optionQuest.name);
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(dialogueBlock.optionQuest.name) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(dialogueBlock.optionQuest.name) && quest.repeatable)
      {
        Player.Instance.QuestList.StartQuest(quest);
        this.startedQuest = true;
        this._currentQuest = (DialogueDataType) null;
        this.localizedDialogueTree.readyToTurnInQuest = false;
      }
    }
    if (!string.IsNullOrEmpty(dialogueBlock.teleport))
    {
      switch (dialogueBlock.teleport)
      {
        case "Sewer":
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(134.5833f, 129.813f), "Sewer");
          break;
        case "Apartments":
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(129f, 124.5f), "ApartmentSewer");
          break;
        case "ViperBoss":
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(176.0885f, 138.5681f), "ViperBoss");
          break;
        default:
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(170.125f, 120.9742f), "Leftoffarm");
          break;
      }
    }
    if (string.IsNullOrEmpty(dialogueBlock.optionItem))
      return;
    int id = Database.GetID(dialogueBlock.optionItem.ToLower());
    Player.Instance.PlayerInventory.AddItem(id, dialogueBlock.optionItemAmt, true);
  }

  public void OpenShopUI()
  {
    this.DelayOneFrame((Action) (() =>
    {
      DialogueController.Instance.CancelDialogue(showActionBar: false);
      this.OpenUI();
    }));
  }

  public void AddRelationship(float increase, float romanceBonus = 0.0f, bool showUI = true)
  {
    if ((double) increase == 0.0)
      return;
    if ((double) increase > 0.0)
      increase += Wish.Utilities.Chance(romanceBonus + Player.Instance.GetStat(StatType.RomanceBonus) / 5f) ? 1f : 0.0f;
    if (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(this.OriginalName))
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName] = 0.0f;
    else
      this.SetDefaultHearts();
    increase = !this.IsMarriedToPlayer() ? (!this.IsDatingPlayer() ? Mathf.Min(increase, 50f - SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName]) : Mathf.Min(increase, 75f - SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName])) : Mathf.Min(increase, 100f - SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName]);
    float relationship = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName];
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName] += increase;
    if ((double) increase > 0.0)
    {
      if (showUI)
      {
        SingletonBehaviour<RelationshipHUD>.Instance.AddRelationshipLevel((int) relationship, (int) increase);
        this.Emote(true, 0.0f);
      }
    }
    else if ((double) increase < 0.0)
      SingletonBehaviour<RelationshipHUD>.Instance.SubtractRelationshipLevel((int) relationship, (int) Mathf.Abs(increase));
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(ScriptLocalization.Tooltips_Hearts_Title) && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NewTrainIntroCutscene"))
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Hearts_Title, ScriptLocalization.Tooltips_Hearts_Text, new List<(Transform, Vector3, Direction)>(), 17, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(ScriptLocalization.Tooltips_Hearts_Title, true)));
    Player.Instance?.GetRelationshipStats();
  }

  private void SetDefaultHearts()
  {
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<GameSave>.Instance || !SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(this.OriginalName))
      return;
    if (this.IsMarriedToPlayer())
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName] = Mathf.Min(100f, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName]);
    else if (this.IsDatingPlayer())
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName] = Mathf.Min(75f, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName]);
    else
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName] = Mathf.Min(50f, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.OriginalName]);
  }

  public override void Emote(bool heart, float yOffset = 0.0f)
  {
    base.Emote(heart, yOffset);
    this.SetAnimationStateFromTester(2);
  }

  public void SantaGift(Item item)
  {
    Database.GetData<ItemData>(item.ID(), (Action<ItemData>) (itemData =>
    {
      Debug.Log((object) ("Gift Value: " + itemData.hearts.ToString()));
      if ((bool) (UnityEngine.Object) this.giftTable)
      {
        switch (this.giftTable.GetGiftIncrease(itemData.id, itemData.hearts))
        {
          case -1:
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SecretSantaGaveGoodGift", false);
            break;
          case 3:
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SecretSantaGaveGoodGift", true);
            break;
          case 4:
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SecretSantaGaveGoodGift", true);
            break;
          default:
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SecretSantaGaveGoodGift", false);
            break;
        }
      }
      else
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SecretSantaGaveGoodGift", false);
    }));
  }

  public float GetSpeed() => this._rigidBody.velocity.magnitude;

  public void Gift(Item item)
  {
    if (item.ID() == 6107 || item.ID() == 502 || this.OriginalName.Equals("Wesley") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley"))
      return;
    Database.GetData<ItemData>(item.ID(), (Action<ItemData>) (itemData =>
    {
      int num1 = 0;
      float romanceBonus = 0.0f;
      int num2 = 0;
      if (SingletonBehaviour<DayCycle>.Instance.Season == this.giftTable.birthMonth && DayCycle.MonthDay == this.giftTable.birthDay)
        num2 = 3;
      int num3 = itemData.hearts;
      if ((bool) (UnityEngine.Object) this.giftTable)
      {
        num3 = this.giftTable.GetGiftIncrease(itemData.id, itemData.hearts);
        switch (num3)
        {
          case -1:
            DialogueController.Instance.Emote("Angry");
            break;
          case 3:
            DialogueController.Instance.Emote("Happy");
            break;
          case 4:
            DialogueController.Instance.Emote("Love");
            break;
          default:
            DialogueController.Instance.Emote("Happy");
            break;
        }
      }
      else
        DialogueController.Instance.Emote("Happy");
      if (item.ID() == 3044 && this.OriginalName.Equals("Wornhardt"))
        Wish.Utilities.UnlockAcheivement(132);
      this.AddRelationship((float) (num3 + num1 + num2), romanceBonus);
      this.gaveGiftForDay = true;
      NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(this.OriginalName);
      if ((bool) (UnityEngine.Object) realNpc)
        realNpc.gaveGiftForDay = true;
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GaveGift" + this.OriginalName, true);
      if (!GameSave.Exploration.GetNode("Exploration4d"))
        return;
      if (num3 >= 3)
        --num3;
      int a = Mathf.Clamp(num3, 0, 3);
      Player.Instance.Inventory.AddItem(18013, Mathf.Min(a, GameSave.Exploration.GetNodeAmount("Exploration4d")), true);
    }));
  }

  public string GiftResponse(ItemData item, out bool response)
  {
    if (!this.OriginalName.Equals("Kid"))
    {
      if (item.id == 6107)
        return this.HandleWeddingRing(out response);
      if (item.id == 502)
        return this.HandleLoveLetter(out response);
      if (item.id == 503)
        return this.HandleMemoryLossPotion(out response);
    }
    bool flag = this.CheckRejectGift();
    int num = 1;
    if ((bool) (UnityEngine.Object) this.giftTable && !flag)
    {
      num = this.giftTable.GetGiftIncrease(item.id, item.hearts);
      if (num == 0)
        num = item.hearts;
    }
    response = true;
    if (flag)
    {
      Player.Instance.Inventory.AddItem(item.id, 1, 0, false);
      if (this.OriginalName.Equals("Wesley"))
        return this.FormatGiftText(ScriptLocalization.RNPC_Wesley_RejectGift_R1, item);
      if (this.OriginalName.Equals("Karish"))
        return this.FormatGiftText(ScriptLocalization.RNPC_Karish_RejectGift_R1, item);
    }
    if (SingletonBehaviour<DayCycle>.Instance.Season == this.giftTable.birthMonth && DayCycle.MonthDay == this.giftTable.birthDay)
    {
      switch (num)
      {
        case -1:
          return this.FormatGiftText(LocalizeText.TranslateText(this.giftTable.birthdayGiftResponses[0].keyResponse, this.giftTable.birthdayGiftResponses[0].response), item);
        case 3:
          return this.FormatGiftText(LocalizeText.TranslateText(this.giftTable.birthdayGiftResponses[2].keyResponse, this.giftTable.birthdayGiftResponses[2].response), item);
        case 4:
          return this.FormatGiftText(LocalizeText.TranslateText(this.giftTable.birthdayGiftResponses[3].keyResponse, this.giftTable.birthdayGiftResponses[3].response), item);
        default:
          return this.FormatGiftText(LocalizeText.TranslateText(this.giftTable.birthdayGiftResponses[1].keyResponse, this.giftTable.birthdayGiftResponses[1].response), item);
      }
    }
    else
    {
      if (this.giftTable.uniqueGifts2 != null)
      {
        for (int index = 0; index < this.giftTable.uniqueGifts2.Count; ++index)
        {
          if (this.giftTable.uniqueGifts2[index].item.id == item.id)
            return this.FormatGiftText(LocalizeText.TranslateText(this.giftTable.uniqueGifts2[index].keyResponse, this.giftTable.uniqueGifts2[index].response), item);
        }
      }
      switch (num)
      {
        case -1:
          return this.GetGiftResponse(item, (bool) (UnityEngine.Object) this.giftTable ? (IReadOnlyList<GiftResponses>) this.giftTable.dislikeGiftResponses : (IReadOnlyList<GiftResponses>) null, ScriptLocalization.IHateThisItem);
        case 3:
          return this.GetGiftResponse(item, (bool) (UnityEngine.Object) this.giftTable ? (IReadOnlyList<GiftResponses>) this.giftTable.likeGiftResponses : (IReadOnlyList<GiftResponses>) null, ScriptLocalization.ILikeThisItem);
        case 4:
          return this.GetGiftResponse(item, (bool) (UnityEngine.Object) this.giftTable ? (IReadOnlyList<GiftResponses>) this.giftTable.loveGiftResponses : (IReadOnlyList<GiftResponses>) null, ScriptLocalization.ILoveThisItem);
        default:
          return this.GetGiftResponse(item, (bool) (UnityEngine.Object) this.giftTable ? (IReadOnlyList<GiftResponses>) this.giftTable.goodGiftResponses : (IReadOnlyList<GiftResponses>) null, ScriptLocalization.ThisItemIsOkay);
      }
    }
  }

  private string GetGiftResponse(
    ItemData item,
    IReadOnlyList<GiftResponses> giftResponses,
    string defaultResponse)
  {
    if (giftResponses == null || giftResponses.Count <= 0)
      return this.FormatGiftText(defaultResponse, item);
    int index = UnityEngine.Random.Range(0, giftResponses.Count);
    return this.FormatGiftText(LocalizeText.TranslateText(giftResponses[index].keyResponse, giftResponses[index].response), item);
  }

  private bool CheckRejectGift()
  {
    return this.OriginalName.Equals("Wesley") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley") || this.OriginalName.Equals("Karish") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKarish");
  }

  private string HandleWeddingRing(out bool response)
  {
    response = false;
    bool flag = false;
    string str = "";
    if (this.IsMarriedToPlayer())
    {
      flag = true;
      switch (this.OriginalName)
      {
        case "Anne":
          str = ScriptLocalization.RNPC_Anne_DeclineProposal_01;
          break;
        case "Catherine":
          str = "";
          break;
        case "Claude":
          str = "";
          break;
        case "Darius":
          str = "";
          break;
        case "Donovan":
          str = "";
          break;
        case "Elyssia":
          str = ScriptLocalization.RNPC_Elyssia_DeclineProposal_01;
          break;
        case "Iris":
          str = "";
          break;
        case "Jun":
          str = "";
          break;
        case "Kai":
          str = ScriptLocalization.RNPC_Kai_DeclineProposal_01;
          break;
        case "Karish":
          str = ScriptLocalization.RNPC_Karish_DeclineProposal_01;
          break;
        case "Kitty":
          str = "";
          break;
        case "Liam":
          str = "";
          break;
        case "Lucia":
          str = "";
          break;
        case "Lucius":
          str = ScriptLocalization.RNPC_Lucius_DeclineProposal_01;
          break;
        case "Lynn":
          str = ScriptLocalization.RNPC_Lynn_DeclineProposal_01;
          break;
        case "Miyeon":
          str = ScriptLocalization.RNPC_Miyeon_DeclineProposal_01;
          break;
        case "Nathaniel":
          str = "";
          break;
        case "Shang":
          str = ScriptLocalization.RNPC_Shang_DeclineProposal_01;
          break;
        case "Thorian":
          str = ScriptLocalization.RNPC_Thorian_DeclineProposal_01;
          break;
        case "Vaan":
          str = "";
          break;
        case "Vivi":
          str = ScriptLocalization.RNPC_Vivi_DeclineProposal_01;
          break;
        case "Wesley":
          str = ScriptLocalization.RNPC_Wesley_DeclineProposal_01;
          break;
        case "Wornhardt":
          str = "";
          break;
        case "Xyla":
          str = "";
          break;
        case "Zaria":
          str = ScriptLocalization.RNPC_Zaria_DeclineProposal_01;
          break;
      }
    }
    else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Married"))
    {
      flag = true;
      switch (this.OriginalName)
      {
        case "Anne":
          str = ScriptLocalization.RNPC_Anne_DeclineProposal_02;
          break;
        case "Catherine":
          str = "";
          break;
        case "Claude":
          str = "";
          break;
        case "Darius":
          str = "";
          break;
        case "Donovan":
          str = "";
          break;
        case "Elyssia":
          str = ScriptLocalization.RNPC_Elyssia_DeclineProposal_02;
          break;
        case "Iris":
          str = "";
          break;
        case "Jun":
          str = "";
          break;
        case "Kai":
          str = ScriptLocalization.RNPC_Kai_DeclineProposal_02;
          break;
        case "Karish":
          str = ScriptLocalization.RNPC_Karish_DeclineProposal_02;
          break;
        case "Kitty":
          str = "";
          break;
        case "Liam":
          str = "";
          break;
        case "Lucia":
          str = "";
          break;
        case "Lucius":
          str = ScriptLocalization.RNPC_Lucius_DeclineProposal_02;
          break;
        case "Lynn":
          str = ScriptLocalization.RNPC_Lynn_DeclineProposal_02;
          break;
        case "Miyeon":
          str = ScriptLocalization.RNPC_Miyeon_DeclineProposal_02;
          break;
        case "Nathaniel":
          str = "";
          break;
        case "Shang":
          str = ScriptLocalization.RNPC_Shang_DeclineProposal_02;
          break;
        case "Thorian":
          str = ScriptLocalization.RNPC_Thorian_DeclineProposal_02;
          break;
        case "Vaan":
          str = "";
          break;
        case "Vivi":
          str = ScriptLocalization.RNPC_Vivi_DeclineProposal_02;
          break;
        case "Wesley":
          str = ScriptLocalization.RNPC_Wesley_DeclineProposal_02;
          break;
        case "Wornhardt":
          str = "";
          break;
        case "Xyla":
          str = "";
          break;
        case "Zaria":
          str = ScriptLocalization.RNPC_Zaria_DeclineProposal_02;
          break;
      }
    }
    else
    {
      float num;
      if (!this.IsDatingPlayer() || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.OriginalName + " Cycle 14") || !SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.TryGetValue(this.OriginalName, out num) || (double) num < 75.0)
      {
        flag = true;
        switch (this.OriginalName)
        {
          case "Anne":
            str = ScriptLocalization.RNPC_Anne_DeclineProposal_00;
            break;
          case "Catherine":
            str = "";
            break;
          case "Claude":
            str = "";
            break;
          case "Darius":
            str = "";
            break;
          case "Donovan":
            str = "";
            break;
          case "Elyssia":
            str = ScriptLocalization.RNPC_Elyssia_DeclineProposal_00;
            break;
          case "Iris":
            str = "";
            break;
          case "Jun":
            str = "";
            break;
          case "Kai":
            str = ScriptLocalization.RNPC_Kai_DeclineProposal_00;
            break;
          case "Karish":
            str = ScriptLocalization.RNPC_Karish_DeclineProposal_00;
            break;
          case "Kitty":
            str = "";
            break;
          case "Liam":
            str = "";
            break;
          case "Lucia":
            str = "";
            break;
          case "Lucius":
            str = ScriptLocalization.RNPC_Lucius_DeclineProposal_00;
            break;
          case "Lynn":
            str = ScriptLocalization.RNPC_Lynn_DeclineProposal_00;
            break;
          case "Miyeon":
            str = ScriptLocalization.RNPC_Miyeon_DeclineProposal_00;
            break;
          case "Nathaniel":
            str = "";
            break;
          case "Shang":
            str = ScriptLocalization.RNPC_Shang_DeclineProposal_00;
            break;
          case "Thorian":
            str = ScriptLocalization.RNPC_Thorian_DeclineProposal_00;
            break;
          case "Vaan":
            str = "";
            break;
          case "Vivi":
            str = ScriptLocalization.RNPC_Vivi_DeclineProposal_00;
            break;
          case "Wesley":
            str = ScriptLocalization.RNPC_Wesley_DeclineProposal_00;
            break;
          case "Wornhardt":
            str = "";
            break;
          case "Xyla":
            str = "";
            break;
          case "Zaria":
            str = ScriptLocalization.RNPC_Zaria_DeclineProposal_00;
            break;
        }
      }
    }
    if (flag)
    {
      Player.Instance.Inventory.AddItem(6107);
      return $"{str}[]{ScriptLocalization.RNPC_Generic_DeclineProposal}";
    }
    response = true;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EngagedToRNPC", true);
    switch (this.OriginalName)
    {
      case "Anne":
        Player.Instance.QuestList.StartQuest("AnneMarriageQuest");
        return ScriptLocalization.RNPC_Anne_AcceptProposal;
      case "Catherine":
        Player.Instance.QuestList.StartQuest("CatherineMarriageQuest");
        return ScriptLocalization.RNPC_Catherine_AcceptProposal;
      case "Claude":
        Player.Instance.QuestList.StartQuest("ClaudeMarriageQuest");
        return ScriptLocalization.RNPC_Claude_AcceptProposal;
      case "Darius":
        Player.Instance.QuestList.StartQuest("DariusMarriageQuest");
        return ScriptLocalization.RNPC_Darius_AcceptProposal;
      case "Donovan":
        Player.Instance.QuestList.StartQuest("DonovanMarriageQuest");
        return ScriptLocalization.RNPC_Donovan_AcceptProposal;
      case "Elyssia":
        Player.Instance.QuestList.StartQuest("ElyssiaMarriageQuest");
        return ScriptLocalization.RNPC_Elyssia_AcceptProposal;
      case "Iris":
        Player.Instance.QuestList.StartQuest("IrisMarriageQuest");
        return ScriptLocalization.RNPC_Iris_AcceptProposal;
      case "Jun":
        Player.Instance.QuestList.StartQuest("JunMarriageQuest");
        return ScriptLocalization.RNPC_Jun_AcceptProposal;
      case "Kai":
        Player.Instance.QuestList.StartQuest("KaiMarriageQuest");
        return ScriptLocalization.RNPC_Kai_AcceptProposal;
      case "Karish":
        Player.Instance.QuestList.StartQuest("KarishMarriageQuest");
        return ScriptLocalization.RNPC_Karish_AcceptProposal;
      case "Kitty":
        Player.Instance.QuestList.StartQuest("KittyMarriageQuest");
        return ScriptLocalization.RNPC_Kitty_AcceptProposal;
      case "Liam":
        Player.Instance.QuestList.StartQuest("LiamMarriageQuest");
        return ScriptLocalization.RNPC_Liam_AcceptProposal;
      case "Lucia":
        Player.Instance.QuestList.StartQuest("LuciaMarriageQuest");
        return ScriptLocalization.RNPC_Lucia_AcceptProposal;
      case "Lucius":
        Player.Instance.QuestList.StartQuest("LuciusMarriageQuest");
        return ScriptLocalization.RNPC_Lucius_AcceptProposal;
      case "Lynn":
        Player.Instance.QuestList.StartQuest("LynnMarriageQuest");
        return ScriptLocalization.RNPC_Lynn_AcceptProposal;
      case "Miyeon":
        Player.Instance.QuestList.StartQuest("MiyeonMarriageQuest");
        return ScriptLocalization.RNPC_Miyeon_AcceptProposal;
      case "Nathaniel":
        Player.Instance.QuestList.StartQuest("NathanielMarriageQuest");
        return ScriptLocalization.RNPC_Nathaniel_AcceptProposal;
      case "Shang":
        Player.Instance.QuestList.StartQuest("ShangMarriageQuest");
        return ScriptLocalization.RNPC_Shang_AcceptProposal;
      case "Thorian":
        Player.Instance.QuestList.StartQuest("ThorianMarriageQuest");
        return ScriptLocalization.RNPC_Thorian_AcceptProposal;
      case "Vaan":
        Player.Instance.QuestList.StartQuest("VaanMarriageQuest");
        return ScriptLocalization.RNPC_Vaan_AcceptProposal;
      case "Vivi":
        Player.Instance.QuestList.StartQuest("ViviMarriageQuest");
        return ScriptLocalization.RNPC_Vivi_AcceptProposal;
      case "Wesley":
        Player.Instance.QuestList.StartQuest("WesleyMarriageQuest");
        return ScriptLocalization.RNPC_Wesley_AcceptProposal;
      case "Wornhardt":
        Player.Instance.QuestList.StartQuest("WornhardtMarriageQuest");
        return ScriptLocalization.RNPC_Wornhardt_AcceptProposal;
      case "Xyla":
        Player.Instance.QuestList.StartQuest("XylaMarriageQuest");
        return ScriptLocalization.RNPC_Xyla_AcceptProposal;
      case "Zaria":
        Player.Instance.QuestList.StartQuest("ZariaMarriageQuest");
        return ScriptLocalization.RNPC_Zaria_AcceptProposal;
      default:
        return ScriptLocalization.RNPC_Generic_AcceptProposal;
    }
  }

  private string HandleLoveLetter(out bool response)
  {
    response = false;
    bool flag = false;
    string str = "";
    if (this.OriginalName.Equals("Wesley") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley"))
    {
      string loveLetterReject;
      return loveLetterReject = ScriptLocalization.RNPC_Welsey_LoveLetter_Reject;
    }
    if (this.IsMarriedToPlayer() || this.IsDatingPlayer())
    {
      flag = true;
      str = ScriptLocalization.RNPC_Generic_LoveLetter_Reject_01;
    }
    else
    {
      float num;
      if (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.TryGetValue(this.OriginalName, out num) || (double) num < 25.0 || !this.CycleUnlocked())
      {
        flag = true;
        str = ScriptLocalization.RNPC_Generic_LoveLetter_Reject_00;
      }
    }
    if (flag)
    {
      Player.Instance.Inventory.AddItem(502);
      return $"{str}[]{ScriptLocalization.RNPC_Generic_LoveLetter_Reject_02}";
    }
    response = true;
    this.DatePlayer();
    return ScriptLocalization.RNPC_Generic_LoveLetter_Accept;
  }

  private bool CycleUnlocked()
  {
    string progressID;
    switch (this.OriginalName)
    {
      case "Catherine":
        progressID = "Catherine Cycle 9";
        break;
      case "Claude":
        progressID = "Claude Cycle 11";
        break;
      case "Darius":
        progressID = "Darius Cycle 11";
        break;
      case "Donovan":
        progressID = "Donovan Cycle 8";
        break;
      case "Elyssia":
        progressID = "Elyssia Cycle 5";
        break;
      case "Iris":
        progressID = "Iris Cycle 11";
        break;
      case "Jun":
        progressID = "Jun Cycle 7";
        break;
      case "Kai":
        progressID = "Kai Cycle 5";
        break;
      case "Karish":
        progressID = "Karish Cycle 5";
        break;
      case "Kitty":
        progressID = "Kitty Cycle 8";
        break;
      case "Liam":
        progressID = "Liam Cycle 10";
        break;
      case "Lucia":
        progressID = "Lucia Cycle 9";
        break;
      case "Lucius":
        progressID = "Lucius Cycle 5";
        break;
      case "Lynn":
        progressID = "Lynn Cycle 9";
        break;
      case "Miyeon":
        progressID = "Miyeon Cycle 5";
        break;
      case "Nathaniel":
        progressID = "Nathaniel Cycle 9";
        break;
      case "Shang":
        progressID = "Shang Cycle 5";
        break;
      case "Thorian":
        progressID = "Thorian Cycle 5";
        break;
      case "Vaan":
        progressID = "Vaan Cycle 8";
        break;
      case "Vivi":
        progressID = "Vivi Cycle 5";
        break;
      case "Wesley":
        progressID = "Wesley Cycle 5";
        break;
      case "Wornhardt":
        progressID = "Wornhardt Cycle 10";
        break;
      case "Xyla":
        progressID = "Xyla Cycle 11";
        break;
      case "Zaria":
        progressID = "Zaria Cycle 5";
        break;
      default:
        progressID = "Anne Cycle 10";
        break;
    }
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(progressID);
  }

  private string HandleMemoryLossPotion(out bool response)
  {
    int num = this.IsMarriedToPlayer() ? 1 : 0;
    response = true;
    this.PlatonicPlayer();
    if (GameSave.CurrentCharacter.Relationships.ContainsKey(this.OriginalName))
      GameSave.CurrentCharacter.Relationships[this.OriginalName] = Mathf.Max(0.0f, GameSave.CurrentCharacter.Relationships[this.OriginalName]);
    string progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith");
    if (!progressStringCharacter.IsNullOrWhitespace() && progressStringCharacter.Equals(this.OriginalName))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("MarriedWith", "");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Married", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MarriedTo" + progressStringCharacter, false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.OriginalName + "MarriedWalkPath", false);
      NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(this.OriginalName);
      realNpc.GeneratePath();
      SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc);
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HasKids"))
        SingletonBehaviour<WorldController>.Instance.ResetKids();
    }
    this.GenerateCycle();
    if (num != 0)
    {
      switch (this.OriginalName)
      {
        case "Catherine":
          return ScriptLocalization.RNPC_Catherine_MLP_Married;
        case "Claude":
          return ScriptLocalization.RNPC_Claude_MLP_Married;
        case "Darius":
          return ScriptLocalization.RNPC_Darius_MLP_Married;
        case "Donovan":
          return ScriptLocalization.RNPC_Donovan_MLP_Married;
        case "Elyssia":
          return ScriptLocalization.RNPC_Elyssia_MLP_Married;
        case "Iris":
          return ScriptLocalization.RNPC_Iris_MLP_Married;
        case "Jun":
          return ScriptLocalization.RNPC_Jun_MLP_Married;
        case "Kai":
          return ScriptLocalization.RNPC_Kai_MLP_Married;
        case "Karish":
          return ScriptLocalization.RNPC_Karish_MLP_Married;
        case "Kitty":
          return ScriptLocalization.RNPC_Kitty_MLP_Married;
        case "Liam":
          return ScriptLocalization.RNPC_Liam_MLP_Married;
        case "Lucia":
          return ScriptLocalization.RNPC_Lucia_MLP_Married;
        case "Lucius":
          return ScriptLocalization.RNPC_Lucius_MLP_Married;
        case "Lynn":
          return ScriptLocalization.RNPC_Lynn_MLP_Married;
        case "Miyeon":
          return ScriptLocalization.RNPC_Miyeon_MLP_Married;
        case "Nathaniel":
          return ScriptLocalization.RNPC_Nathaniel_MLP_Married;
        case "Shang":
          return ScriptLocalization.RNPC_Shang_MLP_Married;
        case "Thorian":
          return ScriptLocalization.RNPC_Thorian_MLP_Married;
        case "Vaan":
          return ScriptLocalization.RNPC_Vaan_MLP_Married;
        case "Vivi":
          return ScriptLocalization.RNPC_Vivi_MLP_Married;
        case "Wesley":
          return ScriptLocalization.RNPC_Wesley_MLP_Married;
        case "Wornhardt":
          return ScriptLocalization.RNPC_Wornhardt_MLP_Married;
        case "Xyla":
          return ScriptLocalization.RNPC_Xyla_MLP_Married;
        case "Zaria":
          return ScriptLocalization.RNPC_Zaria_MLP_Married;
        default:
          return ScriptLocalization.RNPC_Anne_MLP_Married;
      }
    }
    else
    {
      switch (this.OriginalName)
      {
        case "Catherine":
          return ScriptLocalization.RNPC_Catherine_MLP;
        case "Claude":
          return ScriptLocalization.RNPC_Claude_MLP;
        case "Darius":
          return ScriptLocalization.RNPC_Darius_MLP;
        case "Donovan":
          return ScriptLocalization.RNPC_Donovan_MLP;
        case "Elyssia":
          return ScriptLocalization.RNPC_Elyssia_MLP;
        case "Iris":
          return ScriptLocalization.RNPC_Iris_MLP;
        case "Jun":
          return ScriptLocalization.RNPC_Jun_MLP;
        case "Kai":
          return ScriptLocalization.RNPC_Kai_MLP;
        case "Karish":
          return ScriptLocalization.RNPC_Karish_MLP;
        case "Kitty":
          return ScriptLocalization.RNPC_Kitty_MLP;
        case "Liam":
          return ScriptLocalization.RNPC_Liam_MLP;
        case "Lucia":
          return ScriptLocalization.RNPC_Lucia_MLP;
        case "Lucius":
          return ScriptLocalization.RNPC_Lucius_MLP;
        case "Lynn":
          return ScriptLocalization.RNPC_Lynn_MLP;
        case "Miyeon":
          return ScriptLocalization.RNPC_Miyeon_MLP;
        case "Nathaniel":
          return ScriptLocalization.RNPC_Nathaniel_MLP;
        case "Shang":
          return ScriptLocalization.RNPC_Shang_MLP;
        case "Thorian":
          return ScriptLocalization.RNPC_Thorian_MLP;
        case "Vaan":
          return ScriptLocalization.RNPC_Vaan_MLP;
        case "Vivi":
          return ScriptLocalization.RNPC_Vivi_MLP;
        case "Wesley":
          return ScriptLocalization.RNPC_Wesley_MLP;
        case "Wornhardt":
          return ScriptLocalization.RNPC_Wornhardt_MLP;
        case "Xyla":
          return ScriptLocalization.RNPC_Xyla_MLP;
        case "Zaria":
          return ScriptLocalization.RNPC_Zaria_MLP;
        default:
          return ScriptLocalization.RNPC_Anne_MLP;
      }
    }
  }

  private string FormatGiftText(string input, ItemData itemData)
  {
    return Regex.Replace(input, "ITEM", itemData.FormattedName);
  }

  public void MarryPlayer()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MarriedTo" + this.OriginalName, true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Married", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Dating" + this.OriginalName, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("MarriedWith", this.OriginalName);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Tier3House"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.OriginalName + "MarriedWalkPath", true);
      NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(this.OriginalName);
      realNpc.GeneratePath();
      SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc);
    }
    Wish.Utilities.UnlockAcheivement(100);
    this.GenerateCycle();
  }

  public void FixDivorcedWalkPath()
  {
    if (!this.Romanceable || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MarriedTo" + this.OriginalName))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.OriginalName + "MarriedWalkPath", false);
  }

  public void DatePlayer()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MarriedTo" + this.OriginalName, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Dating" + this.OriginalName, true);
    this.GenerateCycle();
  }

  public void PlatonicPlayer()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MarriedTo" + this.OriginalName, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Dating" + this.OriginalName, false);
    this.GenerateCycle();
  }

  public bool IsMarriedToPlayer()
  {
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MarriedTo" + this.OriginalName);
  }

  public bool IsDatingPlayer()
  {
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Dating" + this.OriginalName);
  }

  protected virtual bool CheckForQuest(string function, out string quest)
  {
    quest = "";
    if (function == "")
      return false;
    string[] strArray = Regex.Split(function, "s+");
    if (!(strArray[0] == "Quest"))
      return false;
    quest = strArray[2];
    return true;
  }

  public void CompleteQuest() => this.localizedDialogueTree.CompleteQuest();

  public void OpenUI()
  {
    this.uiOpen = true;
    IExternalUIHandler component1 = this.ui.GetComponent<IExternalUIHandler>();
    if (component1 != null)
      UIHandler.Instance.OpenUI(this.ui, this.transform, externalUIHandler: component1);
    else
      UIHandler.Instance.OpenUI(this.ui, this.transform);
    Shop component2;
    if (!this.TryGetComponent<Shop>(out component2))
      return;
    this.shopRoutine = this.StartCoroutine(component2.ResetShop());
  }

  public virtual void CloseUI()
  {
    this.uiOpen = false;
    UIHandler.Instance.CloseExternalUI(this.ui);
    if (this.shopRoutine == null)
      return;
    this.StopCoroutine(this.shopRoutine);
  }

  public void GeneratePath()
  {
    if (!(bool) (UnityEngine.Object) this.walkCycle)
      return;
    this.NPCPath = this.walkCycle.GetQualifyingNPCPath();
  }

  public bool GenerateQuestAndCycle(bool guaranteeQuest = false, bool fromNewDay = false)
  {
    if (fromNewDay)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GaveGift" + this.OriginalName, false);
    this.gaveGiftForDay = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("GaveGift" + this.OriginalName);
    this.GenerateCycle();
    return this.GenerateRandomQuest(guaranteeQuest);
  }

  public void GenerateCycleOnly(bool fromNewDay = false)
  {
    if (fromNewDay)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GaveGift" + this.OriginalName, false);
    this.gaveGiftForDay = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("GaveGift" + this.OriginalName);
    this.GenerateCycle();
  }

  public void GenerateCycle(bool force = false)
  {
    this.GetAnimator();
    this.hasCycle = false;
    DialogueCycle selectedCycle = (DialogueCycle) null;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("UsedDialogueCycle" + this.OriginalName) > DayCycle.Day + 2)
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("UsedDialogueCycle" + this.OriginalName, DayCycle.Day + 1);
    if (force || this.DialogueCycles != null && (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("UsedDialogueCycle" + this.OriginalName) < DayCycle.Day - 1 || DayCycle.Day == 1 && SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("UsedDialogueCycle" + this.OriginalName) == 0))
    {
      List<DialogueCycle> dialogueCycles = this.DialogueCycles;
      this._currentCycle = DialogueSelector.GetDialogueDataTypeCycle(ref dialogueCycles, this.OriginalName, out selectedCycle);
      if ((UnityEngine.Object) this._currentCycle != (UnityEngine.Object) null)
      {
        this.hasCycle = true;
        return;
      }
    }
    List<DialogueSelection> dialogueSelections = (selectedCycle?.oneLiners == null ? 0 : (selectedCycle.oneLiners.Count > 0 ? 1 : 0)) != 0 ? selectedCycle.oneLiners : this._oneLiners;
    if ((dialogueSelections == null || dialogueSelections.Count <= 0) && this._dialogueCycles != null && this._dialogueCycles.Count > 0)
      this._currentCycle = this._dialogueCycles[this._dialogueCycles.Count - 1].dialogueDataType;
    else
      this._currentCycle = DialogueSelector.GetDialogueDataTypeOneLiner(ref dialogueSelections);
  }

  public bool GenerateRandomQuest(bool guaranteeQuest)
  {
    this._currentQuest = (DialogueDataType) null;
    if (this._quests == null || this._quests.Count <= 0 || !guaranteeQuest && (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TalkedTo" + this.OriginalName) || Wish.Utilities.Chance(0.5f)))
      return false;
    List<DialogueDataType> dialogueDataTypeList = new List<DialogueDataType>();
    List<QuestAsset> questAssetList = new List<QuestAsset>();
    using (List<QuestAsset>.Enumerator enumerator = this._quests.GetEnumerator())
    {
label_18:
      while (enumerator.MoveNext())
      {
        QuestAsset current = enumerator.Current;
        if ((current.repeatable || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(current.name)) && !Player.Instance.QuestList.HasQuest(current.name))
        {
          foreach (Progress progressRequirement in current.characterProgressRequirements)
          {
            if (!(bool) (UnityEngine.Object) progressRequirement)
              Debug.Log((object) this.name);
            if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(progressRequirement.progressID))
              goto label_18;
          }
          foreach (Progress progressRequirement in current.worldProgressRequirements)
          {
            if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(progressRequirement.progressID))
              goto label_18;
          }
          dialogueDataTypeList.Add(current.dialogueDataType);
          questAssetList.Add(current);
        }
      }
    }
    if (dialogueDataTypeList.Count >= 1)
    {
      int index = UnityEngine.Random.Range(0, dialogueDataTypeList.Count);
      this._currentQuest = dialogueDataTypeList[index];
      if ((UnityEngine.Object) this._currentQuest == (UnityEngine.Object) null)
        Player.Instance.QuestList.StartQuest(questAssetList[index]);
      return (bool) (UnityEngine.Object) this._currentQuest;
    }
    this._currentQuest = (DialogueDataType) null;
    return (bool) (UnityEngine.Object) (this._currentQuest = (DialogueDataType) null);
  }

  public void QuestReadyToTurnIn(string quest, UnityAction onQuestTurnIn = null)
  {
    this.localizedDialogueTree.QuestReadyToTurnIn(quest, onQuestTurnIn);
  }

  public void QuestNotReadyToTurnIn() => this.localizedDialogueTree.QuestNotReadyToTurnIn();

  public void SetOneLinersOnly()
  {
    this._quests.Clear();
    this._dialogueCycles.Clear();
    this._marriedCycles.Clear();
    this._datingCycles.Clear();
    this.GenerateQuestAndCycle();
    this.GetDialogueTree();
  }

  public void SetQuestList(List<QuestAsset> quests, UnityAction onQuestStart = null)
  {
    Debug.Log((object) "Set Quest List");
    this._quests = quests;
    this.onQuestStart += onQuestStart;
    this.GenerateQuestAndCycle(true);
    this.GetDialogueTree();
  }

  public void OverrideDialogue(DialogueNode dialogue)
  {
    this.overrideText = true;
    this.dialogueOverride = dialogue;
  }

  public void CancelDialogueOverride() => this.overrideText = false;

  protected override void Still()
  {
    if (this.watchingPlayer && !this._walkingTalk)
    {
      this.OverrideFacingDirection = true;
      this.targetVelocity = Vector2.zero;
      this._rigidBody.velocity = Vector2.zero;
      this.UpdateFacingDirection((Vector2) (Player.Instance.transform.position - this.transform.position));
    }
    else
    {
      this.OverrideFacingDirection = false;
      base.Still();
    }
  }

  protected override void Wander()
  {
    if (this.watchingPlayer)
    {
      this.OverrideFacingDirection = true;
      this.targetVelocity = Vector2.zero;
      this._rigidBody.velocity = Vector2.zero;
      this.UpdateFacingDirection((Vector2) (Player.Instance.transform.position - this.transform.position));
    }
    else
      this.OverrideFacingDirection = false;
  }

  public override void SetFullPath(
    List<PathDescription> path,
    UnityAction onComplete,
    float secondsIntoPath = 0.0f,
    bool resetAnimLayer = true)
  {
    this.gameObject.SetActive(true);
    if (this._talking && !this._walkingTalk && !this.temporary)
    {
      this.queuedPath = path;
      this.onFinishedQueuedPath = this.onFinishedQueuedPath + (UnityAction) (() =>
      {
        UnityAction unityAction = onComplete;
        if (unityAction != null)
          unityAction();
        this.queuedPath = (List<PathDescription>) null;
      });
    }
    else
    {
      if (this._fullPathRoutine != null)
        this.StopCoroutine(this._fullPathRoutine);
      this.transform.position = new Vector3(path[0].location.x, path[0].location.y, this.transform.position.z);
      this._fullPathRoutine = this.StartCoroutine(this.FullPathRoutine(path, onComplete, secondsIntoPath, resetAnimLayer));
    }
  }

  public override void Pathing()
  {
    if (this.watchingPlayer && !this._walkingTalk)
    {
      this.OverrideFacingDirection = true;
      this.targetVelocity = Vector2.zero;
      this._rigidBody.velocity = Vector2.zero;
      this.UpdateFacingDirection((Vector2) (Player.Instance.transform.position - this.transform.position));
    }
    else
    {
      this.OverrideFacingDirection = false;
      base.Pathing();
    }
  }

  public void GetSluggedAnimator()
  {
    if (this.isSluggedDuringGNQ)
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneDeepsGNQSlug"))
      {
        this.NotSlugged();
        this.GenerateCycle();
      }
      else
      {
        this.Slugged();
        this.GenerateCycle();
      }
    }
    else if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneDeepsSaved"))
    {
      this.Slugged();
      this.GenerateCycle();
    }
    else
    {
      this.NotSlugged();
      this.GenerateCycle();
    }
  }

  private void Slugged()
  {
    if (!((UnityEngine.Object) this.seasonAnimatorLoader != (UnityEngine.Object) null))
      return;
    this.seasonAnimatorLoader.LoadAnimator(1, (Action<RuntimeAnimatorController>) (controller => this.DelayOneFrame((Action) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.animator || !(bool) (UnityEngine.Object) this.animator.runtimeAnimatorController || !this.animator.gameObject.activeSelf || !this.animator.gameObject.activeInHierarchy)
        return;
      for (int layerIndex = 0; layerIndex < this.animator.layerCount; ++layerIndex)
      {
        if (layerIndex != 0)
          this.animator.SetLayerWeight(layerIndex, 0.0f);
      }
      this.SetLayer(0, true);
    }))));
  }

  private void NotSlugged()
  {
    if (!((UnityEngine.Object) this.seasonAnimatorLoader != (UnityEngine.Object) null))
      return;
    this.seasonAnimatorLoader.LoadAnimator(0, (Action<RuntimeAnimatorController>) (controller => this.DelayOneFrame((Action) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.animator || !(bool) (UnityEngine.Object) this.animator.runtimeAnimatorController || !this.animator.gameObject.activeSelf || !this.animator.gameObject.activeInHierarchy)
        return;
      for (int layerIndex = 0; layerIndex < this.animator.layerCount; ++layerIndex)
      {
        if (layerIndex != 0)
          this.animator.SetLayerWeight(layerIndex, 0.0f);
      }
      this.SetLayer(0, true);
    }))));
  }

  public void GetSeasonalControllers()
  {
    if (!this.hasSeasonalWalkCycles)
      return;
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.walkCycle = this.seasonalWalkCycle[0];
        break;
      case Season.Summer:
        this.walkCycle = this.seasonalWalkCycle[1];
        break;
      case Season.Fall:
        this.walkCycle = this.seasonalWalkCycle[2];
        break;
      case Season.Winter:
        this.walkCycle = this.seasonalWalkCycle[3];
        break;
    }
  }

  public void GetWeddingAnimator()
  {
    if (!((UnityEngine.Object) this.seasonAnimatorLoader != (UnityEngine.Object) null) || !this.hasSeasonalSprites)
      return;
    this.seasonAnimatorLoader.LoadAnimator(4, (Action<RuntimeAnimatorController>) (controller => this.DelayOneFrame((Action) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.animator || !(bool) (UnityEngine.Object) this.animator.runtimeAnimatorController || !this.animator.gameObject.activeSelf || !this.animator.gameObject.activeInHierarchy)
        return;
      for (int layerIndex = 0; layerIndex < this.animator.layerCount; ++layerIndex)
      {
        if (layerIndex != 0)
          this.animator.SetLayerWeight(layerIndex, 0.0f);
      }
      this.SetLayer(0, true);
    }))));
  }

  public void LoadSeasonAnimators()
  {
    if (this.isBSDSluggedNPC)
    {
      this.GetSluggedAnimator();
    }
    else
    {
      if (!((UnityEngine.Object) this.seasonAnimatorLoader != (UnityEngine.Object) null))
        return;
      if (this.hasSeasonalSprites)
      {
        int index = 0;
        switch (SingletonBehaviour<DayCycle>.Instance.Season)
        {
          case Season.Spring:
            index = 0;
            break;
          case Season.Summer:
            index = 1;
            break;
          case Season.Fall:
            index = 2;
            break;
          case Season.Winter:
            index = 3;
            break;
        }
        this.seasonAnimatorLoader.LoadAnimator(index, (Action<RuntimeAnimatorController>) (controller => this.DelayOneFrame((Action) (() =>
        {
          if (!(bool) (UnityEngine.Object) this.animator || !(bool) (UnityEngine.Object) this.animator.runtimeAnimatorController || !this.animator.gameObject.activeSelf || !this.animator.gameObject.activeInHierarchy)
            return;
          for (int layerIndex = 0; layerIndex < this.animator.layerCount; ++layerIndex)
            this.animator.SetLayerWeight(layerIndex, layerIndex == this.currentAnimatorLayer ? 1f : 0.0f);
          this.StartCoroutine(this.DelayRemakeMesh());
          this.animator.SetInteger("Direction", (int) this._facingDirection);
        }))));
      }
      else
      {
        if ((bool) (UnityEngine.Object) this.animator && (UnityEngine.Object) this.animator.runtimeAnimatorController != (UnityEngine.Object) null)
          return;
        this.seasonAnimatorLoader.LoadAnimator(0, (Action<RuntimeAnimatorController>) (controller => this.DelayOneFrame((Action) (() =>
        {
          if (!(bool) (UnityEngine.Object) this.animator || !(bool) (UnityEngine.Object) this.animator.runtimeAnimatorController || !this.animator.gameObject.activeSelf || !this.animator.gameObject.activeInHierarchy)
            return;
          for (int layerIndex = 0; layerIndex < this.animator.layerCount; ++layerIndex)
            this.animator.SetLayerWeight(layerIndex, layerIndex == this.currentAnimatorLayer ? 1f : 0.0f);
          this.StartCoroutine(this.DelayRemakeMesh());
          this.animator.SetInteger("Direction", (int) this._facingDirection);
        }))));
      }
    }
  }

  private void UnloadAnimators() => this.seasonAnimatorLoader.UnloadAnimator();

  private void GetAnimator()
  {
    if (this.progressAnimator == null || !((UnityEngine.Object) this.progressAnimator.defaultAnimator != (UnityEngine.Object) null))
      return;
    using (List<ProgressBasedAnimator>.Enumerator enumerator = this.progressAnimator.animations.GetEnumerator())
    {
label_14:
      if (enumerator.MoveNext())
      {
        ProgressBasedAnimator current = enumerator.Current;
        foreach (Progress progress in current.characterProgressToken)
        {
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(progress.progressID))
            goto label_14;
        }
        foreach (Progress progress in current.worldProgressToken)
        {
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(progress.progressID))
            goto label_14;
        }
        this.animator.runtimeAnimatorController = current.animator;
        return;
      }
    }
    this.animator.runtimeAnimatorController = this.progressAnimator.defaultAnimator;
  }
}
