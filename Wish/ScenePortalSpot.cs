// Decompiled with JetBrains decompiler
// Type: Wish.ScenePortalSpot
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

#nullable disable
namespace Wish;

public class ScenePortalSpot : MonoBehaviour, IInteractable
{
  private static bool _usedPortal;
  private const float _maxDistance = 2f;
  [SerializeField]
  private Vector2 _teleportDestination;
  [SerializeField]
  private Direction _facingDirection;
  [SerializeField]
  private bool _requireMineCart;
  [SerializeField]
  private bool _requireWindOrb;
  [SerializeField]
  private bool _returnPortal;
  [SerializeField]
  private bool _playerHousePortal;
  [FormerlySerializedAs("_barnPortal")]
  [SerializeField]
  private bool buildingPortal;
  [SerializeField]
  private PortalType portalType;
  [SerializeField]
  private bool _isManHole;
  [SerializeField]
  private Animator _manHoleAnimator;
  [SerializeField]
  private bool _isDLCRoom;
  [SerializeField]
  private Animator _dlcPortalAnimator;
  [SerializeField]
  private bool _blockedByNPC;
  [SerializeField]
  private bool _hasKnock;
  [SerializeField]
  private string npcName;
  private NPCAI npc;
  [SerializeField]
  private DoorKnockController doorKnock;
  [SerializeField]
  private List<Progress> _progessChecks;
  [SerializeField]
  private QuestAsset completedQuest;
  public Vector2 interactionOffset;
  [SerializeField]
  private string _cantEnterNotificiation;
  [SerializeField]
  private string _cantEnterNotificiationKey;
  [SerializeField]
  private string enterOverrideText;
  [SerializeField]
  private string enterOverrideTextKey;
  [SerializeField]
  private bool hasRelationshipRequirement;
  [SerializeField]
  private NPCRelationship npcRelationship;
  [SerializeField]
  private bool hasOpenAndCloseTime;
  [SerializeField]
  private float openTime = 8f;
  [SerializeField]
  private float closeTime = 18f;
  [TextArea(2, 4)]
  [SerializeField]
  private string _doorClosedNotification;
  [SerializeField]
  private string _keyDoorClosedNotification;
  public static int playerHouseNumber;
  private int playerHouseNumberToSetTo;
  [SerializeField]
  [HideInInspector]
  private string sceneToLoadString;
  private bool _outOfRange;
  private Collider2D collider;
  private bool canUse = true;
  public SceneFadeType fadeType = SceneFadeType.Circle;
  private static string _prevScene = "";
  private static Vector2 _prevSpot;
  public UnityAction onChangeScene;
  private FloatRef zeroMovementSpeed = new FloatRef()
  {
    value = 0.0f
  };

  protected virtual float UseTime => 0.0f;

  private void Awake()
  {
    this.collider = this.GetComponent<Collider2D>();
    this.canUse = true;
  }

  private void OnTriggerEnter2D(Collider2D collider)
  {
    if (!Application.CanStreamedLevelBeLoaded(this.sceneToLoadString))
      return;
    Player component = collider.GetComponent<Player>();
    if (!collider.CompareTag("Player") || !(bool) (Object) component || !component.IsOwner || Cutscene.Active)
      return;
    if (!this.HasProgess())
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      if (!this._blockedByNPC)
      {
        SingletonBehaviour<NotificationStack>.Instance.SendNotification(LocalizeText.TranslateText(this._cantEnterNotificiationKey, this._cantEnterNotificiation));
      }
      else
      {
        this.npc = SingletonBehaviour<NPCManager>.Instance.GetNPC(this.npcName);
        DialogueController.Instance.ResetDialogue();
        DialogueController.Instance.SetDialogueBustVisuals(this.npc.Bust, this.npc._bustOffset, this.npc.NPCName);
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            LocalizeText.TranslateText(this._cantEnterNotificiationKey, this._cantEnterNotificiation)
          },
          responses = new Dictionary<int, Response>()
          {
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => "Got it."),
                action = (UnityAction) (() => DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true))
              }
            }
          }
        });
      }
    }
    else if (!this.IsOpen())
    {
      if (!this._hasKnock || SingletonBehaviour<DayCycle>.Instance.Time.Hour >= 10)
      {
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
        SingletonBehaviour<NotificationStack>.Instance.SendNotification(this._cantEnterNotificiation.IsNullOrWhitespace() ? "Sorry, this shop is closed" : LocalizeText.TranslateText(this._cantEnterNotificiationKey, this._cantEnterNotificiation));
      }
      else
        this.doorKnock.KnockOnDoor();
    }
    else
    {
      if (ScenePortalSpot._usedPortal || this._facingDirection != Direction.Any && Player.Instance.facingDirection != this._facingDirection && (this._facingDirection != Direction.South && this._facingDirection != Direction.North || Player.Instance.northSouthFacingDirection != this._facingDirection) || this._requireMineCart && !Player.Instance.InMineCart)
        return;
      if (this._playerHousePortal)
      {
        SerializedVector2 serializedVector2;
        if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.HousePortalSpots.TryGetValue(ScenePortalSpot.playerHouseNumber, out serializedVector2))
        {
          Vector2 vector2 = serializedVector2.ToVector2();
          if ((double) vector2.x <= 270.0)
            vector2 = new Vector2(355.9167f, 124.1562f);
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(vector2 + new Vector2(0.0f, -1.41421354f), this.sceneToLoadString, fadeType: this.fadeType);
        }
        else
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(355.9167f, 124.1562f), "2playerfarm", fadeType: this.fadeType);
      }
      else if (this.buildingPortal)
        this.HandleBuildingPortal();
      else if (this._returnPortal && ScenePortalSpot._prevScene != "")
      {
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(ScenePortalSpot._prevSpot, ScenePortalSpot._prevScene, fadeType: this.fadeType);
      }
      else
      {
        ScenePortalSpot._prevScene = SceneManager.GetSceneByBuildIndex((int) ScenePortalManager.ActiveSceneIndex).name;
        ScenePortalSpot._prevSpot = (Vector2) (this.transform.position + Vector3.down * 2.5f);
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(this._teleportDestination, this.sceneToLoadString, fadeType: this.fadeType);
      }
      ScenePortalSpot.playerHouseNumber = this.playerHouseNumberToSetTo;
      this.OnChangescene();
    }
  }

  private void HandleBuildingPortal()
  {
    switch (this.portalType)
    {
      case PortalType.Shed:
        this.ChangeSceneFromBuilding(SingletonBehaviour<GameSave>.Instance.CurrentWorld.ShedPortalSpots);
        break;
      case PortalType.Warehouse:
        this.ChangeSceneFromBuilding(SingletonBehaviour<GameSave>.Instance.CurrentWorld.WarehousePortalSpots);
        break;
      case PortalType.Workshop:
        this.ChangeSceneFromBuilding(SingletonBehaviour<GameSave>.Instance.CurrentWorld.WorkshopPortalSpots);
        break;
      case PortalType.NelvariWorkshop:
        this.ChangeSceneFromBuilding(SingletonBehaviour<GameSave>.Instance.CurrentWorld.NelvariWorkshopPortalSpots);
        break;
      case PortalType.WithergateWorkshop:
        this.ChangeSceneFromBuilding(SingletonBehaviour<GameSave>.Instance.CurrentWorld.WithergateWorkshopPortalSpots);
        break;
      case PortalType.Garden:
        this.ChangeSceneFromBuilding(SingletonBehaviour<GameSave>.Instance.CurrentWorld.GardenPortalSpots);
        break;
      case PortalType.Coop:
        this.ChangeSceneFromBuilding(SingletonBehaviour<GameSave>.Instance.CurrentWorld.CoopPortalSpots);
        break;
      case PortalType.NelvariBarn:
        this.ChangeSceneFromBuilding(SingletonBehaviour<GameSave>.Instance.CurrentWorld.NelvariBarnPortalSpots);
        break;
      case PortalType.Greenhouse:
        this.ChangeSceneFromBuilding(SingletonBehaviour<GameSave>.Instance.CurrentWorld.GreenhousePortalSpots);
        break;
      default:
        SerializedVector2 serializedVector2;
        if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.BarnPortalSpots.TryGetValue(ScenePortalSpot.playerHouseNumber, out serializedVector2))
        {
          Vector2 vector2 = serializedVector2.ToVector2();
          if ((double) vector2.x <= 270.0)
            vector2 = new Vector2(355.9167f, 124.1562f);
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(vector2 + new Vector2(0.0f, -1.41421354f), this.sceneToLoadString, fadeType: this.fadeType);
          break;
        }
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(355.9167f, 124.1562f), "2playerfarm", fadeType: this.fadeType);
        break;
    }
  }

  private void ChangeSceneFromBuilding(Dictionary<int, SerializedVector3> portalSpots)
  {
    SerializedVector3 serializedVector3;
    if (portalSpots.TryGetValue(ScenePortalSpot.playerHouseNumber, out serializedVector3))
    {
      Vector3 vector3 = serializedVector3.ToVector3();
      if ((double) vector3.x <= 1.0)
        vector3 = new Vector3(355.9167f, 124.1562f);
      SceneSettings sceneSettings;
      string sceneToLoad = SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) vector3.z, out sceneSettings) ? sceneSettings.sceneName : "2playerfarm";
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) (vector3 + new Vector3(0.0f, -1.41421354f)), sceneToLoad, fadeType: this.fadeType);
    }
    else
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(355.9167f, 124.1562f), "2playerfarm", fadeType: this.fadeType);
  }

  public void SetTeleportDestination(Vector2 destination)
  {
    this._teleportDestination = destination;
  }

  public void UsePortal()
  {
    ScenePortalSpot._usedPortal = true;
    DOVirtual.DelayedCall(1f, (TweenCallback) (() => ScenePortalSpot._usedPortal = false));
  }

  public void EnterHouse(UnityAction onSceneLoad)
  {
    DOVirtual.DelayedCall(this.UseTime, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(this._teleportDestination, this.sceneToLoadString, onLoad: onSceneLoad, fadeType: this.fadeType)));
  }

  protected void Update()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    this._outOfRange = (double) Mathf.Abs((Player.Instance.transform.position - this.transform.position).magnitude) > 2.0;
  }

  public void SetScene(string scene) => this.sceneToLoadString = scene;

  public void SetPlayerHouseNumber(int number) => this.playerHouseNumberToSetTo = number;

  private bool HasProgess()
  {
    foreach (Progress progessCheck in this._progessChecks)
    {
      bool flag1;
      bool flag2;
      if ((!SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter(progessCheck.progressID, out flag1) || !flag1) && (!SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolWorld(progessCheck.progressID, out flag2) || !flag2))
        return false;
    }
    return (!((Object) this.completedQuest != (Object) null) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.completedQuest.name)) && (!this.hasRelationshipRequirement || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(this.npcRelationship.NPCname) && (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.npcRelationship.NPCname] >= (double) this.npcRelationship.relationship);
  }

  private bool IsOpen()
  {
    if (!this.hasOpenAndCloseTime)
      return true;
    return (double) SingletonBehaviour<DayCycle>.Instance.Time.Hour >= (double) this.openTime && (double) SingletonBehaviour<DayCycle>.Instance.Time.Hour < (double) this.closeTime;
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.InteractWithPortal();
  }

  public void InteractWithPortal(UnityAction onSceneLoad = null)
  {
    if (!this.canUse)
      return;
    if (!this.IsOpen())
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      if (!this._hasKnock || SingletonBehaviour<DayCycle>.Instance.Time.Hour <= 10)
      {
        if (this._doorClosedNotification.IsNullOrWhitespace())
        {
          Player instance = Player.Instance;
          string[] strArray = new string[5]
          {
            "Open from ",
            null,
            null,
            null,
            null
          };
          int num = (int) this.openTime;
          strArray[1] = num.ToString();
          strArray[2] = " am to ";
          num = (int) ((double) this.closeTime - 12.0);
          strArray[3] = num.ToString();
          strArray[4] = " pm.";
          string dialogue = string.Concat(strArray);
          instance.PausePlayerWithDialogue("portal", dialogue);
        }
        else
          this._doorClosedNotification = this._doorClosedNotification.Replace("\\n", "\n");
        Player.Instance.PausePlayerWithDialogue("portal", LocalizeText.TranslateText(this._keyDoorClosedNotification, this._doorClosedNotification));
      }
      else
        this.doorKnock.KnockOnDoor();
    }
    else if (!this.HasProgess())
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      Player.Instance.PausePlayerWithDialogue("portal", LocalizeText.TranslateText(this._cantEnterNotificiationKey, this._cantEnterNotificiation));
    }
    else
    {
      Player.Instance.overrideFacingDirection = true;
      Player.Instance.moveSpeedMultipliers.Add(this.zeroMovementSpeed);
      DOVirtual.DelayedCall(this.UseTime, (TweenCallback) (() =>
      {
        if (this.buildingPortal)
          this.HandleBuildingPortal();
        else if (this._isManHole)
        {
          this._manHoleAnimator.Play("Tremble");
          DOVirtual.DelayedCall(1.8f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(this._teleportDestination, this.sceneToLoadString, onLoad: onSceneLoad, fadeType: this.fadeType)));
        }
        else if (this._isDLCRoom)
        {
          if (Player.Instance.currentScene != "")
          {
            this._dlcPortalAnimator.Play("Use");
            DOVirtual.DelayedCall(1.3f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(Player.Instance.currentPosition, Player.Instance.currentScene, fadeType: this.fadeType)));
          }
          else
          {
            this._dlcPortalAnimator.Play("Use");
            DOVirtual.DelayedCall(1.3f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(this._teleportDestination, this.sceneToLoadString, onLoad: onSceneLoad, fadeType: this.fadeType)));
          }
        }
        else
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(this._teleportDestination, this.sceneToLoadString, onLoad: onSceneLoad, fadeType: this.fadeType);
        ScenePortalSpot.playerHouseNumber = this.playerHouseNumberToSetTo;
        Player.Instance.overrideFacingDirection = false;
        Player.Instance.moveSpeedMultipliers.Remove(this.zeroMovementSpeed);
      }));
      this.canUse = false;
      this.OnChangescene();
    }
  }

  protected virtual void OnChangescene()
  {
    UnityAction onChangeScene = this.onChangeScene;
    if (onChangeScene == null)
      return;
    onChangeScene();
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

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(0.5f + this.interactionOffset.x, this.interactionOffset.y - 1f, -1f - this.interactionOffset.y) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.enterOverrideText.IsNullOrWhitespace() ? ScriptLocalization.Enter : LocalizeText.TranslateText(this.enterOverrideTextKey, this.enterOverrideText)
        },
        canInteract = !this.collider.isTrigger && !Cutscene.Active && !Cutscene.WithinMultipartCutscene
      };
    }
  }
}
