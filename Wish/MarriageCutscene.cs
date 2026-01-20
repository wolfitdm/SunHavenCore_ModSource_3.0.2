// Decompiled with JetBrains decompiler
// Type: Wish.MarriageCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MarriageCutscene : Cutscene, IDisableOnSceneUnload
{
  private NPCAI marriedNPC;
  [SerializeField]
  private GameObject weddingObjects;
  [SerializeField]
  private CinematicCamera cinCam01;
  [SerializeField]
  private CinematicCamera cinCam02;
  [SerializeField]
  private string npcToMarry;
  [SerializeField]
  private string npcTitle;
  [SerializeField]
  private string npcSpeech;
  [SerializeField]
  private string npcVows;
  private string marriageQuest;
  private bool acceptedMarriage;
  [Header("Spawn Points")]
  [SerializeField]
  private PathDescription playerLocation;
  [SerializeField]
  private PathDescription marriedNPCLocation;
  [Header("Wedding Guest NPCs")]
  [SerializeField]
  private NPCAI lynn;
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private NPCAI nathaniel;
  [SerializeField]
  private NPCAI wornhardt;
  [SerializeField]
  private NPCAI vaan;
  [SerializeField]
  private NPCAI jun;
  [SerializeField]
  private NPCAI liam;
  [SerializeField]
  private NPCAI donovan;
  [SerializeField]
  private NPCAI kitty;
  [SerializeField]
  private NPCAI xyla;
  [SerializeField]
  private NPCAI iris;
  [SerializeField]
  private NPCAI anne;
  [SerializeField]
  private NPCAI catherine;
  [SerializeField]
  private NPCAI claude;
  [SerializeField]
  private NPCAI darius;
  [SerializeField]
  private NPCAI wesley;
  [SerializeField]
  private NPCAI kai;
  [SerializeField]
  private NPCAI vivi;
  [SerializeField]
  private NPCAI miyeon;
  [SerializeField]
  private NPCAI shang;
  [SerializeField]
  private NPCAI lucius;
  [SerializeField]
  private NPCAI zaria;
  [SerializeField]
  private NPCAI karish;
  [SerializeField]
  private NPCAI elyssia;
  [SerializeField]
  private NPCAI thorian;
  [SerializeField]
  private NPCAI emmett;
  [SerializeField]
  private NPCAI peter;
  [SerializeField]
  private NPCAI kara;
  [SerializeField]
  private NPCAI tonya;
  [SerializeField]
  private NPCAI giuseppe;
  [SerializeField]
  private NPCAI emma;
  [SerializeField]
  private NPCAI elizabeth;
  [SerializeField]
  private NPCAI topi;
  [SerializeField]
  private NPCAI pod;
  [SerializeField]
  private NPCAI bernard;
  [Header("Lockable NPCs")]
  [SerializeField]
  private GameObject[] wesleyLocked;
  [SerializeField]
  private GameObject[] kaiLocked;
  [SerializeField]
  private GameObject[] viviLocked;
  [SerializeField]
  private GameObject[] miyeonLock;
  [SerializeField]
  private GameObject[] shangLock;
  [SerializeField]
  private GameObject[] zariaLock;
  [SerializeField]
  private GameObject[] karishLock;
  [SerializeField]
  private GameObject[] elyssiaLock;
  [SerializeField]
  private GameObject[] thorianLock;

  protected override void Update() => this.Initialize();

  public override void Complete()
  {
    Player.Instance.ShowPetGraphics();
    DialogueController.Instance.CancelDialogue();
    Cutscene.Active = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest(this.marriageQuest);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EngagedToRNPC", false);
    if (this.acceptedMarriage)
    {
      this.marriedNPC.MarryPlayer();
      Player.Instance.Inventory.AddItem(this.GetWeddingRing());
      this.marriedNPC.CancelDialogueOverride();
      this.marriedNPC.OverrideDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Wedding_Ceremony_D11
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Wedding_Ceremony_O11A)
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Wedding_Ceremony_O11B)
            }
          }
        }
      });
    }
    else
    {
      this.marriedNPC.PlatonicPlayer();
      this.Disable();
    }
  }

  private int GetWeddingRing()
  {
    switch (this.npcToMarry)
    {
      case "Anne":
        return 6132;
      case "Catherine":
        return 6133;
      case "Claude":
        return 6134;
      case "Darius":
        return 6135;
      case "Donovan":
        return 6136;
      case "Elyssia":
        return 6158;
      case "Iris":
        return 6137;
      case "Jun":
        return 6138;
      case "Kai":
        return 6151;
      case "Karish":
        return 6156;
      case "Kitty":
        return 6139;
      case "Liam":
        return 6140;
      case "Lucia":
        return 6141;
      case "Lucius":
        return 6155;
      case "Lynn":
        return 6142;
      case "Miyeon":
        return 6153;
      case "Nathaniel":
        return 6143;
      case "Shang":
        return 6154;
      case "Thorian":
        return 6159;
      case "Vaan":
        return 6144;
      case "Vivi":
        return 6152;
      case "Wesley":
        return 6150;
      case "Wornhardt":
        return 6145;
      case "Xyla":
        return 6146;
      case "Zaria":
        return 6157;
      default:
        return 6108;
    }
  }

  public override void Initialize()
  {
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.HideNPCS));
    if (Player.Instance.QuestList.HasQuest("LynnMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("LynnMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "LynnMarriageQuest";
      this.npcToMarry = "Lynn";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("AnneMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("AnneMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "AnneMarriageQuest";
      this.npcToMarry = "Anne";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("LuciaMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("LuciaMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "LuciaMarriageQuest";
      this.npcToMarry = "Lucia";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("DonovanMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("DonovanMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "DonovanMarriageQuest";
      this.npcToMarry = "Donovan";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("VaanMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("VaanMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "VaanMarriageQuest";
      this.npcToMarry = "Vaan";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("XylaMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("XylaMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "XylaMarriageQuest";
      this.npcToMarry = "Xyla";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("NathanielMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("NathanielMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "NathanielMarriageQuest";
      this.npcToMarry = "Nathaniel";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("JunMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("JunMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "JunMarriageQuest";
      this.npcToMarry = "Jun";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("LiamMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("LiamMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "LiamMarriageQuest";
      this.npcToMarry = "Liam";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("CatherineMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("CatherineMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "CatherineMarriageQuest";
      this.npcToMarry = "Catherine";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("ClaudeMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("ClaudeMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "ClaudeMarriageQuest";
      this.npcToMarry = "Claude";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("KittyMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("KittyMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "KittyMarriageQuest";
      this.npcToMarry = "Kitty";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("WornhardtMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("WornhardtMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "WornhardtMarriageQuest";
      this.npcToMarry = "Wornhardt";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("DariusMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("DariusMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "DariusMarriageQuest";
      this.npcToMarry = "Darius";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("IrisMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("IrisMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "IrisMarriageQuest";
      this.npcToMarry = "Iris";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("WesleyMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("WesleyMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "WesleyMarriageQuest";
      this.npcToMarry = "Wesley";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("KaiMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("KaiMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "KaiMarriageQuest";
      this.npcToMarry = "Kai";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("ViviMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("ViviMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "ViviMarriageQuest";
      this.npcToMarry = "Vivi";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("MiyeonMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("MiyeonMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "MiyeonMarriageQuest";
      this.npcToMarry = "Miyeon";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("ShangMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("ShangMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "ShangMarriageQuest";
      this.npcToMarry = "Shang";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("LuciusMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("LuciusMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "LuciusMarriageQuest";
      this.npcToMarry = "Lucius";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("ZariaMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("ZariaMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "ZariaMarriageQuest";
      this.npcToMarry = "Zaria";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("KarishMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("KarishMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "KarishMarriageQuest";
      this.npcToMarry = "Karish";
      this.Begin();
    }
    else if (Player.Instance.QuestList.HasQuest("ElyssiaMarriageQuest"))
    {
      if ((double) Player.Instance.QuestList.GetQuest("ElyssiaMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "ElyssiaMarriageQuest";
      this.npcToMarry = "Elyssia";
      this.Begin();
    }
    else
    {
      if (!Player.Instance.QuestList.HasQuest("ThorianMarriageQuest") || (double) Player.Instance.QuestList.GetQuest("ThorianMarriageQuest").GetProgress("Days") < 1.0)
        return;
      this.marriageQuest = "ThorianMarriageQuest";
      this.npcToMarry = "Thorian";
      this.Begin();
    }
  }

  protected override IEnumerator SceneRoutine()
  {
    MarriageCutscene marriageCutscene = this;
    marriageCutscene.SetNPCOneLiners();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, onFadeComplete: (UnityAction) (() => { }));
    yield return (object) new WaitForSeconds(0.5f);
    marriageCutscene.marriedNPC = marriageCutscene.GetNPC();
    marriageCutscene.marriedNPC.transform.position = (Vector3) marriageCutscene.marriedNPCLocation.location;
    marriageCutscene.marriedNPC.GetWeddingAnimator();
    marriageCutscene.marriedNPC.FacingDirection = Direction.West;
    marriageCutscene.marriedNPC.canInteract = true;
    Player.Instance.SetPosition((Vector3) marriageCutscene.playerLocation.location);
    Player.Instance.facingDirection = Direction.East;
    marriageCutscene.cinCam01.gameObject.SetActive(true);
    marriageCutscene.cinCam02.gameObject.SetActive(false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 60f, new UnityAction(((Cutscene) marriageCutscene).Continue));
    yield return (object) marriageCutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    string npcName = marriageCutscene.marriedNPC.OriginalName;
    yield return (object) marriageCutscene.DialogueSingleNoResponse($"{ScriptLocalization.Wedding_Ceremony_D1} {npcName}, {marriageCutscene.npcTitle}. {ScriptLocalization.Wedding_Ceremony_D2}{npcName}{ScriptLocalization.Wedding_Ceremony_D3}", false);
    marriageCutscene.marriedNPC.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(marriageCutscene.marriedNPC.Bust, marriageCutscene.marriedNPC._bustOffset, marriageCutscene.marriedNPC.NPCName, isMarriageBust: true);
    yield return (object) marriageCutscene.DialogueSingleNoResponse(marriageCutscene.npcSpeech, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) marriageCutscene.DialogueSingleNoResponse(ScriptLocalization.Wedding_Ceremony_D4 + npcName + ScriptLocalization.Wedding_Ceremony_D5, false);
    marriageCutscene.marriedNPC.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(marriageCutscene.marriedNPC.Bust, marriageCutscene.marriedNPC._bustOffset, marriageCutscene.marriedNPC.NPCName, isMarriageBust: true);
    yield return (object) marriageCutscene.DialogueSingleNoResponse(marriageCutscene.npcVows, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) marriageCutscene.DialogueSingle($"{ScriptLocalization.Wedding_Ceremony_D6} {npcName} {ScriptLocalization.Wedding_Ceremony_D7}", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Wedding_Ceremony_O7B, new UnityAction(marriageCutscene.\u003CSceneRoutine\u003Eb__60_3)),
      (ScriptLocalization.Wedding_Ceremony_O7A, new UnityAction(marriageCutscene.\u003CSceneRoutine\u003Eb__60_4))
    }, false);
    if (marriageCutscene.acceptedMarriage)
    {
      yield return (object) marriageCutscene.DialogueSingleNoResponse(npcName + ScriptLocalization.Wedding_Ceremony_D8, false);
      marriageCutscene.marriedNPC.SetAnimationStatePermanent(7, Direction.West);
      yield return (object) new WaitForSeconds(0.5f);
      ParticleManager.Instance.InstantiateAnimation(SingletonBehaviour<Prefabs>.Instance.WeddingHeart, new Vector3((float) (((double) marriageCutscene.marriedNPC.transform.position.x + (double) Player.Instance.transform.position.x) / 2.0), (float) (((double) marriageCutscene.marriedNPC.transform.position.y + (double) Player.Instance.transform.position.y) / 2.0), -1.13388348f));
      Player.Instance.Emote((byte) 5);
      yield return (object) new WaitForSeconds(0.5f);
      marriageCutscene.marriedNPC.SetAnimationStatePermanent(0, Direction.West);
    }
    else
    {
      yield return (object) marriageCutscene.DialogueSingleNoResponse(ScriptLocalization.Wedding_Ceremony_D9, false);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(marriageCutscene.\u003CSceneRoutine\u003Eb__60_1), new UnityAction(((Cutscene) marriageCutscene).Continue));
      yield return (object) marriageCutscene.WaitForContinue();
      yield return (object) marriageCutscene.DialogueSingleNoResponse(ScriptLocalization.Wedding_Ceremony_D10, false);
    }
    yield return (object) new WaitForSeconds(2.6f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(marriageCutscene.\u003CSceneRoutine\u003Eb__60_2), new UnityAction(((Cutscene) marriageCutscene).Continue));
    yield return (object) marriageCutscene.WaitForContinue();
    marriageCutscene.Complete();
  }

  private void SetNPCOneLiners()
  {
    this.anne.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Anne_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.catherine.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Catherine_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThanksExcited)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.claude.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Claude_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.darius.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Darius_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Darius_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.donovan.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Donovan_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Donovan_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.iris.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Iris_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.jun.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Jun_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.kitty.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Kitty_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Thanks)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.liam.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Liam_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.lucia.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Lucia_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.lynn.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Lynn_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Lynn_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.nathaniel.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Nathaniel_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Nathaniel_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.vaan.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Vaan_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.wornhardt.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Wornhardt_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.xyla.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Xyla_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Xyla_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.wesley.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Wesley_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Wesley_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.kai.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Kai_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Kai_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.vivi.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Vivi_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Vivi_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.miyeon.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Miyeon_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Miyeon_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.shang.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Shang_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Shang_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.lucius.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Lucius_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Thanks)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.zaria.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Zaria_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Zaria_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.karish.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Karish_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Karish_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.elyssia.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Elyissa_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Thanks)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.thorian.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Thorian_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Thanks)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.emmett.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Emmett_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Emmett_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.peter.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Peter_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.kara.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Kara_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Kara_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.tonya.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Tonya_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Tonya_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.giuseppe.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Giuseppe_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Giuseppe_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.emma.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Emma_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Emma_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.elizabeth.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Elizabeth_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Elizabeth_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.topi.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Topi_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MaybeLater)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.pod.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Pod_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_Pod_O1)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_Bernard_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThankYou)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
  }

  private void DisableNPC()
  {
    string npcToMarry = this.npcToMarry;
    // ISSUE: reference to a compiler-generated method
    switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(npcToMarry))
    {
      case 82695728:
        if (!(npcToMarry == "Zaria"))
          break;
        this.zaria.gameObject.SetActive(false);
        break;
      case 212006823:
        if (!(npcToMarry == "Elyssia"))
          break;
        this.elyssia.gameObject.SetActive(false);
        break;
      case 240145946:
        if (!(npcToMarry == "Wornhardt"))
          break;
        this.wornhardt.gameObject.SetActive(false);
        break;
      case 672137015:
        if (!(npcToMarry == "Claude"))
          break;
        this.claude.gameObject.SetActive(false);
        break;
      case 722107267:
        if (!(npcToMarry == "Karish"))
          break;
        this.karish.gameObject.SetActive(false);
        break;
      case 901107324:
        if (!(npcToMarry == "Donovan"))
          break;
        this.donovan.gameObject.SetActive(false);
        break;
      case 1095679858:
        if (!(npcToMarry == "Lynn"))
          break;
        this.lynn.gameObject.SetActive(false);
        break;
      case 1148609073:
        if (!(npcToMarry == "Vivi"))
          break;
        this.vivi.gameObject.SetActive(false);
        break;
      case 1187066338:
        if (!(npcToMarry == "Jun"))
          break;
        this.jun.gameObject.SetActive(false);
        break;
      case 1193249308:
        if (!(npcToMarry == "Miyeon"))
          break;
        this.miyeon.gameObject.SetActive(false);
        break;
      case 1304169048:
        if (!(npcToMarry == "Thorian"))
          break;
        this.thorian.gameObject.SetActive(false);
        break;
      case 1349754343:
        if (!(npcToMarry == "Anne"))
          break;
        this.anne.gameObject.SetActive(false);
        break;
      case 1879472056:
        if (!(npcToMarry == "Liam"))
          break;
        this.liam.gameObject.SetActive(false);
        break;
      case 1900052186:
        if (!(npcToMarry == "Shang"))
          break;
        this.shang.gameObject.SetActive(false);
        break;
      case 2047713598:
        if (!(npcToMarry == "Lucius"))
          break;
        this.lucius.gameObject.SetActive(false);
        break;
      case 2187006880:
        if (!(npcToMarry == "Kitty"))
          break;
        this.kitty.gameObject.SetActive(false);
        break;
      case 2420441721:
        if (!(npcToMarry == "Xyla"))
          break;
        this.xyla.gameObject.SetActive(false);
        break;
      case 2566288759:
        if (!(npcToMarry == "Darius"))
          break;
        this.darius.gameObject.SetActive(false);
        break;
      case 2770332896:
        if (!(npcToMarry == "Wesley"))
          break;
        this.wesley.gameObject.SetActive(false);
        break;
      case 2933351366:
        if (!(npcToMarry == "Iris"))
          break;
        this.iris.gameObject.SetActive(false);
        break;
      case 2967287925:
        if (!(npcToMarry == "Lucia"))
          break;
        this.lucia.gameObject.SetActive(false);
        break;
      case 2997951036:
        if (!(npcToMarry == "Catherine"))
          break;
        this.catherine.gameObject.SetActive(false);
        break;
      case 3156368639:
        if (!(npcToMarry == "Nathaniel"))
          break;
        this.nathaniel.gameObject.SetActive(false);
        break;
      case 3463935375:
        if (!(npcToMarry == "Vaan"))
          break;
        this.vaan.gameObject.SetActive(false);
        break;
      case 3574614088:
        if (!(npcToMarry == "Kai"))
          break;
        this.kai.gameObject.SetActive(false);
        break;
    }
  }

  private NPCAI GetNPC()
  {
    switch (this.npcToMarry)
    {
      case "Anne":
        this.npcTitle = ScriptLocalization.Wedding_Title_Anne;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Anne;
        this.npcVows = ScriptLocalization.Wedding_Vows_Anne;
        return this.anne;
      case "Catherine":
        this.npcTitle = ScriptLocalization.Wedding_Title_Catherine;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Catherine;
        this.npcVows = ScriptLocalization.Wedding_Vows_Catherine;
        return this.catherine;
      case "Claude":
        this.npcTitle = ScriptLocalization.Wedding_Title_Claude;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Claude;
        this.npcVows = ScriptLocalization.Wedding_Vows_Claude;
        return this.claude;
      case "Darius":
        this.npcTitle = ScriptLocalization.Wedding_Title_WG;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Darius;
        this.npcVows = ScriptLocalization.Wedding_Vows_Darius;
        return this.darius;
      case "Donovan":
        this.npcTitle = ScriptLocalization.Wedding_Title_WG;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Donovan;
        this.npcVows = ScriptLocalization.Wedding_Vows_Donovan;
        return this.donovan;
      case "Elyssia":
        this.npcTitle = ScriptLocalization.Wedding_Title_GreatCity;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Elyssia;
        this.npcVows = ScriptLocalization.Wedding_Vows_Elyssia;
        return this.elyssia;
      case "Iris":
        this.npcTitle = ScriptLocalization.Wedding_Title_NV;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Iris;
        this.npcVows = ScriptLocalization.Wedding_Vows_Iris;
        return this.iris;
      case "Jun":
        this.npcTitle = ScriptLocalization.Wedding_Title_Jun;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Jun;
        this.npcVows = ScriptLocalization.Wedding_Vows_Jun;
        return this.jun;
      case "Kai":
        this.npcTitle = ScriptLocalization.Wedding_Title_Kai;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Kai;
        this.npcVows = ScriptLocalization.Wedding_Vows_Kai;
        return this.kai;
      case "Karish":
        this.npcTitle = ScriptLocalization.Wedding_Title_BSD;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Karish;
        this.npcVows = ScriptLocalization.Wedding_Vows_Karish;
        return this.karish;
      case "Kitty":
        this.npcTitle = ScriptLocalization.Wedding_Title_Kitty;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Kitty;
        this.npcVows = ScriptLocalization.Wedding_Vows_Kitty;
        return this.kitty;
      case "Liam":
        this.npcTitle = ScriptLocalization.Wedding_Title_Liam;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Liam;
        this.npcVows = ScriptLocalization.Wedding_Vows_Liam;
        return this.liam;
      case "Lucia":
        this.npcTitle = ScriptLocalization.Wedding_Title_Lucia;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Lucia;
        this.npcVows = ScriptLocalization.Wedding_Vows_Lucia;
        return this.lucia;
      case "Lucius":
        this.npcTitle = ScriptLocalization.Wedding_Title_NV;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Lucius;
        this.npcVows = ScriptLocalization.Wedding_Vows_Lucius;
        return this.lucius;
      case "Miyeon":
        this.npcTitle = ScriptLocalization.Wedding_Title_Miyeon;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Miyeon;
        this.npcVows = ScriptLocalization.Wedding_Vows_Miyeon;
        return this.miyeon;
      case "Nathaniel":
        this.npcTitle = ScriptLocalization.Wedding_Title_Nathaniel;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Nathaniel;
        this.npcVows = ScriptLocalization.Wedding_Vows_Nathaniel;
        return this.nathaniel;
      case "Shang":
        this.npcTitle = ScriptLocalization.Wedding_Title_Shang;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Shang;
        this.npcVows = ScriptLocalization.Wedding_Vows_Shang;
        return this.shang;
      case "Thorian":
        this.npcTitle = ScriptLocalization.Wedding_Title_GreatCity;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Thorian;
        this.npcVows = ScriptLocalization.Wedding_Vows_Thorian;
        return this.thorian;
      case "Vaan":
        this.npcTitle = ScriptLocalization.Wedding_Title_NV;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Vaan;
        this.npcVows = ScriptLocalization.Wedding_Vows_Vaan;
        return this.vaan;
      case "Vivi":
        this.npcTitle = ScriptLocalization.Wedding_Title_Vivi;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Vivi;
        this.npcVows = ScriptLocalization.Wedding_Vows_Vivi;
        return this.vivi;
      case "Wesley":
        this.npcTitle = ScriptLocalization.Wedding_Title_NV;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Wesley;
        this.npcVows = ScriptLocalization.Wedding_Vows_Wesley;
        return this.wesley;
      case "Wornhardt":
        this.npcTitle = ScriptLocalization.Wedding_Title_Wornhardt;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Wornhardt;
        this.npcVows = ScriptLocalization.Wedding_Vows_Wornhardt;
        return this.wornhardt;
      case "Xyla":
        this.npcTitle = ScriptLocalization.Wedding_Title_WG;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Xyla;
        this.npcVows = ScriptLocalization.Wedding_Vows_Xyla;
        return this.xyla;
      case "Zaria":
        this.npcTitle = ScriptLocalization.Wedding_Title_BSD;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Zaria;
        this.npcVows = ScriptLocalization.Wedding_Vows_Zaria;
        return this.zaria;
      default:
        this.npcTitle = ScriptLocalization.Wedding_Title_Lynn;
        this.npcSpeech = ScriptLocalization.Wedding_Speech_Lynn;
        this.npcVows = ScriptLocalization.Wedding_Vows_Lynn;
        return this.lynn;
    }
  }

  public void Disable() => DestroyUtilities.DestroyDebug((Object) this.gameObject);

  private void HideNPCS()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley"))
    {
      foreach (GameObject gameObject in this.wesleyLocked)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKai"))
    {
      foreach (GameObject gameObject in this.kaiLocked)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedVivi"))
    {
      foreach (GameObject gameObject in this.viviLocked)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedMiyeon"))
    {
      foreach (GameObject gameObject in this.miyeonLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedShang"))
    {
      foreach (GameObject gameObject in this.shangLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CuredZaria"))
    {
      foreach (GameObject gameObject in this.zariaLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKarish"))
    {
      foreach (GameObject gameObject in this.karishLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedElyssia"))
    {
      foreach (GameObject gameObject in this.elyssiaLock)
        gameObject.gameObject.SetActive(false);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedThorian"))
      return;
    foreach (GameObject gameObject in this.thorianLock)
      gameObject.gameObject.SetActive(false);
  }
}
