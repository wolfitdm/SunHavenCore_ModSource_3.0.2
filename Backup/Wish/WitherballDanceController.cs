// Decompiled with JetBrains decompiler
// Type: Wish.WitherballDanceController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WitherballDanceController : MonoBehaviour
{
  public static WitherballDanceController Instance;
  [SerializeField]
  private WitherballLeaveEventCutscene leaveCutscene;
  public CinematicCamera CinCam;
  private bool isDancing;
  private bool pauseDancing;
  private bool isInDialogue;
  [SerializeField]
  private float danceTimer;
  [SerializeField]
  private float danceLength;
  private List<int> usedEmotes = new List<int>();
  private List<int> usedDanceMoves = new List<int>();
  [SerializeField]
  private GameObject danceCavasGO;
  [SerializeField]
  private GameObject danceKeyGO;
  [SerializeField]
  private TextMeshProUGUI danceKeyText;
  [SerializeField]
  private GameObject danceButtonGO;
  [SerializeField]
  private TextMeshProUGUI danceButtonText;
  private string danceKeybind;

  private void Awake() => WitherballDanceController.Instance = this;

  private void OnEnable()
  {
    UIHandler.OnInventoryOpened += new UnityAction(this.PauseDancing);
    UIHandler.OnInventoryClosed += new UnityAction(this.ResumeDancing);
  }

  private void OnDisable()
  {
    UIHandler.OnInventoryOpened -= new UnityAction(this.PauseDancing);
    UIHandler.OnInventoryClosed -= new UnityAction(this.ResumeDancing);
  }

  private void PauseDancing() => this.pauseDancing = true;

  private void ResumeDancing() => this.pauseDancing = false;

  public void Update()
  {
    if (!this.isDancing)
      return;
    this.UpdateDanceKeybind();
    if (!this.pauseDancing)
    {
      this.danceTimer += Time.deltaTime;
      if ((double) this.danceTimer >= (double) this.danceLength)
      {
        this.danceTimer = 0.0f;
        this.CheckIfDoneDancing();
      }
    }
    bool flag = !this.pauseDancing && !this.isInDialogue;
    this.danceCavasGO.SetActive(flag);
    if (!(PlayerInput.GetButtonDown(Button.Interact) & flag))
      return;
    this.PerformRandomEmote();
    this.PerformRandomDanceMove();
  }

  private void UpdateDanceKeybind()
  {
    this.danceKeybind = JoystickGlyphs.GetControllerGlyph("Interact");
    if (!MouseVisualManager.UsingController)
    {
      this.danceKeyGO.SetActive(true);
      this.danceButtonGO.SetActive(false);
      this.danceKeyText.text = $"<Style=\"KeyPress\">{this.danceKeybind}</style>";
    }
    else
    {
      this.danceKeyGO.SetActive(false);
      this.danceButtonGO.SetActive(true);
      this.danceButtonText.text = $"<Style=\"KeyPress\">{this.danceKeybind}</style>";
    }
  }

  public void StartDance()
  {
    Player.Instance.HidePetGraphics();
    this.isDancing = true;
    this.pauseDancing = false;
    this.isInDialogue = false;
    this.danceTimer = 0.0f;
    DOVirtual.DelayedCall(0.2f, (TweenCallback) (() => Cutscene.Active = true));
  }

  public void EndDance()
  {
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    this.isDancing = false;
    this.pauseDancing = true;
    this.isInDialogue = false;
    this.danceTimer = 0.0f;
    this.danceCavasGO.SetActive(false);
    this.leaveCutscene.Begin();
  }

  private void CheckIfDoneDancing()
  {
    this.pauseDancing = true;
    this.isInDialogue = true;
    this.danceCavasGO.SetActive(false);
    DialogueController.Instance.SetDefaultBox((string) null);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Witherball_Dancing_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Dancing_R1),
            action = (UnityAction) (() =>
            {
              this.danceTimer = 0.0f;
              this.pauseDancing = false;
              this.isInDialogue = false;
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ReadyToLeave),
            action = (UnityAction) (() => this.EndDance())
          }
        }
      }
    }, animateOnComplete: false);
  }

  private void PerformRandomEmote()
  {
    if (this.usedEmotes.Count >= 4)
      this.usedEmotes.Clear();
    int num;
    do
    {
      num = Random.Range(0, 4);
    }
    while (this.usedEmotes.Contains(num));
    this.usedEmotes.Add(num);
    switch (num)
    {
      case 0:
        Player.Instance.Emote((byte) 1);
        break;
      case 1:
        Player.Instance.Emote((byte) 5);
        break;
      case 2:
        Player.Instance.Emote((byte) 5);
        break;
      case 3:
        Player.Instance.Emote((byte) 7);
        break;
    }
  }

  private void PerformRandomDanceMove()
  {
    if (this.usedDanceMoves.Count >= 5)
      this.usedDanceMoves.Clear();
    int num;
    do
    {
      num = Random.Range(0, 5);
    }
    while (this.usedDanceMoves.Contains(num));
    this.usedDanceMoves.Add(num);
    this.pauseDancing = true;
    switch (num)
    {
      case 0:
        this.LiftArms();
        DOVirtual.DelayedCall(0.4f, (TweenCallback) (() => this.PutArmsDown())).OnComplete<Tween>((TweenCallback) (() =>
        {
          this.PutArmsDown();
          this.pauseDancing = false;
        }));
        break;
      case 1:
        this.StartCoroutine(this.LiftArmsAndSpin());
        break;
      case 2:
        Player.Instance.JumpRopeJump(0.75f);
        DOVirtual.DelayedCall(0.2f, (TweenCallback) (() => this.pauseDancing = false));
        break;
      case 3:
        this.MoveSideToSide();
        break;
      case 4:
        this.MoveUpAndDown();
        break;
    }
  }

  private void LiftArms()
  {
    Player.Instance.SetPlayerAnimation(new PlayerAnimation()
    {
      facingDirection = Player.Instance.facingDirection,
      hideUseItem = true,
      hold = WeaponHold.NoGrip,
      swing = SwingAnimation.SpellCharge
    });
  }

  private void PutArmsDown() => Player.Instance.CancelPlayerAnimation();

  private void MoveSideToSide()
  {
    Direction direction = Player.Instance.facingDirection;
    Vector3 position = Player.Instance.transform.position;
    Player instance = Player.Instance;
    List<PathDescription> path = new List<PathDescription>();
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(position.x + 0.5f, position.y, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(position.x, position.y, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(position.x - 0.5f, position.y, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(position.x, position.y, 0.0f)
    });
    UnityAction onComplete = (UnityAction) (() =>
    {
      Player.Instance.facingDirection = direction;
      this.pauseDancing = false;
    });
    instance.SetFullPath(path, 2.1f, onComplete);
  }

  private void MoveUpAndDown()
  {
    Direction direction = Player.Instance.facingDirection;
    Vector3 position = Player.Instance.transform.position;
    Player instance = Player.Instance;
    List<PathDescription> path = new List<PathDescription>();
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(position.x, position.y + 0.5f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(position.x, position.y, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(position.x, position.y - 0.5f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(position.x, position.y, 0.0f)
    });
    UnityAction onComplete = (UnityAction) (() =>
    {
      Player.Instance.facingDirection = direction;
      this.pauseDancing = false;
    });
    instance.SetFullPath(path, 2.1f, onComplete);
  }

  private IEnumerator LiftArmsAndSpin()
  {
    Direction direction = Player.Instance.facingDirection;
    yield return (object) new WaitForSeconds(0.4f);
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.4f);
    switch (direction)
    {
      case Direction.North:
        Player.Instance.facingDirection = Direction.South;
        break;
      case Direction.South:
        Player.Instance.facingDirection = Direction.North;
        break;
    }
    this.LiftArms();
    yield return (object) new WaitForSeconds(0.4f);
    this.PutArmsDown();
    yield return (object) new WaitForSeconds(0.4f);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.4f);
    Player.Instance.facingDirection = direction;
    this.LiftArms();
    yield return (object) new WaitForSeconds(0.4f);
    this.PutArmsDown();
    this.pauseDancing = false;
  }
}
