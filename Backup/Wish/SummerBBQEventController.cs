// Decompiled with JetBrains decompiler
// Type: Wish.SummerBBQEventController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SummerBBQEventController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static SummerBBQEventController Instance;
  [Header("NPCs")]
  [SerializeField]
  private NPCAI[] npcs;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI emmett;
  [SerializeField]
  private GameObject groupScattered;
  [SerializeField]
  private GameObject groupGathered;
  [Header("Lockable NPCs")]
  [SerializeField]
  private GameObject[] wesley;
  [SerializeField]
  private GameObject[] kai;
  [SerializeField]
  private GameObject[] vivi;
  [SerializeField]
  private GameObject[] miyeon;
  [SerializeField]
  private GameObject[] shang;
  [SerializeField]
  private GameObject[] karish;
  [SerializeField]
  private GameObject[] zaria;
  [SerializeField]
  private GameObject[] elyssia;
  [SerializeField]
  private GameObject[] thorian;
  [Header("Hot Dog Contest Numbers")]
  public int raimiAmt;
  public int xylaAmt;
  public int nathanielAmt;
  public int kittyAmt;
  public int hotdogCount;
  public int playerPos;
  [Header("Timer")]
  [SerializeField]
  public float gameTimer;
  [SerializeField]
  private Slider TimeSlider;
  [SerializeField]
  private GameObject timerCanvas;
  private bool gameStarted;
  private bool canEat;
  [Header("Hot Dog Contest")]
  [SerializeField]
  private HotDogContestStartCutscene hotDogContestStartCutscene;
  [SerializeField]
  private HotDogContestEndCutscene hotDogContestEndCutscene;
  [SerializeField]
  private SummerBBQFireworksCutscene summerBbqFireworksCutscene;
  public Animator hotdogTableAnim;
  [SerializeField]
  private Transform hotdogGraphics;
  private const float speedMulti = 0.1f;
  private FloatRef moveSpeedFloatRef = new FloatRef()
  {
    value = 0.0f
  };
  private FloatRef jumpFloatRef = new FloatRef()
  {
    value = 0.3f
  };
  [Header("Sounds")]
  [SerializeField]
  private AudioClip SFX_TimerCountDown;
  [SerializeField]
  private AudioClip SFX_TimerBuzzer;
  private AudioSource timerTickingSound;

  public int Order => 1000;

  public void Initialize()
  {
    SummerBBQEventController.Instance = this;
    this.groupScattered.SetActive(true);
    this.groupGathered.SetActive(false);
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    foreach (NPCAI npc in this.npcs)
      this.SetNPCInitialOneLiners(npc);
    this.SetBernardInitialOneLiner();
    this.SetEmmettInitialOneLiner();
    this.SetTimer();
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.HideNPCS));
  }

  private void Update()
  {
    if (!this.gameStarted)
      return;
    this.UpdateTime();
    if (!PlayerInput.GetButtonDown(Button.Interact) || !this.canEat)
      return;
    ++this.hotdogCount;
    this.CheckResults();
    this.StartCoroutine(this.Eat());
  }

  private void UpdateTime()
  {
    if ((double) this.gameTimer > 0.0)
    {
      this.gameTimer -= Time.deltaTime;
      this.TimeSlider.value = this.gameTimer;
    }
    else
    {
      this.gameTimer = 0.0f;
      this.CheckResults();
      this.EndGame();
    }
  }

  private void SetTimer()
  {
    this.TimeSlider.maxValue = this.gameTimer;
    this.TimeSlider.value = this.gameTimer;
  }

  private void CheckResults()
  {
    if (this.hotdogCount >= this.kittyAmt)
      this.playerPos = 1;
    else if (this.hotdogCount < this.kittyAmt && this.hotdogCount >= this.xylaAmt)
      this.playerPos = 2;
    else if (this.hotdogCount < this.xylaAmt && this.hotdogCount >= this.raimiAmt)
      this.playerPos = 3;
    else if (this.hotdogCount < this.raimiAmt && this.hotdogCount >= this.nathanielAmt)
    {
      this.playerPos = 4;
    }
    else
    {
      if (this.hotdogCount >= this.nathanielAmt)
        return;
      this.playerPos = 5;
    }
  }

  public void StartGame()
  {
    this.gameStarted = true;
    this.canEat = true;
    this.timerCanvas.SetActive(true);
    this.timerTickingSound = AudioManager.Instance.PlayAudioDontDestroy(this.SFX_TimerCountDown, 0.5f).GetComponent<AudioSource>();
    this.hotdogTableAnim.Play("SummerContestTable_Eat");
    PlayerInput.AddDisableButton("hotdogContest", Button.Left);
    PlayerInput.AddDisableButton("hotdogContest", Button.Right);
    PlayerInput.AddDisableButton("hotdogContest", Button.Up);
    PlayerInput.AddDisableButton("hotdogContest", Button.Down);
    PlayerInput.AddDisableButton("hotdogContest", Button.Spell1);
    PlayerInput.AddDisableButton("hotdogContest", Button.Spell2);
    PlayerInput.AddDisableButton("hotdogContest", Button.Spell3);
    PlayerInput.AddDisableButton("hotdogContest", Button.Spell4);
  }

  private void EndGame()
  {
    this.gameStarted = false;
    this.canEat = false;
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.timerCanvas.SetActive(false)));
    DestroyUtilities.DestroyDebug((Object) this.timerTickingSound.gameObject);
    AudioManager.Instance.PlayAudio(this.SFX_TimerBuzzer, 0.5f);
    this.hotdogTableAnim.Play("SummerContestTable_KittyWin");
    PlayerInput.RemoveDisableButton("hotdogContest", Button.Left);
    PlayerInput.RemoveDisableButton("hotdogContest", Button.Right);
    PlayerInput.RemoveDisableButton("hotdogContest", Button.Up);
    PlayerInput.RemoveDisableButton("hotdogContest", Button.Down);
    PlayerInput.RemoveDisableButton("hotdogContest", Button.Spell1);
    PlayerInput.RemoveDisableButton("hotdogContest", Button.Spell2);
    PlayerInput.RemoveDisableButton("hotdogContest", Button.Spell3);
    PlayerInput.RemoveDisableButton("hotdogContest", Button.Spell4);
    this.hotDogContestEndCutscene.Begin();
  }

  private IEnumerator Eat()
  {
    SummerBBQEventController bbqEventController = this;
    bbqEventController.canEat = false;
    PlayerInput.AllowChangeActionBarItem = false;
    Player.Instance.moveSpeedMultipliers.Add(bbqEventController.moveSpeedFloatRef);
    Player.Instance.jumpMultipliers.Add(bbqEventController.jumpFloatRef);
    // ISSUE: reference to a compiler-generated method
    DOVirtual.Float(1f, 0.0f, 0.45f, new TweenCallback<float>(bbqEventController.\u003CEat\u003Eb__46_0));
    // ISSUE: reference to a compiler-generated method
    DOVirtual.Float(1f, 0.0f, 0.7f, new TweenCallback<float>(bbqEventController.\u003CEat\u003Eb__46_1));
    Player.Instance.Emote((byte) 2);
    float z = bbqEventController.hotdogGraphics.transform.localPosition.z;
    bbqEventController.hotdogGraphics.transform.localPosition = new Vector3(bbqEventController.hotdogGraphics.transform.localPosition.x, bbqEventController.hotdogGraphics.transform.localPosition.y, -0.35f);
    bbqEventController.hotdogGraphics.DOLocalMoveY(0.75f, 0.0800000057f).From<TweenerCore<Vector3, Vector3, VectorOptions>>();
    bbqEventController.hotdogGraphics.DOLocalMoveZ(-2.2f, 0.032f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutQuad);
    yield return (object) new WaitForSeconds(0.032f);
    bbqEventController.hotdogGraphics.DOLocalMoveZ(z - 0.6f, 0.0360000022f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
    {
      Player.Instance.Emote((byte) 1);
      Vector3 position = Player.Instance.transform.position + new Vector3(0.0f, -0.15f, -1f);
      ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.eatParticles, position);
    }));
    bbqEventController.hotdogGraphics.DOScale(new Vector3(0.1f, 0.1f, 0.1f), 0.0360000022f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InQuad);
    yield return (object) new WaitForSeconds(0.0360000022f);
    bbqEventController.hotdogGraphics.gameObject.SetActive(false);
    yield return (object) new WaitForSeconds(0.0400000028f);
    Player.Instance.moveSpeedMultipliers.Remove(bbqEventController.moveSpeedFloatRef);
    Player.Instance.jumpMultipliers.Remove(bbqEventController.jumpFloatRef);
    bbqEventController.hotdogGraphics.gameObject.SetActive(true);
    Player.Instance.CancelEmote();
    bbqEventController.hotdogGraphics.transform.DOScale(Vector3.one, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
    bbqEventController.hotdogGraphics.transform.localPosition = new Vector3(bbqEventController.hotdogGraphics.transform.localPosition.x, bbqEventController.hotdogGraphics.transform.localPosition.y, z);
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.eatSound, bbqEventController.hotdogGraphics.transform.position, 1.3f, 1.2f, 1.3f);
    bbqEventController.canEat = true;
  }

  private void SetNPCInitialOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.SummerBBQ_Anne_OL1;
        break;
      case "Camila":
        str = ScriptLocalization.SummerBBQ_Camila_OL1;
        break;
      case "Catherine":
        str = ScriptLocalization.SummerBBQ_Catherine_OL1;
        break;
      case "Claude":
        str = ScriptLocalization.SummerBBQ_Claude_OL1;
        break;
      case "Darius":
        str = ScriptLocalization.SummerBBQ_Darius_OL1;
        break;
      case "Donovan":
        str = ScriptLocalization.SummerBBQ_Donovan_OL1;
        break;
      case "Elizabeth":
        str = ScriptLocalization.SummerBBQ_Elizabeth_OL1;
        break;
      case "Elyssia":
        str = ScriptLocalization.SummerBBQ_Elyssia_OL1;
        break;
      case "Emma":
        str = ScriptLocalization.SummerBBQ_Emma_OL1;
        break;
      case "Giuseppe":
        str = ScriptLocalization.SummerBBQ_Giuseppe_OL1;
        break;
      case "Iris":
        str = ScriptLocalization.SummerBBQ_Iris_OL1;
        break;
      case "Jun":
        str = ScriptLocalization.SummerBBQ_Jun_OL1;
        break;
      case "Kai":
        str = ScriptLocalization.SummerBBQ_Kai_OL1;
        break;
      case "Kara":
        str = ScriptLocalization.SummerBBQ_Kara_OL1;
        break;
      case "Karish":
        str = ScriptLocalization.SummerBBQ_Karish_OL1;
        break;
      case "Kitty":
        str = ScriptLocalization.SummerBBQ_Kitty_OL1;
        break;
      case "Liam":
        str = ScriptLocalization.SummerBBQ_Liam_OL1;
        break;
      case "Lucia":
        str = ScriptLocalization.SummerBBQ_Lucia_OL1;
        break;
      case "Lucius":
        str = ScriptLocalization.SummerBBQ_Lucius_OL1;
        break;
      case "Lynn":
        str = ScriptLocalization.SummerBBQ_Lynn_OL1;
        break;
      case "Miyeon":
        str = ScriptLocalization.SummerBBQ_Miyeon_OL1;
        break;
      case "Nathaniel":
        str = ScriptLocalization.SummerBBQ_Nathaniel_OL1;
        break;
      case "Peter":
        str = ScriptLocalization.SummerBBQ_Peter_OL1;
        break;
      case "Pod":
        str = ScriptLocalization.SummerBBQ_Pod_OL1;
        break;
      case "Raimi":
        str = ScriptLocalization.SummerBBQ_Raimi_OL1;
        break;
      case "Roza":
        str = ScriptLocalization.SummerBBQ_Roza_OL1;
        break;
      case "Shang":
        str = ScriptLocalization.SummerBBQ_Shang_OL1;
        break;
      case "Solon":
        str = ScriptLocalization.SummerBBQ_Solon_OL1;
        break;
      case "Thorian":
        str = ScriptLocalization.SummerBBQ_Thorian_OL1;
        break;
      case "Tonya":
        str = ScriptLocalization.SummerBBQ_Tonya_OL1;
        break;
      case "Topi":
        str = ScriptLocalization.SummerBBQ_Topi_OL1;
        break;
      case "Vaan":
        str = ScriptLocalization.SummerBBQ_Vaan_OL1;
        break;
      case "Vivi":
        str = ScriptLocalization.SummerBBQ_Vivi_OL1;
        break;
      case "Wesley":
        str = ScriptLocalization.SummerBBQ_Wesley_OL1;
        break;
      case "Wornhardt":
        str = ScriptLocalization.SummerBBQ_Wornhardt_OL1;
        break;
      case "Xyla":
        str = ScriptLocalization.SummerBBQ_Xyla_OL1;
        break;
      case "Zaria":
        str = ScriptLocalization.SummerBBQ_Zaria_OL1;
        break;
    }
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
  }

  private void SetBernardInitialOneLiner()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SummerBBQ_StartContest_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SummerBBQ_StartContest_O1),
            action = (UnityAction) (() => this.BernardStartEvent())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SummerBBQ_StartContest_O2),
            action = (UnityAction) (() => this.BernardResponseDialogue(ScriptLocalization.SummerBBQ_StartContest_R2))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SummerBBQ_StartContest_O3),
            action = (UnityAction) (() => this.BernardResponseDialogue(ScriptLocalization.SummerBBQ_StartContest_R3))
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_NotRightNow),
            action = (UnityAction) (() => this.BernardResponseDialogue(ScriptLocalization.SummerBBQ_StartContest_R4))
          }
        }
      }
    });
  }

  public void BernardResponseDialogue(string response)
  {
    this.bernard.localizedDialogueTree.ResetTree();
    this.bernard.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ISee),
            action = (UnityAction) (() => this.bernard.EndInteract(0))
          }
        }
      }
    });
    this.bernard.localizedDialogueTree.Talk("Answer");
  }

  public void BernardStartEvent()
  {
    this.bernard.localizedDialogueTree.ResetTree();
    this.bernard.localizedDialogueTree.AddNode("Start", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SummerBBQ_StartContest_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LetsDoIt),
            action = (UnityAction) (() =>
            {
              this.bernard.EndInteract(0);
              this.hotDogContestStartCutscene.Begin();
            })
          }
        }
      }
    });
    this.bernard.localizedDialogueTree.Talk("Start");
  }

  public void SetEmmettInitialOneLiner()
  {
    this.emmett.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SummerBBQ_Emmett_OL1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.WhatAreYouSelling),
            action = (UnityAction) (() => this.emmett.OpenShopUI())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.emmett.EndInteract(0))
          }
        }
      }
    });
  }

  public void SetNPCOneLiners()
  {
    foreach (NPCAI npc in this.npcs)
      this.SetNPCNextOneLiners(npc);
    this.SetBernardNextOneLiner();
    this.SetEmmettNextOneLiner();
  }

  private void SetNPCNextOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.SummerBBQ_Anne_OL2;
        break;
      case "Camila":
        str = ScriptLocalization.SummerBBQ_Camila_OL2;
        break;
      case "Catherine":
        str = ScriptLocalization.SummerBBQ_Catherine_OL2;
        break;
      case "Claude":
        str = ScriptLocalization.SummerBBQ_Claude_OL2;
        break;
      case "Darius":
        str = ScriptLocalization.SummerBBQ_Darius_OL2;
        break;
      case "Donovan":
        str = ScriptLocalization.SummerBBQ_Donovan_OL2;
        break;
      case "Elizabeth":
        str = ScriptLocalization.SummerBBQ_Elizabeth_OL2;
        break;
      case "Elyssia":
        str = ScriptLocalization.SummerBBQ_Elyssia_OL2;
        break;
      case "Emma":
        str = ScriptLocalization.SummerBBQ_Emma_OL2;
        break;
      case "Giuseppe":
        str = ScriptLocalization.SummerBBQ_Giuseppe_OL2;
        break;
      case "Iris":
        str = ScriptLocalization.SummerBBQ_Iris_OL2;
        break;
      case "Jun":
        str = ScriptLocalization.SummerBBQ_Jun_OL2;
        break;
      case "Kai":
        str = ScriptLocalization.SummerBBQ_Kai_OL2;
        break;
      case "Kara":
        str = ScriptLocalization.SummerBBQ_Kara_OL2;
        break;
      case "Karish":
        str = ScriptLocalization.SummerBBQ_Karish_OL2;
        break;
      case "Kitty":
        str = ScriptLocalization.SummerBBQ_Kitty_OL2;
        break;
      case "Liam":
        str = ScriptLocalization.SummerBBQ_Liam_OL2;
        break;
      case "Lucia":
        str = ScriptLocalization.SummerBBQ_Lucia_OL2;
        break;
      case "Lucius":
        str = ScriptLocalization.SummerBBQ_Lucius_OL2;
        break;
      case "Lynn":
        str = ScriptLocalization.SummerBBQ_Lynn_OL2;
        break;
      case "Miyeon":
        str = ScriptLocalization.SummerBBQ_Miyeon_OL2;
        break;
      case "Nathaniel":
        str = ScriptLocalization.SummerBBQ_Nathaniel_OL2;
        break;
      case "Peter":
        str = ScriptLocalization.SummerBBQ_Peter_OL2;
        break;
      case "Pod":
        str = ScriptLocalization.SummerBBQ_Pod_OL2;
        break;
      case "Raimi":
        str = ScriptLocalization.SummerBBQ_Raimi_OL2;
        break;
      case "Roza":
        str = ScriptLocalization.SummerBBQ_Roza_OL2;
        break;
      case "Shang":
        str = ScriptLocalization.SummerBBQ_Shang_OL2;
        break;
      case "Solon":
        str = ScriptLocalization.SummerBBQ_Solon_OL2;
        break;
      case "Thorian":
        str = ScriptLocalization.SummerBBQ_Thorian_OL2;
        break;
      case "Tonya":
        str = ScriptLocalization.SummerBBQ_Tonya_OL2;
        break;
      case "Topi":
        str = ScriptLocalization.SummerBBQ_Topi_OL2;
        break;
      case "Vaan":
        str = ScriptLocalization.SummerBBQ_Vaan_OL2;
        break;
      case "Vivi":
        str = ScriptLocalization.SummerBBQ_Vivi_OL2;
        break;
      case "Wesley":
        str = ScriptLocalization.SummerBBQ_Wesley_OL2;
        break;
      case "Wornhardt":
        str = ScriptLocalization.SummerBBQ_Wornhardt_OL2;
        break;
      case "Xyla":
        str = ScriptLocalization.SummerBBQ_Xyla_OL2;
        break;
      case "Zaria":
        str = ScriptLocalization.SummerBBQ_Zaria_OL2;
        break;
    }
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
  }

  private void SetBernardNextOneLiner()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SummerBBQ_StartFireworks_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImReadyToGoNow),
            action = (UnityAction) (() => this.summerBbqFireworksCutscene.Begin())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.IdLikeToStayALittleLonger),
            action = (UnityAction) (() => this.bernard.EndInteract(0))
          }
        }
      }
    });
  }

  public void SetEmmettNextOneLiner()
  {
    this.emmett.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SummerBBQ_Emmett_OL2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GoldWhatAreYouSelling),
            action = (UnityAction) (() => this.emmett.OpenShopUI())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.emmett.EndInteract(0))
          }
        }
      }
    });
  }

  private void HideNPCS()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley"))
    {
      foreach (GameObject gameObject in this.wesley)
        gameObject.gameObject.SetActive(false);
    }
    else
    {
      foreach (GameObject gameObject in this.wesley)
        gameObject.gameObject.SetActive(true);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKai"))
    {
      foreach (GameObject gameObject in this.kai)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedVivi"))
    {
      foreach (GameObject gameObject in this.vivi)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedMiyeon"))
    {
      foreach (GameObject gameObject in this.miyeon)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedShang"))
    {
      foreach (GameObject gameObject in this.shang)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKarish"))
    {
      foreach (GameObject gameObject in this.karish)
        gameObject.gameObject.SetActive(false);
    }
    else
    {
      foreach (GameObject gameObject in this.karish)
        gameObject.gameObject.SetActive(true);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CuredZaria"))
    {
      foreach (GameObject gameObject in this.zaria)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedElyssia"))
    {
      foreach (GameObject gameObject in this.elyssia)
        gameObject.gameObject.SetActive(false);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedThorian"))
      return;
    foreach (GameObject gameObject in this.thorian)
      gameObject.gameObject.SetActive(false);
  }
}
