// Decompiled with JetBrains decompiler
// Type: Wish.WinterFestFeastCutscene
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

public class WinterFestFeastCutscene : Cutscene
{
  [SerializeField]
  private SecretSantaEventCutscene secretSantaEventCutscene;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private bool isSoupGood;
  [SerializeField]
  private GameObject npcsGrouped;
  [SerializeField]
  private GameObject npcsSitting;
  [SerializeField]
  private GameObject npcsScattered;
  [SerializeField]
  private GameObject emptyTable;
  [SerializeField]
  private NPCAI[] npcs;
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private NPCAI nathaniel;
  [SerializeField]
  private NPCAI wornhardt;
  [SerializeField]
  private NPCAI jun;
  [SerializeField]
  private NPCAI kitty;
  [SerializeField]
  private NPCAI xyla;
  [SerializeField]
  private NPCAI iris;
  [SerializeField]
  private NPCAI claude;
  [SerializeField]
  private NPCAI bernard;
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

  public override void Initialize()
  {
    base.Initialize();
    if (Player.Instance.QuestList.HasQuest("WinterFestival3Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BernardWinterFestIntroCutscene", false);
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.HideNPCS));
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    foreach (NPCAI npc in this.npcs)
    {
      if (this.isSoupGood)
        this.SetNPCGoodOneLiners(npc);
      else
        this.SetNPCBadOneLiners(npc);
    }
    this.SetBernardText();
  }

  protected override IEnumerator SceneRoutine()
  {
    WinterFestFeastCutscene festFeastCutscene = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    festFeastCutscene.isSoupGood = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("SoupBundle");
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(true);
      this.cinCamera01.CameraRoutine();
      this.npcsGrouped.SetActive(true);
      Player.Instance.transform.position = new Vector3(174.11f, 312.37f);
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) festFeastCutscene).Continue));
    yield return (object) festFeastCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(festFeastCutscene.lucia.Bust, festFeastCutscene.lucia.NPCName);
    int response = 0;
    yield return (object) festFeastCutscene.DialogueSingle(ScriptLocalization.WinterFest_Feast_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_Feast_O1A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.WinterFest_Feast_O1B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D2, false);
    else
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D3, false);
    yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D4, false);
    yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D5, false);
    yield return (object) festFeastCutscene.DialogueSingle(ScriptLocalization.WinterFest_Feast_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_Feast_O6A, (UnityAction) null),
      (ScriptLocalization.WinterFest_Feast_O6B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
      this.cinCamera02.CameraRoutine();
      Player.Instance.transform.position = new Vector3(174.22f, 319.9f);
      Player.Instance.facingDirection = Direction.North;
      this.npcsGrouped.SetActive(false);
      this.npcsSitting.SetActive(true);
      this.emptyTable.SetActive(false);
    }), new UnityAction(((Cutscene) festFeastCutscene).Continue));
    yield return (object) festFeastCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    if (festFeastCutscene.isSoupGood)
    {
      DialogueController.Instance.SetDialogueBustVisuals(festFeastCutscene.nathaniel.Bust, festFeastCutscene.nathaniel.NPCName);
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D7, false);
      DialogueController.Instance.SetDialogueBustVisuals(festFeastCutscene.kitty.Bust, festFeastCutscene.kitty.NPCName);
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D8, true);
      yield return (object) new WaitForSeconds(0.5f);
      DialogueController.Instance.SetDialogueBustVisuals(festFeastCutscene.jun.Bust, festFeastCutscene.jun.NPCName);
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D9, false);
      DialogueController.Instance.SetDialogueBustVisuals(festFeastCutscene.claude.Bust, festFeastCutscene.claude.NPCName);
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D10, true);
      yield return (object) new WaitForSeconds(0.25f);
      DialogueController.Instance.SetDialogueBustVisuals(festFeastCutscene.wornhardt.Bust, festFeastCutscene.wornhardt.NPCName);
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D11, true);
    }
    else
    {
      DialogueController.Instance.SetDialogueBustVisuals(festFeastCutscene.xyla.Bust, festFeastCutscene.xyla.NPCName);
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D12, true);
      yield return (object) new WaitForSeconds(0.5f);
      DialogueController.Instance.SetDialogueBustVisuals(festFeastCutscene.iris.Bust, festFeastCutscene.iris.NPCName);
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D13, false);
      DialogueController.Instance.SetDialogueBustVisuals(festFeastCutscene.nathaniel.Bust, festFeastCutscene.nathaniel.NPCName);
      yield return (object) festFeastCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_Feast_D14, false);
    }
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 180f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(174.2083f, 312.4233f);
      Player.Instance.facingDirection = Direction.South;
      this.cinCamera02.gameObject.SetActive(false);
      this.cinCamera02.CameraRoutine();
      this.npcsSitting.SetActive(false);
      this.npcsScattered.SetActive(true);
      this.emptyTable.SetActive(true);
      this.Complete();
    }), new UnityAction(((Cutscene) festFeastCutscene).Continue));
    yield return (object) festFeastCutscene.WaitForContinue();
  }

  private void SetBernardText()
  {
    string response = ScriptLocalization.WinterFest_StartSecertSanta_O1;
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.WinterFest_StartSecertSanta_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImReady),
            action = (UnityAction) (() => this.secretSantaEventCutscene.Begin())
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

  private void SetNPCGoodOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.WinterFest_Feast_Anne_OL1;
        break;
      case "Camila":
        str = ScriptLocalization.WinterFest_Feast_Camila_OL1;
        break;
      case "Catherine":
        str = ScriptLocalization.WinterFest_Feast_Catherine_OL1;
        break;
      case "Claude":
        str = ScriptLocalization.WinterFest_Feast_Claude_OL1;
        break;
      case "Darius":
        str = ScriptLocalization.WinterFest_Feast_Darius_OL1;
        break;
      case "Donovan":
        str = ScriptLocalization.WinterFest_Feast_Donovan_OL1;
        break;
      case "Elizabeth":
        str = ScriptLocalization.WinterFest_Feast_Elizabeth_OL1;
        break;
      case "Elyssia":
        str = ScriptLocalization.WinterFest_Feast_Elyssia_OL1;
        break;
      case "Emma":
        str = ScriptLocalization.WinterFest_Feast_Emma_OL1;
        break;
      case "Emmett":
        str = ScriptLocalization.WinterFest_Feast_Emmett_OL1;
        break;
      case "Giuseppe":
        str = ScriptLocalization.WinterFest_Feast_Giuseppe_OL1;
        break;
      case "Iris":
        str = ScriptLocalization.WinterFest_Feast_Iris_OL1;
        break;
      case "Jun":
        str = ScriptLocalization.WinterFest_Feast_Jun_OL1;
        break;
      case "Kai":
        str = ScriptLocalization.WinterFest_Feast_Kai_OL1;
        break;
      case "Kara":
        str = ScriptLocalization.WinterFest_Feast_Kara_OL1;
        break;
      case "Karish":
        str = ScriptLocalization.WinterFest_Feast_Karish_OL1;
        break;
      case "Kitty":
        str = ScriptLocalization.WinterFest_Feast_Kitty_OL1;
        break;
      case "Liam":
        str = ScriptLocalization.WinterFest_Feast_Liam_OL1;
        break;
      case "Lucia":
        str = ScriptLocalization.WinterFest_Feast_Lucia_OL1;
        break;
      case "Lucius":
        str = ScriptLocalization.WinterFest_Feast_Lucius_OL1;
        break;
      case "Lynn":
        str = ScriptLocalization.WinterFest_Feast_Lynn_OL1;
        break;
      case "Mari":
        str = ScriptLocalization.WinterFest_Feast_Mari_OL1;
        break;
      case "Miyeon":
        str = ScriptLocalization.WinterFest_Feast_Miyeon_OL1;
        break;
      case "Nathaniel":
        str = ScriptLocalization.WinterFest_Feast_Nathaniel_OL1;
        break;
      case "Pod":
        str = ScriptLocalization.WinterFest_Feast_Pod_OL1;
        break;
      case "Raimi":
        str = ScriptLocalization.WinterFest_Feast_Raimi_OL1;
        break;
      case "Ronald":
        str = ScriptLocalization.WinterFest_Feast_Ronald_OL1;
        break;
      case "Roza":
        str = ScriptLocalization.WinterFest_Feast_Roza_OL1;
        break;
      case "Shang":
        str = ScriptLocalization.WinterFest_Feast_Shang_OL1;
        break;
      case "Thorian":
        str = ScriptLocalization.WinterFest_Feast_Thorian_OL1;
        break;
      case "Tonya":
        str = ScriptLocalization.WinterFest_Feast_Tonya_OL1;
        break;
      case "Topi":
        str = ScriptLocalization.WinterFest_Feast_Topi_OL1;
        break;
      case "Vaan":
        str = ScriptLocalization.WinterFest_Feast_Vaan_OL1;
        break;
      case "Vivi":
        str = ScriptLocalization.WinterFest_Feast_Vivi_OL1;
        break;
      case "Wesley":
        str = ScriptLocalization.WinterFest_Feast_Wesley_OL1;
        break;
      case "Wornhardt":
        str = ScriptLocalization.WinterFest_Feast_Wornhardt_OL1;
        break;
      case "Xyla":
        str = ScriptLocalization.WinterFest_Feast_Xyla_OL1;
        break;
      case "Zaria":
        str = ScriptLocalization.WinterFest_Feast_Zaria_OL1;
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

  private void SetNPCBadOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.WinterFest_Feast_Anne_OL2;
        break;
      case "Camila":
        str = ScriptLocalization.WinterFest_Feast_Camila_OL2;
        break;
      case "Catherine":
        str = ScriptLocalization.WinterFest_Feast_Catherine_OL2;
        break;
      case "Claude":
        str = ScriptLocalization.WinterFest_Feast_Claude_OL2;
        break;
      case "Darius":
        str = ScriptLocalization.WinterFest_Feast_Darius_OL2;
        break;
      case "Donovan":
        str = ScriptLocalization.WinterFest_Feast_Donovan_OL2;
        break;
      case "Elizabeth":
        str = ScriptLocalization.WinterFest_Feast_Elizabeth_OL2;
        break;
      case "Elyssia":
        str = ScriptLocalization.WinterFest_Feast_Elyssia_OL2;
        break;
      case "Emma":
        str = ScriptLocalization.WinterFest_Feast_Emma_OL2;
        break;
      case "Emmett":
        str = ScriptLocalization.WinterFest_Feast_Emmett_OL2;
        break;
      case "Giuseppe":
        str = ScriptLocalization.WinterFest_Feast_Giuseppe_OL2;
        break;
      case "Iris":
        str = ScriptLocalization.WinterFest_Feast_Iris_OL2;
        break;
      case "Jun":
        str = ScriptLocalization.WinterFest_Feast_Jun_OL2;
        break;
      case "Kai":
        str = ScriptLocalization.WinterFest_Feast_Kai_OL2;
        break;
      case "Kara":
        str = ScriptLocalization.WinterFest_Feast_Kara_OL2;
        break;
      case "Karish":
        str = ScriptLocalization.WinterFest_Feast_Karish_OL2;
        break;
      case "Kitty":
        str = ScriptLocalization.WinterFest_Feast_Kitty_OL2;
        break;
      case "Liam":
        str = ScriptLocalization.WinterFest_Feast_Liam_OL2;
        break;
      case "Lucia":
        str = ScriptLocalization.WinterFest_Feast_Lucia_OL2;
        break;
      case "Lucius":
        str = ScriptLocalization.WinterFest_Feast_Lucius_OL2;
        break;
      case "Lynn":
        str = ScriptLocalization.WinterFest_Feast_Lynn_OL2;
        break;
      case "Mari":
        str = ScriptLocalization.WinterFest_Feast_Mari_OL2;
        break;
      case "Miyeon":
        str = ScriptLocalization.WinterFest_Feast_Miyeon_OL2;
        break;
      case "Nathaniel":
        str = ScriptLocalization.WinterFest_Feast_Nathaniel_OL2;
        break;
      case "Pod":
        str = ScriptLocalization.WinterFest_Feast_Pod_OL2;
        break;
      case "Raimi":
        str = ScriptLocalization.WinterFest_Feast_Raimi_OL2;
        break;
      case "Ronald":
        str = ScriptLocalization.WinterFest_Feast_Ronald_OL2;
        break;
      case "Roza":
        str = ScriptLocalization.WinterFest_Feast_Roza_OL2;
        break;
      case "Shang":
        str = ScriptLocalization.WinterFest_Feast_Shang_OL2;
        break;
      case "Thorian":
        str = ScriptLocalization.WinterFest_Feast_Thorian_OL2;
        break;
      case "Tonya":
        str = ScriptLocalization.WinterFest_Feast_Tonya_OL2;
        break;
      case "Topi":
        str = ScriptLocalization.WinterFest_Feast_Topi_OL2;
        break;
      case "Vaan":
        str = ScriptLocalization.WinterFest_Feast_Vaan_OL2;
        break;
      case "Vivi":
        str = ScriptLocalization.WinterFest_Feast_Vivi_OL2;
        break;
      case "Wesley":
        str = ScriptLocalization.WinterFest_Feast_Wesley_OL2;
        break;
      case "Wornhardt":
        str = ScriptLocalization.WinterFest_Feast_Wornhardt_OL2;
        break;
      case "Xyla":
        str = ScriptLocalization.WinterFest_Feast_Xyla_OL2;
        break;
      case "Zaria":
        str = ScriptLocalization.WinterFest_Feast_Zaria_OL2;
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

  private void HideNPCS()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley"))
    {
      foreach (GameObject gameObject in this.wesley)
        gameObject.gameObject.SetActive(false);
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
