// Decompiled with JetBrains decompiler
// Type: Wish.SecretSantaEventCutscene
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

public class SecretSantaEventCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  private bool participatingInEvent;
  [SerializeField]
  private GameObject npcsScattered;
  [SerializeField]
  private GameObject npcsSecretSanta;
  [SerializeField]
  private GameObject npcsPostSecretSanta;
  [SerializeField]
  private NPCAI bernard1;
  [SerializeField]
  private NPCAI bernard2;
  [SerializeField]
  private NPCAI[] npcs;
  private string[] rnpcs = new string[25]
  {
    "Anne",
    "Lynn",
    "Donovan",
    "Vaan",
    "Xyla",
    "Nathaniel",
    "Jun",
    "Liam",
    "Catherine",
    "Claude",
    "Kitty",
    "Wornhardt",
    "Darius",
    "Lucia",
    "Iris",
    "Wesley",
    "Kai",
    "Vivi",
    "Miyeon",
    "Shang",
    "Lucius",
    "Karish",
    "Zaria",
    "Thorian",
    "Elyssia"
  };
  private string santaPick;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    SecretSantaEventCutscene santaEventCutscene = this;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SecretSantaGaveGift"))
      santaEventCutscene.participatingInEvent = true;
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    if (!santaEventCutscene.participatingInEvent)
    {
      santaEventCutscene.npcsScattered.SetActive(true);
      yield return (object) santaEventCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_StartSecretSanta_D1, true);
      santaEventCutscene.SetBernardOneLiner();
      santaEventCutscene.Complete();
    }
    else
    {
      yield return (object) santaEventCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_StartSecretSanta_D2, true);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(santaEventCutscene.\u003CSceneRoutine\u003Eb__11_0), new UnityAction(((Cutscene) santaEventCutscene).Continue));
      yield return (object) santaEventCutscene.WaitForContinue();
      yield return (object) santaEventCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_StartSecretSanta_D3, false);
      yield return (object) santaEventCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_StartSecretSanta_D4, false);
      yield return (object) santaEventCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_StartSecretSanta_D5, false);
      yield return (object) santaEventCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_StartSecretSanta_D6, false);
      santaEventCutscene.PickSecretSanta();
      yield return (object) santaEventCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_StartSecretSanta_D7, false);
      yield return (object) new WaitForSeconds(0.25f);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(santaEventCutscene.\u003CSceneRoutine\u003Eb__11_1), new UnityAction(((Cutscene) santaEventCutscene).Continue));
      yield return (object) santaEventCutscene.WaitForContinue();
    }
  }

  private void PickSecretSanta()
  {
    this.santaPick = this.rnpcs[Random.Range(0, this.rnpcs.Length)];
    this.AssignSantaPick();
  }

  private void AssignSantaPick()
  {
    if (this.santaPick == "Vivi" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedVivi"))
      this.PickSecretSanta();
    else if (this.santaPick == "Kai" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKai"))
      this.PickSecretSanta();
    else if (this.santaPick == "Miyeon" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedMiyeon"))
      this.PickSecretSanta();
    else if (this.santaPick == "Shang" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedShang"))
      this.PickSecretSanta();
    else if (this.santaPick == "Karish" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKarish"))
      this.PickSecretSanta();
    else if (this.santaPick == "Zaria" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CuredZaria"))
      this.PickSecretSanta();
    else if (this.santaPick == "Elyssia" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedElyssia"))
      this.PickSecretSanta();
    else if (this.santaPick == "Thorian" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedThorian"))
    {
      this.PickSecretSanta();
    }
    else
    {
      Debug.Log((object) ("Santa Pick: " + this.santaPick));
      string santaPick = this.santaPick;
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(santaPick))
      {
        case 82695728:
          if (!(santaPick == "Zaria"))
            break;
          Player.Instance.Inventory.AddItem(21134, 1, true);
          break;
        case 212006823:
          if (!(santaPick == "Elyssia"))
            break;
          Player.Instance.Inventory.AddItem(21136, 1, true);
          break;
        case 240145946:
          if (!(santaPick == "Wornhardt"))
            break;
          Player.Instance.Inventory.AddItem(21120, 1, true);
          break;
        case 672137015:
          if (!(santaPick == "Claude"))
            break;
          Player.Instance.Inventory.AddItem(21109, 1, true);
          break;
        case 722107267:
          if (!(santaPick == "Karish"))
            break;
          Player.Instance.Inventory.AddItem(21135, 1, true);
          break;
        case 901107324:
          if (!(santaPick == "Donovan"))
            break;
          Player.Instance.Inventory.AddItem(21111, 1, true);
          break;
        case 1095679858:
          if (!(santaPick == "Lynn"))
            break;
          Player.Instance.Inventory.AddItem(21117, 1, true);
          break;
        case 1148609073:
          if (!(santaPick == "Vivi"))
            break;
          Player.Instance.Inventory.AddItem(21128, 1, true);
          break;
        case 1187066338:
          if (!(santaPick == "Jun"))
            break;
          Player.Instance.Inventory.AddItem(21113, 1, true);
          break;
        case 1193249308:
          if (!(santaPick == "Miyeon"))
            break;
          Player.Instance.Inventory.AddItem(21132, 1, true);
          break;
        case 1304169048:
          if (!(santaPick == "Thorian"))
            break;
          Player.Instance.Inventory.AddItem(21137, 1, true);
          break;
        case 1349754343:
          if (!(santaPick == "Anne"))
            break;
          Player.Instance.Inventory.AddItem(21107, 1, true);
          break;
        case 1879472056:
          if (!(santaPick == "Liam"))
            break;
          Player.Instance.Inventory.AddItem(21115, 1, true);
          break;
        case 1900052186:
          if (!(santaPick == "Shang"))
            break;
          Player.Instance.Inventory.AddItem(21133, 1, true);
          break;
        case 2047713598:
          if (!(santaPick == "Lucius"))
            break;
          Player.Instance.Inventory.AddItem(21131, 1, true);
          break;
        case 2187006880:
          if (!(santaPick == "Kitty"))
            break;
          Player.Instance.Inventory.AddItem(21114, 1, true);
          break;
        case 2420441721:
          if (!(santaPick == "Xyla"))
            break;
          Player.Instance.Inventory.AddItem(21121, 1, true);
          break;
        case 2566288759:
          if (!(santaPick == "Darius"))
            break;
          Player.Instance.Inventory.AddItem(21110, 1, true);
          break;
        case 2770332896:
          if (!(santaPick == "Wesley"))
            break;
          Player.Instance.Inventory.AddItem(21126, 1, true);
          break;
        case 2933351366:
          if (!(santaPick == "Iris"))
            break;
          Player.Instance.Inventory.AddItem(21112, 1, true);
          break;
        case 2967287925:
          if (!(santaPick == "Lucia"))
            break;
          Player.Instance.Inventory.AddItem(21116, 1, true);
          break;
        case 2997951036:
          if (!(santaPick == "Catherine"))
            break;
          Player.Instance.Inventory.AddItem(21108, 1, true);
          break;
        case 3156368639:
          if (!(santaPick == "Nathaniel"))
            break;
          Player.Instance.Inventory.AddItem(21118, 1, true);
          break;
        case 3463935375:
          if (!(santaPick == "Vaan"))
            break;
          Player.Instance.Inventory.AddItem(21119, 1, true);
          break;
        case 3574614088:
          if (!(santaPick == "Kai"))
            break;
          Player.Instance.Inventory.AddItem(21127, 1, true);
          break;
      }
    }
  }

  private void SetOneLiners(NPCAI npc)
  {
    string response = "test";
    bool isCorrect = false;
    if (this.santaPick == npc.OriginalName)
    {
      isCorrect = true;
      switch (npc.OriginalName)
      {
        case "Anne":
          response = ScriptLocalization.WinterFest_SecretSanta_Anne_OL1;
          break;
        case "Catherine":
          response = ScriptLocalization.WinterFest_SecretSanta_Catherine_OL1;
          break;
        case "Claude":
          response = ScriptLocalization.WinterFest_SecretSanta_Claude_OL1;
          break;
        case "Darius":
          response = ScriptLocalization.WinterFest_SecretSanta_Darius_OL1;
          break;
        case "Donovan":
          response = ScriptLocalization.WinterFest_SecretSanta_Donovan_OL1;
          break;
        case "Elyssia":
          response = ScriptLocalization.WinterFest_SecretSanta_Elyssia_OL1;
          break;
        case "Iris":
          response = ScriptLocalization.WinterFest_SecretSanta_Iris_OL1;
          break;
        case "Jun":
          response = ScriptLocalization.WinterFest_SecretSanta_Jun_OL1;
          break;
        case "Kai":
          response = ScriptLocalization.WinterFest_SecretSanta_Kai_OL1;
          break;
        case "Karish":
          response = ScriptLocalization.WinterFest_SecretSanta_Karish_OL1;
          break;
        case "Kitty":
          response = ScriptLocalization.WinterFest_SecretSanta_Kitty_OL1;
          break;
        case "Liam":
          response = ScriptLocalization.WinterFest_SecretSanta_Liam_OL1;
          break;
        case "Lucia":
          response = ScriptLocalization.WinterFest_SecretSanta_Lucia_OL1;
          break;
        case "Lucius":
          response = ScriptLocalization.WinterFest_SecretSanta_Lucius_OL1;
          break;
        case "Lynn":
          response = ScriptLocalization.WinterFest_SecretSanta_Lynn_OL1;
          break;
        case "Miyeon":
          response = ScriptLocalization.WinterFest_SecretSanta_Miyeon_OL1;
          break;
        case "Nathaniel":
          response = ScriptLocalization.WinterFest_SecretSanta_Nathaniel_OL1;
          break;
        case "Shang":
          response = ScriptLocalization.WinterFest_SecretSanta_Shang_OL1;
          break;
        case "Thorian":
          response = ScriptLocalization.WinterFest_SecretSanta_Thorian_OL1;
          break;
        case "Vaan":
          response = ScriptLocalization.WinterFest_SecretSanta_Vaan_OL1;
          break;
        case "Vivi":
          response = ScriptLocalization.WinterFest_SecretSanta_Vivi_OL1;
          break;
        case "Wesley":
          response = ScriptLocalization.WinterFest_SecretSanta_Wesley_OL1;
          break;
        case "Wornhardt":
          response = ScriptLocalization.WinterFest_SecretSanta_Wornhardt_OL1;
          break;
        case "Xyla":
          response = ScriptLocalization.WinterFest_SecretSanta_Xyla_OL1;
          break;
        case "Zaria":
          response = ScriptLocalization.WinterFest_SecretSanta_Zaria_OL1;
          break;
      }
    }
    else
    {
      switch (npc.OriginalName)
      {
        case "Anne":
          response = ScriptLocalization.WinterFest_SecretSanta_Anne_OL2;
          break;
        case "Catherine":
          response = ScriptLocalization.WinterFest_SecretSanta_Catherine_OL2;
          break;
        case "Claude":
          response = ScriptLocalization.WinterFest_SecretSanta_Claude_OL2;
          break;
        case "Darius":
          response = ScriptLocalization.WinterFest_SecretSanta_Darius_OL2;
          break;
        case "Donovan":
          response = ScriptLocalization.WinterFest_SecretSanta_Donovan_OL2;
          break;
        case "Elyssia":
          response = ScriptLocalization.WinterFest_SecretSanta_Elyssia_OL2;
          break;
        case "Iris":
          response = ScriptLocalization.WinterFest_SecretSanta_Iris_OL2;
          break;
        case "Jun":
          response = ScriptLocalization.WinterFest_SecretSanta_Jun_OL2;
          break;
        case "Kai":
          response = ScriptLocalization.WinterFest_SecretSanta_Kai_OL2;
          break;
        case "Karish":
          response = ScriptLocalization.WinterFest_SecretSanta_Karish_OL2;
          break;
        case "Kitty":
          response = ScriptLocalization.WinterFest_SecretSanta_Kitty_OL2;
          break;
        case "Liam":
          response = ScriptLocalization.WinterFest_SecretSanta_Liam_OL2;
          break;
        case "Lucia":
          response = ScriptLocalization.WinterFest_SecretSanta_Lucia_OL2;
          break;
        case "Lucius":
          response = ScriptLocalization.WinterFest_SecretSanta_Lucius_OL2;
          break;
        case "Lynn":
          response = ScriptLocalization.WinterFest_SecretSanta_Lynn_OL2;
          break;
        case "Miyeon":
          response = ScriptLocalization.WinterFest_SecretSanta_Miyeon_OL2;
          break;
        case "Nathaniel":
          response = ScriptLocalization.WinterFest_SecretSanta_Nathaniel_OL2;
          break;
        case "Shang":
          response = ScriptLocalization.WinterFest_SecretSanta_Shang_OL2;
          break;
        case "Thorian":
          response = ScriptLocalization.WinterFest_SecretSanta_Thorian_OL2;
          break;
        case "Vaan":
          response = ScriptLocalization.WinterFest_SecretSanta_Vaan_OL2;
          break;
        case "Vivi":
          response = ScriptLocalization.WinterFest_SecretSanta_Vivi_OL2;
          break;
        case "Wesley":
          response = ScriptLocalization.WinterFest_SecretSanta_Wesley_OL2;
          break;
        case "Wornhardt":
          response = ScriptLocalization.WinterFest_SecretSanta_Wornhardt_OL2;
          break;
        case "Xyla":
          response = ScriptLocalization.WinterFest_SecretSanta_Xyla_OL2;
          break;
        case "Zaria":
          response = ScriptLocalization.WinterFest_SecretSanta_Zaria_OL2;
          break;
      }
    }
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { "   " },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.WinterFest_SecretSanta_PlayerGuess1),
            action = (UnityAction) (() => WinterFestivalController.Instance.SecretSantaResponseDialogue(npc, response, isCorrect))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.WinterFest_SecretSanta_PlayerGuess2)
          }
        }
      }
    });
  }

  private void SetBernardOneLiner()
  {
    if (this.participatingInEvent)
    {
      this.bernard2.OverrideDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.WinterFest_SecretSanta_Bernard_OL
        },
        responses = new Dictionary<int, Response>()
        {
          {
            0,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
    }
    else
    {
      string response = ScriptLocalization.WinterFest_SecretSanta_EndEvent_O1;
      this.bernard1.OverrideDialogue(new DialogueNode()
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
              action = (UnityAction) (() => WinterFestivalController.Instance.SecretSantaResponseDialogue(this.bernard1, response, false))
            }
          }
        }
      });
    }
  }
}
