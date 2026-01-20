// Decompiled with JetBrains decompiler
// Type: Wish.PetFestPetRace
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class PetFestPetRace : MonoBehaviour
{
  public static PetFestPetRace Instance;
  private string playersPet;
  public bool IsRaceStarted;
  private bool roundFailed;
  private int switchToController;
  public string PlayerPetName;
  [Header("Inactivity Timer")]
  [SerializeField]
  private float inactivityTimer;
  [SerializeField]
  private float inactivityThreshold;
  [SerializeField]
  private float lastPlaceTimer;
  public bool IsPlayerInLastPlace;
  [Header("Key Sequence Objects")]
  public KeyCode[] keySequence;
  [SerializeField]
  private int curKeyIndex;
  [SerializeField]
  private GameObject keyObjects;
  [SerializeField]
  private TextMeshProUGUI[] keyTexts;
  [Header("Button Sequence Objects")]
  public string[] buttonSequence;
  [SerializeField]
  private int curBtnIndex;
  [SerializeField]
  private GameObject buttonObjects;
  [SerializeField]
  private TextMeshProUGUI[] buttonTexts;
  [SerializeField]
  private Image[] buttonGlowImgs;
  [Header("Pet Animation Controllers")]
  [SerializeField]
  private RuntimeAnimatorController blitzController;
  [SerializeField]
  private RuntimeAnimatorController zippsController;
  [SerializeField]
  private RuntimeAnimatorController dashieController;
  [SerializeField]
  private RuntimeAnimatorController milesController;
  [Header("Other")]
  [SerializeField]
  private GameObject cinCam;
  public GameObject petGO;
  [SerializeField]
  private BoxCollider2D[] eggCol;
  [SerializeField]
  private PetFestNPCPet[] npcPets;
  public List<float> npcTimes;
  public MainMusic miniGameMusic;
  public MainMusic mainMusic;
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  private void Awake()
  {
    PetFestPetRace.Instance = this;
    this.lastPlaceTimer = 7f;
    this.ToggleEggColliders(false);
  }

  private void Update() => this.RaceSequence();

  public void SetUpGame()
  {
    this.ChangeMusic(this.miniGameMusic);
    this.petGO.SetActive(true);
    List<string> list = new List<string>()
    {
      "Blitz",
      "Zipps",
      "Dashie",
      "Miles"
    };
    switch (this.PlayerPetName)
    {
      case "Blitz":
        PetFestPlayerPet.Instance.SetPetAnimator(this.blitzController);
        list.Remove("Blitz");
        break;
      case "Zipps":
        PetFestPlayerPet.Instance.SetPetAnimator(this.zippsController);
        list.Remove("Zipps");
        break;
      case "Dashie":
        PetFestPlayerPet.Instance.SetPetAnimator(this.dashieController);
        list.Remove("Dashie");
        break;
      case "Miles":
        PetFestPlayerPet.Instance.SetPetAnimator(this.milesController);
        list.Remove("Miles");
        break;
    }
    list.Shuffle<string>();
    this.npcTimes.Shuffle<float>();
    for (int index = 0; index < this.npcPets.Length; ++index)
    {
      switch (list[index])
      {
        case "Blitz":
          this.npcPets[index].SetNPCPet(this.blitzController, this.npcTimes[index]);
          break;
        case "Zipps":
          this.npcPets[index].SetNPCPet(this.zippsController, this.npcTimes[index]);
          break;
        case "Dashie":
          this.npcPets[index].SetNPCPet(this.dashieController, this.npcTimes[index]);
          break;
        case "Miles":
          this.npcPets[index].SetNPCPet(this.milesController, this.npcTimes[index]);
          break;
      }
    }
  }

  public void StartRace()
  {
    Cutscene.Active = true;
    Player.Instance.facingDirection = Direction.East;
    UIHandler.Instance.HideAllUI();
    this.keySequence = this.GenerateRandomKeySequence();
    this.buttonSequence = this.GenerateRandomButtonSequence();
    this.IsRaceStarted = true;
    this.curKeyIndex = 0;
    this.curBtnIndex = 0;
  }

  private void ChangeMusic(MainMusic music)
  {
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 2f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      Object.Instantiate<MainMusic>(music);
    }));
  }

  private void RaceSequence()
  {
    if (this.IsRaceStarted && !PetFestPlayerPet.Instance.PlayerPetReachedFinishLine)
    {
      if (!MouseVisualManager.UsingController)
      {
        this.switchToController = 0;
        this.keyObjects.SetActive(true);
        this.buttonObjects.SetActive(false);
        if (this.keySequence != null && !this.roundFailed)
        {
          if (Input.GetKeyDown(this.keySequence[this.curKeyIndex]))
          {
            this.ResetInactivityTimer();
            switch (this.keySequence[this.curKeyIndex].ToString())
            {
              case "UpArrow":
                this.keyTexts[this.curKeyIndex].text = "<sprite=\"up_arrow_green\" index=0>";
                break;
              case "DownArrow":
                this.keyTexts[this.curKeyIndex].text = "<sprite=\"down_arrow_green\" index=0>";
                break;
              case "LeftArrow":
                this.keyTexts[this.curKeyIndex].text = "<sprite=\"left_arrow_green\" index=0>";
                break;
              case "RightArrow":
                this.keyTexts[this.curKeyIndex].text = "<sprite=\"right_arrow_green\" index=0>";
                break;
            }
            ++this.curKeyIndex;
            if (this.curKeyIndex >= this.keySequence.Length)
            {
              Debug.Log((object) "Key Sequence completed! Move to the next challenge.");
              PetFestPlayerPet.Instance.IncreaseSpeed();
              this.keyObjects.transform.DOScale(Vector3.one * 1.1f, 0.2f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.keyObjects.transform.DOScale(Vector3.one, 0.2f)));
              this.curKeyIndex = 0;
              DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.keySequence = this.GenerateRandomKeySequence()));
            }
          }
          else if (Input.anyKeyDown && !Input.GetKeyDown(this.keySequence[this.curKeyIndex]))
          {
            Debug.Log((object) "Wrong key pressed! Restarting sequence.");
            this.roundFailed = true;
            switch (this.keySequence[this.curKeyIndex].ToString())
            {
              case "UpArrow":
                this.keyTexts[this.curKeyIndex].text = "<sprite=\"up_arrow_red\" index=0>";
                break;
              case "DownArrow":
                this.keyTexts[this.curKeyIndex].text = "<sprite=\"down_arrow_red\" index=0>";
                break;
              case "LeftArrow":
                this.keyTexts[this.curKeyIndex].text = "<sprite=\"left_arrow_red\" index=0>";
                break;
              case "RightArrow":
                this.keyTexts[this.curKeyIndex].text = "<sprite=\"right_arrow_red\" index=0>";
                break;
            }
            this.curKeyIndex = 0;
            PetFestPlayerPet.Instance.DecreaseSpeed(0.2f);
            DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.keySequence = this.GenerateRandomKeySequence()));
          }
        }
      }
      else
      {
        if (this.switchToController == 0)
        {
          DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.buttonSequence = this.GenerateRandomButtonSequence())).OnComplete<Tween>((TweenCallback) (() =>
          {
            this.keyObjects.SetActive(false);
            this.buttonObjects.SetActive(true);
          }));
          this.switchToController = 1;
        }
        if (this.buttonSequence != null && !this.roundFailed)
        {
          if (this.buttonSequence != null && PlayerInput.GetButtonDown(this.buttonSequence[this.curBtnIndex]))
          {
            this.ResetInactivityTimer();
            this.buttonGlowImgs[this.curBtnIndex].color = Color.green;
            ++this.curBtnIndex;
            if (this.curBtnIndex >= this.buttonSequence.Length)
            {
              Debug.Log((object) "Button Sequence completed! Move to the next challenge.");
              PetFestPlayerPet.Instance.IncreaseSpeed();
              this.buttonObjects.transform.DOScale(Vector3.one * 1.1f, 0.2f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.buttonObjects.transform.DOScale(Vector3.one, 0.2f)));
              this.curBtnIndex = 0;
              DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.buttonSequence = this.GenerateRandomButtonSequence()));
            }
          }
          else if (PlayerInput.GetAnyButtonDown() && !PlayerInput.GetButtonDown(this.buttonSequence[this.curBtnIndex]))
          {
            Debug.Log((object) "Wrong button pressed! Restarting sequence.");
            this.roundFailed = true;
            this.buttonGlowImgs[this.curBtnIndex].color = Color.red;
            this.curBtnIndex = 0;
            PetFestPlayerPet.Instance.DecreaseSpeed(0.1f);
            DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.buttonSequence = this.GenerateRandomButtonSequence()));
          }
        }
      }
      if ((double) this.inactivityTimer >= (double) this.inactivityThreshold)
      {
        PetFestPlayerPet.Instance.DecreaseSpeed(0.2f);
        this.ResetInactivityTimer();
      }
      else
        this.inactivityTimer += Time.deltaTime;
    }
    else
    {
      this.keyObjects.SetActive(false);
      this.buttonObjects.SetActive(false);
    }
    if (!PetFestController.Instance.AnneCompletedRace || !PetFestController.Instance.JunCompletedRace || !PetFestController.Instance.LuciaCompletedRace || PetFestPlayerPet.Instance.PlayerPetReachedFinishLine)
      return;
    this.lastPlaceTimer -= Time.deltaTime;
    if ((double) this.lastPlaceTimer > 0.0)
      return;
    PetFestPlayerPet.Instance.PlayerPetReachedFinishLine = true;
    this.IsPlayerInLastPlace = true;
  }

  public void DetermineRaceWinner()
  {
    this.ChangeMusic(this.mainMusic);
    float num = this.npcTimes.Min();
    if ((double) PetFestPlayerPet.Instance.PlayerTime <= (double) num)
    {
      PetFestController.Instance.IsPlayerGameWon = true;
    }
    else
    {
      PetFestController.Instance.IsPlayerGameWon = false;
      if ((double) this.npcPets[0].duration <= (double) num)
        PetFestController.Instance.AnneIsWinner = true;
      else if ((double) this.npcPets[1].duration <= (double) num)
      {
        PetFestController.Instance.JunIsWinner = true;
      }
      else
      {
        if ((double) this.npcPets[2].duration > (double) num)
          return;
        PetFestController.Instance.LuciaIsWinner = true;
      }
    }
  }

  private KeyCode[] GenerateRandomKeySequence()
  {
    KeyCode[] randomKeySequence = new KeyCode[4]
    {
      KeyCode.UpArrow,
      KeyCode.LeftArrow,
      KeyCode.DownArrow,
      KeyCode.RightArrow
    };
    for (int minInclusive = 0; minInclusive < randomKeySequence.Length; ++minInclusive)
    {
      KeyCode keyCode = randomKeySequence[minInclusive];
      int index = Random.Range(minInclusive, randomKeySequence.Length);
      randomKeySequence[minInclusive] = randomKeySequence[index];
      randomKeySequence[index] = keyCode;
      switch (randomKeySequence[minInclusive].ToString())
      {
        case "UpArrow":
          this.keyTexts[minInclusive].text = "<sprite=\"up_arrow_gray\" index=0>";
          break;
        case "DownArrow":
          this.keyTexts[minInclusive].text = "<sprite=\"down_arrow_gray\" index=0>";
          break;
        case "LeftArrow":
          this.keyTexts[minInclusive].text = "<sprite=\"left_arrow_gray\" index=0>";
          break;
        case "RightArrow":
          this.keyTexts[minInclusive].text = "<sprite=\"right_arrow_gray\" index=0>";
          break;
      }
    }
    this.roundFailed = false;
    return randomKeySequence;
  }

  private string[] GenerateRandomButtonSequence()
  {
    string[] randomButtonSequence = new string[4]
    {
      "Spell1",
      "Spell2",
      "Spell3",
      "Spell4"
    };
    for (int index = 0; index < randomButtonSequence.Length; ++index)
      this.buttonGlowImgs[index].color = Color.gray;
    for (int minInclusive = 0; minInclusive < randomButtonSequence.Length; ++minInclusive)
    {
      string str = randomButtonSequence[minInclusive];
      int index = Random.Range(minInclusive, randomButtonSequence.Length);
      randomButtonSequence[minInclusive] = randomButtonSequence[index];
      randomButtonSequence[index] = str;
      this.buttonTexts[minInclusive].text = JoystickGlyphs.GetControllerGlyph(randomButtonSequence[minInclusive]);
    }
    this.roundFailed = false;
    return randomButtonSequence;
  }

  private void ResetInactivityTimer() => this.inactivityTimer = 0.0f;

  public void ToggleEggColliders(bool isActive)
  {
    foreach (Behaviour behaviour in this.eggCol)
      behaviour.enabled = isActive;
  }
}
