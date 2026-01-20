// Decompiled with JetBrains decompiler
// Type: Wish.Cart
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Cart : Decoration, IInteractable
{
  public static int currentRoom;
  public static string rewardRoom;
  [Header("Minecart Settings")]
  [SerializeField]
  private Transform _leftOpen;
  [SerializeField]
  private Transform _leftClosed;
  [SerializeField]
  private Transform _rightOpen;
  [SerializeField]
  private Transform _rightClosed;
  [SerializeField]
  private Transform _seat;
  [SerializeField]
  private Transform _sparks;
  [SerializeField]
  private SpriteRenderer _glow;
  [SerializeField]
  private Animator _wheelAnimator;
  [SerializeField]
  private bool _withergate;
  [SerializeField]
  private bool _infinite;
  [SerializeField]
  private float _distance = 30f;
  [SerializeField]
  private bool _up = true;
  [SerializeField]
  private bool _leftDoor = true;
  [SerializeField]
  private GameObject canvas;
  [SerializeField]
  private GameObject panel;
  [SerializeField]
  private List<UnityEngine.UI.Button> buttons;
  [SerializeField]
  private List<UnityEngine.UI.Button> rewardButtons;
  [SerializeField]
  private UnityEngine.UI.Button previousButton;
  [SerializeField]
  private ScenePortalSpot nextScenePortal;
  [SerializeField]
  private ScenePortalSpot prevScenePortal;
  [SerializeField]
  private TextMeshProUGUI currentFloorTMP;
  [SerializeField]
  private Transform _cartImage;
  [SerializeField]
  private Sprite _lockedButtonSprite;
  [SerializeField]
  private Sprite _unlockedButtonSprite;
  [SerializeField]
  private Sprite _lockedTreasureRoomSprite;
  [SerializeField]
  private Sprite _unlockedTreasureRoomSprite;
  [Header("Sounds")]
  [SerializeField]
  private AudioClip cartOpenSound;
  [SerializeField]
  private AudioClip cartCloseSound;
  [SerializeField]
  private AudioClip cartStopSound;
  [SerializeField]
  private AudioClip cartMovingSound;
  private bool _rolling;
  private int _iteration;
  private List<Tween> _tweensToKill = new List<Tween>();
  private AudioSource ongGoingCartMovingSound;

  public bool GoingNorth => this._up;

  public Transform Transform => this.transform;

  protected override void Awake()
  {
    base.Awake();
    this._sparks.gameObject.SetActive(false);
    this._seat.SetParent(this._leftDoor ? this._leftClosed : this._rightClosed);
    this._leftOpen.gameObject.SetActive(this._leftDoor);
    this._leftClosed.gameObject.SetActive(false);
    this._rightOpen.gameObject.SetActive(!this._leftDoor);
    this._rightClosed.gameObject.SetActive(false);
    this._glow.color = new Color(1f, 1f, 1f, 0.0f);
    this._wheelAnimator.SetFloat("SpinSpeed", 0.0f);
    this.canvas.SetActive(false);
    if ((bool) (UnityEngine.Object) this.nextScenePortal)
      this.nextScenePortal.fadeType = SceneFadeType.Fade;
    if (!(bool) (UnityEngine.Object) this.prevScenePortal)
      return;
    this.prevScenePortal.fadeType = SceneFadeType.Fade;
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    this.EndMinecartSound();
    foreach (Tween t in this._tweensToKill)
      t.Kill();
    if (!this._rolling)
      return;
    this.ExitCart();
  }

  protected virtual void Update()
  {
    if (!this._rolling || !(bool) (UnityEngine.Object) this.player)
      return;
    this.player.SetPosition(new Vector3(this._seat.transform.position.x, this._seat.transform.position.y, 0.0f));
    this.player.facingDirection = this._up ? Direction.North : Direction.South;
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (this._withergate && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarMining") && !Player.Instance.Inventory.HasEnough(1257, 1))
    {
      DialogueController.Instance.SetDefaultBox();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.LostKeyRequirement
        }
      });
    }
    else
    {
      int minesOffset = this._withergate ? 50 : 0;
      for (int index1 = 0; index1 < this.buttons.Count; ++index1)
      {
        UnityEngine.UI.Button button = this.buttons[index1];
        SceneSettings currentSceneSettings = SceneSettingsManager.Instance.GetCurrentSceneSettings;
        if ((currentSceneSettings != null ? (currentSceneSettings.mapType == MapType.Mine ? 1 : 0) : 0) != 0 && Cart.currentRoom == index1 + 1 + minesOffset && Cart.rewardRoom.IsNullOrWhitespace())
          button.interactable = false;
        else if (index1 % 10 == 0 && index1 != 0)
          button.interactable = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld($"minesUnlock{(index1 + minesOffset).ToString()}A") && (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + (index1 + minesOffset).ToString()) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlockTemp" + (index1 + minesOffset).ToString()));
        else
          button.interactable = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + (index1 + minesOffset).ToString()) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlockTemp" + (index1 + minesOffset).ToString()) || index1 == 0;
        if (button.interactable)
        {
          button.image.sprite = this._unlockedButtonSprite;
          button.transform.GetChild(0).gameObject.SetActive(true);
        }
        else
        {
          button.image.sprite = this._lockedButtonSprite;
          button.transform.GetChild(0).gameObject.SetActive(false);
        }
        int index = index1;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener((UnityAction) (() =>
        {
          Player.Instance.UnMount();
          int room = index + 1 + minesOffset;
          if ((room > Cart.currentRoom || (UnityEngine.Object) this.prevScenePortal == (UnityEngine.Object) null) && (bool) (UnityEngine.Object) this.nextScenePortal)
          {
            Debug.Log((object) $"[Mine Cart] Going to floor {room}, from floor {Cart.currentRoom}");
            this.StartRideNorth($"{(this._withergate ? "Glorite" : "")}Mines{(index + 1).ToString()}", room);
          }
          else
          {
            if (room > Cart.currentRoom && !((UnityEngine.Object) this.nextScenePortal == (UnityEngine.Object) null) || !(bool) (UnityEngine.Object) this.prevScenePortal)
              return;
            Debug.Log((object) $"[Mine Cart] Going to floor {room}, from floor {Cart.currentRoom}");
            this.StartRideSouth($"{(this._withergate ? "Glorite" : "")}Mines{(index + 1).ToString()}", room);
          }
        }));
      }
      for (int index2 = 0; index2 < this.rewardButtons.Count; ++index2)
      {
        UnityEngine.UI.Button rewardButton = this.rewardButtons[index2];
        SceneSettings currentSceneSettings = SceneSettingsManager.Instance.GetCurrentSceneSettings;
        if ((currentSceneSettings != null ? (currentSceneSettings.mapType == MapType.Mine ? 1 : 0) : 0) != 0 && Cart.currentRoom == (index2 + 1) * 10 && !Cart.rewardRoom.IsNullOrWhitespace())
          rewardButton.interactable = false;
        else
          rewardButton.interactable = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + ((index2 + 1) * 10).ToString()) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlockTemp" + ((index2 + 1) * 10).ToString());
        if (rewardButton.interactable)
        {
          rewardButton.image.sprite = this._unlockedTreasureRoomSprite;
          rewardButton.transform.GetChild(0).gameObject.SetActive(true);
        }
        else
        {
          rewardButton.image.sprite = this._lockedTreasureRoomSprite;
          rewardButton.transform.GetChild(0).gameObject.SetActive(false);
        }
        int index = index2;
        rewardButton.onClick.RemoveAllListeners();
        rewardButton.onClick.AddListener((UnityAction) (() =>
        {
          if (index == this.rewardButtons.Count - 1)
          {
            this.StartRideNorth("MineBoss");
          }
          else
          {
            if ((index + 1) * 10 >= Cart.currentRoom)
              this.StartRideNorth($"{(this._withergate ? "Glorite" : "")}Mines{((index + 1) * 10).ToString()}A", (index + 1) * 10);
            if ((index + 1) * 10 >= Cart.currentRoom)
              return;
            this.StartRideSouth($"{(this._withergate ? "Glorite" : "")}Mines{((index + 1) * 10).ToString()}A", (index + 1) * 10);
          }
        }));
      }
      this.previousButton.interactable = !ScenePortalManager.ActiveSceneName.Equals("Quarry") && !ScenePortalManager.ActiveSceneName.Equals("DynusAltar");
      if (Cart.currentRoom == 0)
        this.currentFloorTMP.text = this._withergate ? $"{ScriptLocalization.CurrentFloor}: </b></i>{ScriptLocalization.Altars}" : "Current Floor: </b></i>" + ScriptLocalization.Quarry;
      else if (Cart.rewardRoom.IsNullOrWhitespace())
        this.currentFloorTMP.text = $"{ScriptLocalization.CurrentFloor}: </b></i>{(Cart.currentRoom - minesOffset).ToString()}{Cart.rewardRoom}";
      else
        this.currentFloorTMP.text = $"{ScriptLocalization.CurrentFloor}: </b></i>{ScriptLocalization.Tooltips_Treasure_Title} {(Cart.currentRoom / 10).ToString()}";
      UIHandler.Instance.OpenUI(this.panel, this.panel.transform.parent);
      this.DelayOneFrame((Action) (() =>
      {
        if (this.previousButton.interactable)
        {
          if (!Cart.rewardRoom.IsNullOrWhitespace())
            this._cartImage.transform.position = this.rewardButtons[Cart.currentRoom / 10 - 1].transform.position;
          else
            this._cartImage.transform.position = this.buttons[Cart.currentRoom - 1 - (this._withergate ? 50 : 0)].transform.position;
        }
        else
          this._cartImage.transform.position = this.previousButton.transform.position;
      }));
    }
  }

  public void EndInteract(int interactType) => UIHandler.Instance.CloseExternalUI(this.panel);

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public new InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(0.0f, -1f, -1f),
        interactionText = new List<string>()
        {
          ScriptLocalization.Enter
        },
        canInteract = !this._rolling
      };
    }
  }

  public void StartRideNorth(string scene, int room)
  {
    Cart.currentRoom = room;
    this.StartRideNorth(scene);
  }

  public void StartRideNorth(string scene)
  {
    this.nextScenePortal.SetScene(scene);
    this.StartRide((Vector2) (this.transform.position + new Vector3(0.25f, 0.0f)), (Vector2) (this.transform.position + new Vector3(0.25f, 20f)));
  }

  public void ExitToQuarry() => this.StartRideSouth("Quarry", 0);

  public void ExitToDynusAltar() => this.StartRideSouth("DynusAltar", 0);

  public void StartRideSouth(string scene, int room)
  {
    Cart.currentRoom = room;
    this.StartRideSouth(scene);
  }

  public void StartRideSouth(string scene)
  {
    this.prevScenePortal.SetScene(scene);
    this.StartRide((Vector2) (this.transform.position + new Vector3(0.25f, 0.0f)), (Vector2) (this.transform.position + new Vector3(0.25f, -20f)));
  }

  public void StartRideNorth()
  {
    this.StartRide((Vector2) (this.transform.position + new Vector3(0.25f, 0.0f)), (Vector2) (this.transform.position + new Vector3(0.25f, 20f)));
  }

  public void StartRideSouth()
  {
    this.StartRide((Vector2) (this.transform.position + new Vector3(0.25f, 0.0f)), (Vector2) (this.transform.position + new Vector3(0.25f, -20f)));
  }

  public void StartRide(Vector2 from, Vector2 to) => this.Ride(from, to, MinecartRide.Start);

  public void EndRide(Vector2 from, Vector2 to) => this.Ride(from, to, MinecartRide.Finish);

  public void Ride(Vector2 from, Vector2 to, MinecartRide start)
  {
    if (this._rolling)
      return;
    Ease ease = Ease.InQuad;
    switch (start)
    {
      case MinecartRide.Start:
        ease = Ease.InQuad;
        break;
      case MinecartRide.Finish:
        ease = Ease.OutQuad;
        break;
      case MinecartRide.Constant:
        ease = Ease.Linear;
        break;
    }
    this.transform.position = new Vector3(from.x - 0.25f, from.y, this.transform.position.z);
    this.PutPlayerInMinecart();
    float y = to.y - from.y;
    float num = Mathf.Abs(y / 3f);
    DOVirtual.DelayedCall(num - 1f, (TweenCallback) (() => AudioManager.Instance.PlayOneShot(this.cartStopSound, this.transform.position, 0.65f)), false);
    DOVirtual.DelayedCall(num, new TweenCallback(this.ExitCart), false);
    this.player.facingDirection = (double) y > 0.0 ? Direction.North : Direction.South;
    this._up = (double) y > 0.0;
    this.transform.DOMove(new Vector3(0.0f, y, 0.0f), num).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ease).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    this._rolling = true;
    this._leftOpen.gameObject.SetActive(false);
    this._leftClosed.gameObject.SetActive(this._leftDoor);
    this._rightOpen.gameObject.SetActive(false);
    this._rightClosed.gameObject.SetActive(!this._leftDoor);
    AudioManager.Instance.PlayOneShot(this.cartCloseSound, this.transform.position, 0.5f);
    this.ongGoingCartMovingSound = AudioManager.Instance.PlayAudioDontDestroy(this.cartMovingSound, 0.5f).GetComponent<AudioSource>();
    this.GetComponent<Animator>().SetBool("On", true);
    LightFlicker _flicker = this._sparks.GetComponentInChildren<LightFlicker>();
    if (start == MinecartRide.Start || start == MinecartRide.Constant)
    {
      this._sparks.gameObject.SetActive(false);
      DOVirtual.DelayedCall(1f, (TweenCallback) (() => this._sparks.gameObject.SetActive(true)));
      this._tweensToKill.Add((Tween) DOTween.ToAlpha((DOGetter<Color>) (() => this._glow.color), (DOSetter<Color>) (x => this._glow.color = x), 0.8f, 3f).SetDelay<TweenerCore<Color, Color, ColorOptions>>(0.5f));
      this._tweensToKill.Add((Tween) DOVirtual.Float(0.0f, 1f, 3f, (TweenCallback<float>) (x =>
      {
        this._wheelAnimator.SetFloat("SpinSpeed", x);
        this.ongGoingCartMovingSound.volume = x * 0.5f * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
      })).SetDelay<Tweener>(0.2f));
      this._tweensToKill.Add((Tween) DOVirtual.Float(-1f, 1.2f, 3f, (TweenCallback<float>) (x => _flicker.SetIntensity(x))).SetDelay<Tweener>(0.5f));
    }
    else
    {
      this._glow.color = new Color(1f, 1f, 1f, 0.8f);
      this._wheelAnimator.SetFloat("SpinSpeed", 1f);
      _flicker.SetIntensity(1.2f);
      this._sparks.gameObject.SetActive(true);
      DOVirtual.DelayedCall(num - 0.6f, (TweenCallback) (() => this._sparks.gameObject.SetActive(false)));
      float duration = Mathf.Min(3f, num);
      this._tweensToKill.Add((Tween) DOTween.ToAlpha((DOGetter<Color>) (() => this._glow.color), (DOSetter<Color>) (x => this._glow.color = x), 0.0f, 3f).SetDelay<TweenerCore<Color, Color, ColorOptions>>(num - duration));
      this._tweensToKill.Add((Tween) DOVirtual.Float(1f, 0.0f, duration, (TweenCallback<float>) (x =>
      {
        this._wheelAnimator.SetFloat("SpinSpeed", x);
        this.ongGoingCartMovingSound.volume = x * 0.5f * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
      })).SetDelay<Tweener>(num - duration));
      this._tweensToKill.Add((Tween) DOVirtual.Float(1.2f, -1f, duration, (TweenCallback<float>) (x => _flicker.SetIntensity(x))).SetDelay<Tweener>(num - duration));
    }
    ++this._iteration;
  }

  public void ExitCart()
  {
    Player instance = Player.Instance;
    if (!(bool) (UnityEngine.Object) instance)
      return;
    this.UnParentCart();
    instance.transform.position = this._seat.position + (this._leftDoor ? Vector3.left : Vector3.right) * 1.25f;
    this._leftOpen.gameObject.SetActive(this._leftDoor);
    this._leftClosed.gameObject.SetActive(false);
    this._rightOpen.gameObject.SetActive(!this._leftDoor);
    this._rightClosed.gameObject.SetActive(false);
    AudioManager.Instance.PlayOneShot(this.cartOpenSound, this.transform.position, 0.8f);
    this.EndMinecartSound();
    this.GetComponent<Animator>().SetBool("On", false);
    if (this._iteration == 2)
      this._iteration = 0;
    if (!ScenePortalManager.ActiveSceneName.Equals(ScriptLocalization.Quarry))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_ExitingMines_Title, ScriptLocalization.Tooltips_ExitingMines_Text, new List<(Transform, Vector3, Direction)>(), 33, (UnityAction) (() => { }));
  }

  private void EndMinecartSound()
  {
    if (!(bool) (UnityEngine.Object) this.ongGoingCartMovingSound)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.ongGoingCartMovingSound.gameObject);
  }

  public void UnParentCart()
  {
    Player instance = Player.Instance;
    Player.Instance.transform.SetParent((Transform) null);
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) Player.Instance.gameObject);
    instance.MineCart = (Cart) null;
    Player.Instance.RemovePauseObject("cart");
    instance.overrideFacingDirection = false;
    this._rolling = false;
  }

  private void PutPlayerInMinecart()
  {
    UIHandler.Instance.CloseExternalUI(this.panel);
    this.player = Player.Instance;
    this.player.overrideFacingDirection = true;
    this.player.MineCart = this;
    this.player.SetPosition(this._seat.transform.position);
    this.player.transform.SetParent(this._seat);
    Player.Instance.AddPauseObject("cart");
  }
}
