// Decompiled with JetBrains decompiler
// Type: Wish.PlayerBirthdayController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PlayerBirthdayController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static PlayerBirthdayController Instance;
  [SerializeField]
  private PlayerBirthdayPinataCutscene pinataEvent;
  [SerializeField]
  private PlayerBirthdayEndEventCutscene endPinataEvent;
  [Header("NPCs")]
  [SerializeField]
  private NPCAI[] npcsPreCake;
  [SerializeField]
  private NPCAI[] npcsDuringCake;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private NPCAI nathaniel;
  [Header("Events")]
  public List<NPCGiftGivers> npcsGivingPresents;
  private bool gameStarted;
  private bool canHit;
  private int hitCount;
  [Header("GameObjects")]
  public GameObject npcsSurpriseGO;
  public GameObject npcsPreCakeGO;
  public GameObject npcsDuringCakeGO;
  public GameObject npcsDuringPinataGO;
  [Header("Animations")]
  [SerializeField]
  private UnityEngine.AnimationClip[] animationClip;
  [SerializeField]
  private Animator cakeAnim;
  [SerializeField]
  private Transform pinata;
  [SerializeField]
  private ParticleSystem breakParticle;
  [Header("Sounds")]
  [SerializeField]
  private AudioClip SFX_Clapping;
  [SerializeField]
  private float volume;

  public int Order => 1000;

  public void Initialize()
  {
    PlayerBirthdayController.Instance = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    this.npcsSurpriseGO.SetActive(true);
    this.npcsPreCakeGO.SetActive(false);
    this.npcsDuringCakeGO.SetActive(false);
    this.npcsDuringPinataGO.SetActive(false);
    foreach (NPCAI npc in this.npcsPreCake)
      this.SetNPCPreCakeOneLiners(npc);
  }

  private void Update()
  {
    if (!this.gameStarted || !PlayerInput.GetButtonDown(Button.Interact) || !this.canHit)
      return;
    ++this.hitCount;
    this.CheckResults();
  }

  public void StartNPCClapping()
  {
    AudioManager.Instance.PlayOneShot(this.SFX_Clapping, Player.Instance.transform.position, this.volume, 0.0f);
    for (int index = 0; index < this.npcsDuringCake.Length; ++index)
      this.npcsDuringCake[index].SetAnimationState(5, Direction.South, this.animationClip[index]);
  }

  public void LightCandles() => this.cakeAnim.Play("Birthday_Cake_Light");

  public void BlowOutCandles() => this.cakeAnim.Play("Birthday_Cake_Blow_Out");

  public void SetPostCakeLines()
  {
    foreach (NPCAI npc in this.npcsPreCake)
      this.SetNPCPostCakeOneLiners(npc);
    this.SetBernardPresentOneLiner();
  }

  public void SetEventOverLines()
  {
    foreach (NPCAI npc in this.npcsPreCake)
      this.SetNPCEventOverOneLiners(npc);
  }

  public void StartGame()
  {
    this.gameStarted = true;
    this.canHit = true;
    PlayerInput.AddDisableButton("pinata", Button.Left);
    PlayerInput.AddDisableButton("pinata", Button.Right);
    PlayerInput.AddDisableButton("pinata", Button.Up);
    PlayerInput.AddDisableButton("pinata", Button.Down);
    PlayerInput.AddDisableButton("pinata", Button.Spell1);
    PlayerInput.AddDisableButton("pinata", Button.Spell2);
    PlayerInput.AddDisableButton("pinata", Button.Spell3);
    PlayerInput.AddDisableButton("pinata", Button.Spell4);
  }

  private void EndGame()
  {
    this.gameStarted = false;
    this.canHit = false;
    PlayerInput.RemoveDisableButton("pinata", Button.Left);
    PlayerInput.RemoveDisableButton("pinata", Button.Right);
    PlayerInput.RemoveDisableButton("pinata", Button.Up);
    PlayerInput.RemoveDisableButton("pinata", Button.Down);
    PlayerInput.RemoveDisableButton("pinata", Button.Spell1);
    PlayerInput.RemoveDisableButton("pinata", Button.Spell2);
    PlayerInput.RemoveDisableButton("pinata", Button.Spell3);
    PlayerInput.RemoveDisableButton("pinata", Button.Spell4);
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    this.endPinataEvent.Begin();
  }

  private void CheckResults()
  {
    this.canHit = false;
    string str = "";
    this.pinata.DOScale(new Vector3(1.1f, 0.9f, 1f), 0.35f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
    ParticleManager.Instance.InstantiateParticle(this.breakParticle, this.pinata.position + new Vector3(4f, 1f, -1f));
    switch (this.hitCount)
    {
      case 1:
        DialogueController.Instance.SetDialogueBustVisuals(this.lucia.Bust, this.lucia._bustOffset, this.lucia.NPCName);
        str = ScriptLocalization.Birthday_Lucia_OL_Pinata;
        break;
      case 2:
        DialogueController.Instance.SetDialogueBustVisuals(this.nathaniel.Bust, this.nathaniel._bustOffset, this.nathaniel.NPCName);
        str = ScriptLocalization.Birthday_Nathaniel_OL_Pinata;
        break;
      case 3:
        DialogueController.Instance.SetDefaultBox((string) null);
        str = ScriptLocalization.Birthday_Pinata_Results;
        break;
      case 4:
        this.EndGame();
        return;
    }
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>() { str };
    UnityAction onComplete = (UnityAction) (() => this.canHit = true);
    instance.PushDialogue(dialogue, onComplete);
  }

  private void SetBernardPresentOneLiner()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Birthday_Bernard_OL_Gifts
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImReady),
            action = (UnityAction) (() => this.BernardStartPresentEvent())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MaybeInAMinute),
            action = (UnityAction) (() => this.BernardResponseDialogue(ScriptLocalization.ChangeYourMindLetMeKnow))
          }
        }
      }
    });
  }

  public void BernardStartPresentEvent()
  {
    this.bernard.localizedDialogueTree.ResetTree();
    this.bernard.localizedDialogueTree.AddNode("StartPresents", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Birthday_Bernard_OL_Start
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
              this.InitializePresentGiving();
            })
          }
        }
      }
    });
    this.bernard.localizedDialogueTree.Talk("StartPresents");
  }

  private void SetBernardPinataOneLiner()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Birthday_Bernard_OL_Pinata
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImReady),
            action = (UnityAction) (() => this.BernardStartPinataEvent())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MaybeInAMinute),
            action = (UnityAction) (() => this.BernardResponseDialogue(ScriptLocalization.ChangeYourMindLetMeKnow))
          }
        }
      }
    });
  }

  public void BernardStartPinataEvent()
  {
    this.bernard.localizedDialogueTree.ResetTree();
    this.bernard.localizedDialogueTree.AddNode("StartPinata", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Birthday_Bernard_OL_PinataStarted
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
              this.pinataEvent.Begin();
            })
          }
        }
      }
    });
    this.bernard.localizedDialogueTree.Talk("StartPinata");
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
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.bernard.EndInteract(0))
          }
        }
      }
    });
    this.bernard.localizedDialogueTree.Talk("Answer");
  }

  private void SetNPCPreCakeOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.Birthday_Anne_OL_PreCake;
        break;
      case "Bernard":
        str = ScriptLocalization.Birthday_Bernard_OL_PreCake;
        break;
      case "Catherine":
        str = ScriptLocalization.Birthday_Catherine_OL_PreCake;
        break;
      case "Claude":
        str = ScriptLocalization.Birthday_Claude__OL_PreCake;
        break;
      case "Darius":
        str = ScriptLocalization.Birthday_Darius_OL_PreCake;
        break;
      case "Donovan":
        str = ScriptLocalization.Birthday_Donovan_OL_PreCake;
        break;
      case "Edwin":
        str = ScriptLocalization.Birthday_Edwin_OL;
        break;
      case "Elyssia":
        str = ScriptLocalization.Birthday_Elyssia_OL_PreCake;
        break;
      case "Iris":
        str = ScriptLocalization.Birthday_Iris_OL_PreCake;
        break;
      case "Jun":
        str = ScriptLocalization.Birthday_Jun_OL_PreCake;
        break;
      case "Kai":
        str = ScriptLocalization.Birthday_Kai_OL_PreCake;
        break;
      case "Karish":
        str = ScriptLocalization.Birthday_Karish_OL_PreCake;
        break;
      case "Kitty":
        str = ScriptLocalization.Birthday_Kitty_OL_PreCake;
        break;
      case "Liam":
        str = ScriptLocalization.Birthday_Liam_OL_PreCake;
        break;
      case "Lucia":
        str = ScriptLocalization.Birthday_Lucia_OL_PreCake;
        break;
      case "Lucius":
        str = ScriptLocalization.Birthday_Lucius_OL_PreCake;
        break;
      case "Lynn":
        str = ScriptLocalization.Birthday_Lynn_OL_PreCake;
        break;
      case "Mari":
        str = ScriptLocalization.Birthday_Mari_OL_PreCake;
        break;
      case "Miyeon":
        str = ScriptLocalization.Birthday_Miyeon_OL_PreCake;
        break;
      case "Nathaniel":
        str = ScriptLocalization.Birthday_Nathaniel_OL_PreCake;
        break;
      case "Ronald":
        str = ScriptLocalization.Birthday_Ronald_OL_PreCake;
        break;
      case "Shang":
        str = ScriptLocalization.Birthday_Shang_OL_PreCake;
        break;
      case "Thorian":
        str = ScriptLocalization.Birthday_Thorian_OL_PreCake;
        break;
      case "Vaan":
        str = ScriptLocalization.Birthday_Vaan_OL_PreCake;
        break;
      case "Vivi":
        str = ScriptLocalization.Birthday_Vivi_OL_PreCake;
        break;
      case "Wesley":
        str = ScriptLocalization.Birthday_Wesley_OL_PreCake;
        break;
      case "Wornhardt":
        str = ScriptLocalization.Birthday_Wornhardt_OL_PreCake;
        break;
      case "Xyla":
        str = ScriptLocalization.Birthday_Xyla_OL_PreCake;
        break;
      case "Zaria":
        str = ScriptLocalization.Birthday_Zaria_OL_PreCake;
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

  private void SetNPCPostCakeOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.Birthday_Anne_OL_PostCake;
        break;
      case "Catherine":
        str = ScriptLocalization.Birthday_Catherine_OL_PostCake;
        break;
      case "Claude":
        str = ScriptLocalization.Birthday_Claude_OL_PostCake;
        break;
      case "Darius":
        str = ScriptLocalization.Birthday_Darius_OL_PostCake;
        break;
      case "Donovan":
        str = ScriptLocalization.Birthday_Donovan_OL_PostCake;
        break;
      case "Edwin":
        str = ScriptLocalization.Birthday_Edwin_OL;
        break;
      case "Elyssia":
        str = ScriptLocalization.Birthday_Elyssia_OL_PostCake;
        break;
      case "Iris":
        str = ScriptLocalization.Birthday_Iris_OL_PostCake;
        break;
      case "Jun":
        str = ScriptLocalization.Birthday_Jun_OL_PostCake;
        break;
      case "Kai":
        str = ScriptLocalization.Birthday_Kai_OL_PostCake;
        break;
      case "Karish":
        str = ScriptLocalization.Birthday_Karish_OL_PostCake;
        break;
      case "Kitty":
        str = ScriptLocalization.Birthday_Kitty_OL_PostCake;
        break;
      case "Liam":
        str = ScriptLocalization.Birthday_Liam_OL_PostCake;
        break;
      case "Lucia":
        str = ScriptLocalization.Birthday_Lucia_OL_PostCake;
        break;
      case "Lucius":
        str = ScriptLocalization.Birthday_Lucius_OL_PostCake;
        break;
      case "Lynn":
        str = ScriptLocalization.Birthday_Lynn_OL_PostCake;
        break;
      case "Mari":
        str = ScriptLocalization.Birthday_Mari_OL_PostCake;
        break;
      case "Miyeon":
        str = ScriptLocalization.Birthday_Miyeon_OL_PostCake;
        break;
      case "Nathaniel":
        str = ScriptLocalization.Birthday_Nathaniel_OL_PostCake;
        break;
      case "Ronald":
        str = ScriptLocalization.Birthday_Ronald_OL_PostCake;
        break;
      case "Shang":
        str = ScriptLocalization.Birthday_Shang_OL_PostCake;
        break;
      case "Thorian":
        str = ScriptLocalization.Birthday_Thorian_OL_PostCake;
        break;
      case "Vaan":
        str = ScriptLocalization.Birthday_Vaan_OL_PostCake;
        break;
      case "Vivi":
        str = ScriptLocalization.Birthday_Vivi_OL_PostCake;
        break;
      case "Wesley":
        str = ScriptLocalization.Birthday_Wesley_OL_PostCake;
        break;
      case "Wornhardt":
        str = ScriptLocalization.Birthday_Wornhardt_OL_PostCake;
        break;
      case "Xyla":
        str = ScriptLocalization.Birthday_Xyla_OL_PostCake;
        break;
      case "Zaria":
        str = ScriptLocalization.Birthday_Zaria_OL_PostCake;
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

  private void InitializePresentGiving()
  {
    foreach (NPCAI npc in this.npcsPreCake)
      this.SetNPCPresentOneLiners(npc);
    this.SetUpPresentGiving();
    this.SetBernardPinataOneLiner();
  }

  private void SetNPCPresentOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Mari":
        str = ScriptLocalization.Birthday_Mari_OL_Gifts;
        break;
      case "Ronald":
        str = ScriptLocalization.Birthday_Ronald_OL_Gifts;
        break;
      case "Edwin":
        str = ScriptLocalization.Birthday_Edwin_OL_Gifts;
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
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa)
          }
        }
      }
    });
  }

  private void SetUpPresentGiving()
  {
    int num = 0;
    foreach (NPCGiftGivers npcsGivingPresent in this.npcsGivingPresents)
    {
      NPCAI npc = npcsGivingPresent.npc;
      int currentIndex = num;
      bool presentBeenGiven = npcsGivingPresent.hasPresentBeenGiven;
      List<RandomArray> drops = npcsGivingPresent.drops;
      ++num;
      if (!presentBeenGiven)
        this.GivePresentOneLiner(npc, LocalizeText.TranslateText(npcsGivingPresent.keyPresentOneLiner, npcsGivingPresent.presentOneLiner), currentIndex, drops);
      else
        this.NoGiftOneLiner(npc, LocalizeText.TranslateText(npcsGivingPresent.keyFinishedOneLiner, npcsGivingPresent.finishedOneLiner));
    }
  }

  private void NoGiftOneLiner(NPCAI npc, string oneLiner)
  {
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { oneLiner },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void GivePresentOneLiner(
    NPCAI npc,
    string oneLiner,
    int currentIndex,
    List<RandomArray> drops)
  {
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { oneLiner },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThanksExcited),
            action = (UnityAction) (() =>
            {
              this.npcsGivingPresents[currentIndex].hasPresentBeenGiven = true;
              this.GivePresent(drops);
            })
          }
        }
      }
    });
  }

  private void GivePresent(List<RandomArray> drops)
  {
    foreach (RandomArray drop in drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
          Player.Instance.Inventory.AddItem(itemData.id, amount, 0, true);
      }
    }
    this.SetUpPresentGiving();
  }

  private void SetNPCEventOverOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.Birthday_Anne_OL_End;
        break;
      case "Bernard":
        str = ScriptLocalization.Birthday_Bernard_OL_End;
        break;
      case "Catherine":
        str = ScriptLocalization.Birthday_Catherine_OL_End;
        break;
      case "Claude":
        str = ScriptLocalization.Birthday_Claude__OL_End;
        break;
      case "Darius":
        str = ScriptLocalization.Birthday_Darius_OL_End;
        break;
      case "Donovan":
        str = ScriptLocalization.Birthday_Donovan_OL_End;
        break;
      case "Edwin":
        str = ScriptLocalization.Birthday_Edwin_OL_End;
        break;
      case "Elyssia":
        str = ScriptLocalization.Birthday_Elyssia_OL_End;
        break;
      case "Iris":
        str = ScriptLocalization.Birthday_Iris_OL_End;
        break;
      case "Jun":
        str = ScriptLocalization.Birthday_Jun_OL_End;
        break;
      case "Kai":
        str = ScriptLocalization.Birthday_Kai_OL_End;
        break;
      case "Karish":
        str = ScriptLocalization.Birthday_Karish_OL_End;
        break;
      case "Kitty":
        str = ScriptLocalization.Birthday_Kitty_OL_End;
        break;
      case "Liam":
        str = ScriptLocalization.Birthday_Liam_OL_End;
        break;
      case "Lucia":
        str = ScriptLocalization.Birthday_Lucia_OL_End;
        break;
      case "Lucius":
        str = ScriptLocalization.Birthday_Lucius_OL_End;
        break;
      case "Lynn":
        str = ScriptLocalization.Birthday_Lynn_OL_End;
        break;
      case "Mari":
        str = ScriptLocalization.Birthday_Mari_OL_End;
        break;
      case "Miyeon":
        str = ScriptLocalization.Birthday_Miyeon_OL_End;
        break;
      case "Nathaniel":
        str = ScriptLocalization.Birthday_Nathaniel_OL_End;
        break;
      case "Ronald":
        str = ScriptLocalization.Birthday_Ronald_OL_End;
        break;
      case "Shang":
        str = ScriptLocalization.Birthday_Shang_OL_End;
        break;
      case "Thorian":
        str = ScriptLocalization.Birthday_Thorian_OL_End;
        break;
      case "Vaan":
        str = ScriptLocalization.Birthday_Vaan_OL_End;
        break;
      case "Vivi":
        str = ScriptLocalization.Birthday_Vivi_OL_End;
        break;
      case "Wesley":
        str = ScriptLocalization.Birthday_Wesley_OL_End;
        break;
      case "Wornhardt":
        str = ScriptLocalization.Birthday_Wornhardt_OL_End;
        break;
      case "Xyla":
        str = ScriptLocalization.Birthday_Xyla_OL_End;
        break;
      case "Zaria":
        str = ScriptLocalization.Birthday_Zaria_OL_End;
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
}
