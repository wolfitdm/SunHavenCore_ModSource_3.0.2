// Decompiled with JetBrains decompiler
// Type: Wish.FerrisWheel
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

#nullable disable
namespace Wish;

public class FerrisWheel : Cutscene
{
  [Header("Ferris Wheel Objects")]
  public static FerrisWheel Instance;
  public GameObject PlayerTarget;
  [SerializeField]
  private Transform wheel;
  [SerializeField]
  private Transform ghost;
  [SerializeField]
  private List<Transform> seats;
  [SerializeField]
  private List<Transform> playerSeats;
  [SerializeField]
  public GameObject[] FerrisWheelCams;
  [SerializeField]
  private float revolutionDuration;
  [SerializeField]
  private Transform playerSpawn;
  private GameObject graphicsClone;
  private int seatNumber;
  private int playerSeat;
  private int rideCost;
  private bool readyToStop;
  private bool playerWantsToRide;
  private bool playerWantsToExit;
  public TextAsset _cyclesText;
  private string[] cycles;
  private string currentCycle;
  [SerializeField]
  private List<int> totalCycles;
  private string NPC;

  protected void Awake()
  {
    FerrisWheel.Instance = this;
    this.NPC = "Zuri";
    this.ghost.transform.localPosition = new Vector3(this.ghost.transform.localPosition.x, this.ghost.transform.localPosition.y - 0.125f, this.ghost.transform.localPosition.z + 0.125f);
    this.ghost.DOMove(new Vector3(0.0f, 0.25f, -0.25f), 2f).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(-1, LoopType.Yoyo).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine);
    this.WheelMovement();
    this.cycles = this._cyclesText.text.Split(':', StringSplitOptions.None);
    this.PopulateTotalCycles();
    this.rideCost = 15;
  }

  private void LateUpdate()
  {
    foreach (Transform seat in this.seats)
      seat.eulerAngles = new Vector3(-45f, 0.0f, 0.0f);
  }

  private new void Update()
  {
    if (this.playerWantsToRide && this.readyToStop)
      this.StartCoroutine(this.EnterFerrisWheel());
    if (!this.playerWantsToExit)
      return;
    this.StartCoroutine(this.ExitFerrisWheel());
  }

  public void InteractWithFerrisWheel()
  {
    this.StopAllCoroutines();
    this.StartCoroutine(this.IntroDialogue());
  }

  private IEnumerator IntroDialogue()
  {
    FerrisWheel ferrisWheel = this;
    if (!ferrisWheel.playerWantsToRide)
    {
      DialogueController.Instance.SetDefaultBox(ferrisWheel.NPC);
      bool hasEnough = false;
      bool ride = false;
      string str;
      if (GameSave.Tickets < ferrisWheel.rideCost)
      {
        str = $"<color=\"red\"><b>(-{ferrisWheel.rideCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> Yes please!</color>";
        hasEnough = false;
      }
      else
      {
        str = $"<b>(-{ferrisWheel.rideCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> Yes please!";
        hasEnough = true;
      }
      yield return (object) ferrisWheel.DialogueSingle("You wanna go 'round the wheel?", new List<(string, UnityAction)>()
      {
        (str, (UnityAction) (() =>
        {
          if (hasEnough)
            ride = true;
          else
            this.StartCoroutine(this.NotEnoughTickets());
        })),
        ("Not now.", (UnityAction) (() => ride = false))
      }, true);
      if (ride)
      {
        yield return (object) ferrisWheel.DialogueSingleNoResponse("All right, step up into the cart.", true);
        ferrisWheel.playerWantsToRide = true;
      }
      else
      {
        yield return (object) ferrisWheel.DialogueSingleNoResponse("Boooo.[]I'm not making ghost sounds, I'm booing you for being boring.", true);
        PlayerInput.EnableInput("ferriswheel");
      }
    }
  }

  private IEnumerator NotEnoughTickets()
  {
    FerrisWheel ferrisWheel = this;
    DialogueController.Instance.SetDefaultBox();
    yield return (object) ferrisWheel.DialogueSingle("What's this, no tickets? I can't let you go 'round if you have no tickets!", new List<(string, UnityAction)>()
    {
      ("See ya!", (UnityAction) (() => PlayerInput.EnableInput("ferriswheel")))
    }, true);
  }

  private IEnumerator EnterFerrisWheel()
  {
    Player.Instance.UnMount();
    Player.Instance.SetPosition((Vector3) new Vector2(this.PlayerTarget.transform.position.x, this.PlayerTarget.transform.position.y));
    PlayerInput.DisableInput("ferriswheel");
    Cutscene.Active = true;
    UIHandler.Instance.HideAllUI();
    this.playerWantsToRide = false;
    this.StopWheel();
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(2f);
    Player.Instance.facingDirection = Direction.South;
    this.graphicsClone = UnityEngine.Object.Instantiate<GameObject>(Player.Instance.playerGraphics);
    Player.Instance.SetPosition(new Vector3(225f, 195f, 0.0f));
    Player.Instance.playerGraphics.SetActive(false);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.graphicsClone.transform.Find("UseItemContainer").gameObject);
    this.graphicsClone.transform.position = this.playerSeats[this.seatNumber].transform.position;
    this.graphicsClone.transform.SetParent(this.playerSeats[this.seatNumber]);
    Player.Instance.Camera.enabled = false;
    this.FerrisWheelCams[this.seatNumber].SetActive(true);
    this.playerSeat = this.seatNumber;
    Player.Instance.AddTicketsAndRegisterSource(-this.rideCost, 60002, 1, MoneySource.Exploration, showNotification: true);
    yield return (object) new WaitForSeconds(2f);
    this.StartWheel();
    yield return (object) new WaitForSeconds(5.8f);
    PlayerInput.EnableInput("ferriswheel");
    this.PickDialogue();
  }

  private IEnumerator ExitFerrisWheel()
  {
    FerrisWheel ferrisWheel = this;
    ferrisWheel.playerWantsToExit = false;
    PlayerInput.DisableInput("ferriswheel");
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(((Cutscene) ferrisWheel).Continue));
    yield return (object) ferrisWheel.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(ferrisWheel.playerSpawn.position.x, ferrisWheel.playerSpawn.position.y));
    Player.Instance.playerGraphics.SetActive(true);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.1f);
    Player.Instance.facingDirection = Direction.South;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) ferrisWheel.graphicsClone.gameObject);
    Player.Instance.Camera.enabled = true;
    for (int index = 0; index < ferrisWheel.FerrisWheelCams.Length; ++index)
      ferrisWheel.FerrisWheelCams[index].SetActive(false);
    PlayerInput.EnableInput("ferriswheel");
    UIHandler.Instance.ShowAllUI();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
  }

  private void PickDialogue()
  {
    if (this.totalCycles.Count == 0)
      this.PopulateTotalCycles();
    int index = UnityEngine.Random.Range(0, this.totalCycles.Count);
    int totalCycle = this.totalCycles[index];
    this.totalCycles.RemoveAt(index);
    if (totalCycle > 7)
    {
      switch (totalCycle)
      {
        case 8:
          this.StartCoroutine(this.ReflectionDialogueOne());
          break;
        case 9:
          this.StartCoroutine(this.ReflectionDialogueTwo());
          break;
        case 10:
          this.StartCoroutine(this.ReflectionDialogueThree());
          break;
      }
    }
    else
    {
      this.currentCycle = this.cycles[totalCycle];
      this.StartCoroutine(this.MiniStoryDialogue());
    }
  }

  private void PopulateTotalCycles()
  {
    for (int index = 10; index > 0; --index)
      this.totalCycles.Add(index);
  }

  private IEnumerator MiniStoryDialogue()
  {
    FerrisWheel ferrisWheel = this;
    DialogueController.Instance.SetDefaultBox();
    yield return (object) ferrisWheel.DialogueSingleNoResponse(ferrisWheel.currentCycle, false);
    yield return (object) new WaitForSeconds(1f);
    ferrisWheel.playerWantsToExit = true;
  }

  private IEnumerator ReflectionDialogueOne()
  {
    FerrisWheel ferrisWheel = this;
    DialogueController.Instance.SetDefaultBox();
    bool reward = false;
    yield return (object) ferrisWheel.DialogueSingleWithResponse("As the Ferris wheel lifts you above the skyline of the city, you reflect on your travels...[]... ... ...[]You find yourself recalling the first time you stood before Elios. You can remember...", new List<(string, UnityAction)>()
    {
      ("... how HUGE he was.", (UnityAction) null),
      ("... the importance of Elios's Blessing.", (UnityAction) (() => reward = true))
    }, new List<string>()
    {
      "Even though I knew it was a momentous occasion to stand before the Sun Dragon, all I could think about was how <i>large</i>  he was. It seems like somebody could have at least warned me, \"By the way, Elios is a big boy!\"",
      "When Elios passed his blessing onto me, I felt the magic surge inside myself. Like lightning in my veins, an unknown power instantly became part of my very being.[]Recalling the moment of Elios's mighty Blessing invigorates your spirit and you feel a new strength waking inside you."
    }, true);
    if (reward)
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Mana, 5f);
    yield return (object) new WaitForSeconds(1f);
    ferrisWheel.playerWantsToExit = true;
  }

  private IEnumerator ReflectionDialogueTwo()
  {
    FerrisWheel ferrisWheel = this;
    DialogueController.Instance.SetDefaultBox();
    bool reward = false;
    yield return (object) ferrisWheel.DialogueSingleWithResponse("As the Ferris wheel lifts you above the skyline of the city, you reflect on your travels...[]... ... ...[]You find yourself recalling the first time you came to Withergate... just getting into the city was a bit of tricky business. You recall feeling...", new List<(string, UnityAction)>()
    {
      ("... scared that the monsters would catch you.", (UnityAction) null),
      ("... excited at the prospect of such a grand city.", (UnityAction) (() => reward = true))
    }, new List<string>()
    {
      "Giving in to the rumors, I never forgot for a moment that this is the wicked City of Darkness. It's always better to be safe than sorry, so I kept my guard up the moment I set foot in Withergate's streets.",
      "Withergate was simply too dazzling to allow room for misguided fears. I never considered the threat of monsters even for a moment, I celebrated Withergate just the same as any of its monstrous inhabitants.[]Recalling your first steps into the city of monsters, you feel an overwhelming excitement for the all the adventures and new experiences still waiting to be explored."
    }, true);
    if (reward)
      Player.Instance.AddEXP(ProfessionType.Exploration, 50f);
    yield return (object) new WaitForSeconds(1f);
    ferrisWheel.playerWantsToExit = true;
  }

  private IEnumerator ReflectionDialogueThree()
  {
    FerrisWheel ferrisWheel = this;
    DialogueController.Instance.SetDefaultBox();
    bool rewardOne = false;
    bool rewardTwo = false;
    yield return (object) ferrisWheel.DialogueSingleWithResponse("As the Ferris wheel lifts you above the skyline of the city, you reflect on your travels and where they will take you...[]... ... ...[]You realize that a great fight against darkness looms on the horizon. Still, with the support of your community and the Sun Dragon himself, you can't help but feel...", new List<(string, UnityAction)>()
    {
      ("... like fighting the Moon Dragon doesn't have to be the only answer.", (UnityAction) (() => rewardOne = true)),
      ("... excited to face the Moon Dragon in battle.", (UnityAction) (() => rewardTwo = true))
    }, new List<string>()
    {
      "The concept of facing Dynus, the Moon Dragon, all by myself is... hard to imagine. Even if my path inevitably leads to Dynus, there must be a way to stop him without fighting.[]As you consider what sort of gifts or tribute could possibly win the Moon Dragon's favor, you notice a small bundle of tickets on the floor of the carriage.",
      "With my friends supporting me, nothing stands in my way that I can't face. To save my loved ones from the grasp of eternal darkness is all that matters. I <i>will</i>  defeat Dynus.[]As you think of all your friends and loved ones throughout all the lands you've traveled to, you feel a rekindled flame ignite inside of you. Dynus had better be prepared for a fight... because you certainly will be."
    }, true);
    if (rewardOne)
      Player.Instance.Inventory.AddItem(18012, 30, 0, true);
    if (rewardTwo)
      Player.Instance.AddEXP(ProfessionType.Combat, 50f);
    yield return (object) new WaitForSeconds(1f);
    ferrisWheel.playerWantsToExit = true;
  }

  public void EnterSeat(int seatNumb)
  {
    this.readyToStop = true;
    this.seatNumber = seatNumb;
  }

  public void ExitSeat() => this.readyToStop = false;

  private void WheelMovement()
  {
    this.wheel.DORotate(new Vector3(0.0f, 0.0f, 360f), this.revolutionDuration, RotateMode.FastBeyond360).SetRelative<TweenerCore<Quaternion, Vector3, QuaternionOptions>>().SetEase<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(Ease.Linear).SetLoops<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(-1);
  }

  private void StopWheel()
  {
    this.revolutionDuration = 0.0f;
    this.WheelMovement();
  }

  private void StartWheel()
  {
    this.revolutionDuration = 26f;
    this.WheelMovement();
  }
}
