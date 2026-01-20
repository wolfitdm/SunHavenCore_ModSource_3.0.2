// Decompiled with JetBrains decompiler
// Type: Wish.SecretSantaEndEventCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SecretSantaEndEventCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private GameObject npcsPostSecretSanta;
  [SerializeField]
  private GameObject npcsScattered;
  [SerializeField]
  private string guesserName;
  [SerializeField]
  private string guesserResponse;
  [SerializeField]
  private NPCAI npcGuesser;
  [SerializeField]
  private NPCAI[] rnpcsGuessers;
  [SerializeField]
  private NPCAI[] npcs;
  [SerializeField]
  private NPCAI bernard;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    SecretSantaEndEventCutscene endEventCutscene = this;
    endEventCutscene.guesserName = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("SecretSantaGiftTo");
    endEventCutscene.GetNPCGuesser();
    yield return (object) new WaitForSeconds(0.25f);
    Vector3 position = endEventCutscene.npcGuesser.transform.position;
    Direction direction = endEventCutscene.npcGuesser.FacingDirection;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera.gameObject.SetActive(true);
      this.cinCamera.CameraRoutine();
      this.npcsPostSecretSanta.SetActive(true);
      this.npcGuesser.transform.position = new Vector3(186.5833f, 315.2518f);
      this.npcGuesser.FacingDirection = Direction.South;
      Player.Instance.transform.position = new Vector3(188.4583f, 315.2518f);
      Player.Instance.facingDirection = Direction.South;
    }), new UnityAction(((Cutscene) endEventCutscene).Continue));
    yield return (object) endEventCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) endEventCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_SecertSantaEnd_D1, true);
    Player.Instance.facingDirection = Direction.West;
    endEventCutscene.npcGuesser.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(endEventCutscene.npcGuesser.Bust, endEventCutscene.npcGuesser.NPCName);
    yield return (object) endEventCutscene.DialogueSingleNoResponse(endEventCutscene.guesserResponse, false);
    Player.Instance.facingDirection = Direction.South;
    endEventCutscene.npcGuesser.FacingDirection = Direction.South;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) endEventCutscene.DialogueSingle(ScriptLocalization.WinterFest_SecertSantaEnd_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LetsGo, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera.gameObject.SetActive(false);
      this.npcGuesser.transform.position = position;
      this.npcGuesser.FacingDirection = direction;
      this.npcsScattered.SetActive(true);
      this.npcsPostSecretSanta.SetActive(false);
      foreach (NPCAI npc in this.npcs)
        this.SetOneLiners(npc);
      this.SetBernardText();
      this.Complete();
    }), new UnityAction(((Cutscene) endEventCutscene).Continue));
    yield return (object) endEventCutscene.WaitForContinue();
  }

  private void GetNPCGuesser()
  {
    bool progressBoolCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SecretSantaGaveGoodGift");
    this.guesserName = this.guesserName.Replace("(Clone)", "");
    foreach (NPCAI rnpcsGuesser in this.rnpcsGuessers)
    {
      if (rnpcsGuesser.OriginalName == this.guesserName)
        this.npcGuesser = rnpcsGuesser;
    }
    if (progressBoolCharacter)
    {
      string guesserName = this.guesserName;
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(guesserName))
      {
        case 82695728:
          if (!(guesserName == "Zaria"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Zaria_OL1;
          break;
        case 212006823:
          if (!(guesserName == "Elyssia"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Elyssia_OL1;
          break;
        case 240145946:
          if (!(guesserName == "Wornhardt"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Wornhardt_OL1;
          break;
        case 672137015:
          if (!(guesserName == "Claude"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Claude_OL1;
          break;
        case 722107267:
          if (!(guesserName == "Karish"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Karish_OL1;
          break;
        case 901107324:
          if (!(guesserName == "Donovan"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Donovan_OL1;
          break;
        case 1095679858:
          if (!(guesserName == "Lynn"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Lynn_OL1;
          break;
        case 1148609073:
          if (!(guesserName == "Vivi"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Vivi_OL1;
          break;
        case 1187066338:
          if (!(guesserName == "Jun"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Jun_OL1;
          break;
        case 1193249308:
          if (!(guesserName == "Miyeon"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Miyeon_OL1;
          break;
        case 1304169048:
          if (!(guesserName == "Thorian"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Thorian_OL1;
          break;
        case 1349754343:
          if (!(guesserName == "Anne"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Anne_OL1;
          break;
        case 1879472056:
          if (!(guesserName == "Liam"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Liam_OL1;
          break;
        case 1900052186:
          if (!(guesserName == "Shang"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Shang_OL1;
          break;
        case 2047713598:
          if (!(guesserName == "Lucius"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Lucius_OL1;
          break;
        case 2187006880:
          if (!(guesserName == "Kitty"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Kitty_OL1;
          break;
        case 2420441721:
          if (!(guesserName == "Xyla"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Xyla_OL1;
          break;
        case 2566288759:
          if (!(guesserName == "Darius"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Darius_OL1;
          break;
        case 2770332896:
          if (!(guesserName == "Wesley"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Wesley_OL1;
          break;
        case 2933351366:
          if (!(guesserName == "Iris"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Iris_OL1;
          break;
        case 2967287925:
          if (!(guesserName == "Lucia"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Lucia_OL1;
          break;
        case 2997951036:
          if (!(guesserName == "Catherine"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Catherine_OL1;
          break;
        case 3156368639:
          if (!(guesserName == "Nathaniel"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Nathaniel_OL1;
          break;
        case 3463935375:
          if (!(guesserName == "Vaan"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Vaan_OL1;
          break;
        case 3574614088:
          if (!(guesserName == "Kai"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Kai_OL1;
          break;
      }
    }
    else
    {
      string guesserName = this.guesserName;
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(guesserName))
      {
        case 82695728:
          if (!(guesserName == "Zaria"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Zaria_OL2;
          break;
        case 212006823:
          if (!(guesserName == "Elyssia"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Elyssia_OL2;
          break;
        case 240145946:
          if (!(guesserName == "Wornhardt"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Wornhardt_OL2;
          break;
        case 672137015:
          if (!(guesserName == "Claude"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Claude_OL2;
          break;
        case 722107267:
          if (!(guesserName == "Karish"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Karish_OL2;
          break;
        case 901107324:
          if (!(guesserName == "Donovan"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Donovan_OL2;
          break;
        case 1095679858:
          if (!(guesserName == "Lynn"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Lynn_OL2;
          break;
        case 1148609073:
          if (!(guesserName == "Vivi"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Vivi_OL2;
          break;
        case 1187066338:
          if (!(guesserName == "Jun"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Jun_OL2;
          break;
        case 1193249308:
          if (!(guesserName == "Miyeon"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Miyeon_OL2;
          break;
        case 1304169048:
          if (!(guesserName == "Thorian"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Thorian_OL2;
          break;
        case 1349754343:
          if (!(guesserName == "Anne"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Anne_OL2;
          break;
        case 1879472056:
          if (!(guesserName == "Liam"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Liam_OL2;
          break;
        case 1900052186:
          if (!(guesserName == "Shang"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Shang_OL2;
          break;
        case 2047713598:
          if (!(guesserName == "Lucius"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Lucius_OL2;
          break;
        case 2187006880:
          if (!(guesserName == "Kitty"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Kitty_OL2;
          break;
        case 2420441721:
          if (!(guesserName == "Xyla"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Xyla_OL2;
          break;
        case 2566288759:
          if (!(guesserName == "Darius"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Darius_OL2;
          break;
        case 2770332896:
          if (!(guesserName == "Wesley"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Wesley_OL2;
          break;
        case 2933351366:
          if (!(guesserName == "Iris"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Iris_OL2;
          break;
        case 2967287925:
          if (!(guesserName == "Lucia"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Lucia_OL2;
          break;
        case 2997951036:
          if (!(guesserName == "Catherine"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Catherine_OL2;
          break;
        case 3156368639:
          if (!(guesserName == "Nathaniel"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Nathaniel_OL2;
          break;
        case 3463935375:
          if (!(guesserName == "Vaan"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Vaan_OL2;
          break;
        case 3574614088:
          if (!(guesserName == "Kai"))
            break;
          this.guesserResponse = ScriptLocalization.WinterFest_SecretSantaEnd_Kai_OL2;
          break;
      }
    }
  }

  private void SetOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.WinterFest_EndEvent_Anne_OL2;
        break;
      case "Camila":
        str = ScriptLocalization.WinterFest_EndEvent_Camila_OL2;
        break;
      case "Catherine":
        str = ScriptLocalization.WinterFest_EndEvent_Catherine_OL2;
        break;
      case "Claude":
        str = ScriptLocalization.WinterFest_EndEvent_Claude_OL2;
        break;
      case "Darius":
        str = ScriptLocalization.WinterFest_EndEvent_Darius_OL2;
        break;
      case "Donovan":
        str = ScriptLocalization.WinterFest_EndEvent_Donovan_OL2;
        break;
      case "Elizabeth":
        str = ScriptLocalization.WinterFest_EndEvent_Elizabeth_OL2;
        break;
      case "Elyssia":
        str = ScriptLocalization.WinterFest_EndEvent_Elyssia_OL2;
        break;
      case "Emma":
        str = ScriptLocalization.WinterFest_EndEvent_Emma_OL2;
        break;
      case "Emmett":
        str = ScriptLocalization.WinterFest_EndEvent_Emmett_OL2;
        break;
      case "Giuseppe":
        str = ScriptLocalization.WinterFest_EndEvent_Giuseppe_OL2;
        break;
      case "Iris":
        str = ScriptLocalization.WinterFest_EndEvent_Iris_OL2;
        break;
      case "Jun":
        str = ScriptLocalization.WinterFest_EndEvent_Jun_OL2;
        break;
      case "Kai":
        str = ScriptLocalization.WinterFest_EndEvent_Kai_OL2;
        break;
      case "Kara":
        str = ScriptLocalization.WinterFest_EndEvent_Kara_OL2;
        break;
      case "Karish":
        str = ScriptLocalization.WinterFest_EndEvent_Karish_OL2;
        break;
      case "Kitty":
        str = ScriptLocalization.WinterFest_EndEvent_Kitty_OL2;
        break;
      case "Liam":
        str = ScriptLocalization.WinterFest_EndEvent_Liam_OL2;
        break;
      case "Lucia":
        str = ScriptLocalization.WinterFest_EndEvent_Lucia_OL2;
        break;
      case "Lucius":
        str = ScriptLocalization.WinterFest_EndEvent_Lucius_OL2;
        break;
      case "Lynn":
        str = ScriptLocalization.WinterFest_EndEvent_Lynn_OL2;
        break;
      case "Mari":
        str = ScriptLocalization.WinterFest_EndEvent_Mari_OL2;
        break;
      case "Miyeon":
        str = ScriptLocalization.WinterFest_EndEvent_Miyeon_OL2;
        break;
      case "Nathaniel":
        str = ScriptLocalization.WinterFest_EndEvent_Nathaniel_OL2;
        break;
      case "Pod":
        str = ScriptLocalization.WinterFest_EndEvent_Pod_OL2;
        break;
      case "Raimi":
        str = ScriptLocalization.WinterFest_EndEvent_Raimi_OL2;
        break;
      case "Ronald":
        str = ScriptLocalization.WinterFest_EndEvent_Ronald_OL2;
        break;
      case "Roza":
        str = ScriptLocalization.WinterFest_EndEvent_Roza_OL2;
        break;
      case "Shang":
        str = ScriptLocalization.WinterFest_EndEvent_Shang_OL2;
        break;
      case "Thorian":
        str = ScriptLocalization.WinterFest_EndEvent_Thorian_OL2;
        break;
      case "Tonya":
        str = ScriptLocalization.WinterFest_EndEvent_Tonya_OL2;
        break;
      case "Topi":
        str = ScriptLocalization.WinterFest_EndEvent_Topi_OL2;
        break;
      case "Vaan":
        str = ScriptLocalization.WinterFest_EndEvent_Vaan_OL2;
        break;
      case "Vivi":
        str = ScriptLocalization.WinterFest_EndEvent_Vivi_OL2;
        break;
      case "Wesley":
        str = ScriptLocalization.WinterFest_EndEvent_Wesley_OL2;
        break;
      case "Wornhardt":
        str = ScriptLocalization.WinterFest_EndEvent_Wornhardt_OL2;
        break;
      case "Xyla":
        str = ScriptLocalization.WinterFest_EndEvent_Xyla_OL2;
        break;
      case "Zaria":
        str = ScriptLocalization.WinterFest_EndEvent_Zaria_OL2;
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

  private void SetBernardText()
  {
    string response = ScriptLocalization.WinterFest_SecretSanta_EndEvent_O1;
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.WinterFest_SecretSanta_EndEvent_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImReady),
            action = (UnityAction) (() => WinterFestivalController.Instance.ReturnToPlayerFarm())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NotYet),
            action = (UnityAction) (() => WinterFestivalController.Instance.SecretSantaResponseDialogue(this.bernard, response, false))
          }
        }
      }
    });
  }
}
