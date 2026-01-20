// Decompiled with JetBrains decompiler
// Type: Wish.MusicFestivalIntroCutscene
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

public class MusicFestivalIntroCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private GameObject groupScattered;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI kitty;
  [SerializeField]
  private NPCAI guiseppe;
  [SerializeField]
  private NPCAI[] npcs;

  public override void Initialize()
  {
    base.Initialize();
    this.groupScattered.SetActive(true);
    MusicFestivalController.Instance.PlaceBernardAtEntry(this.bernard);
    MusicFestivalController.Instance.PlaceFirstRecordMerch();
    if (!Player.Instance.QuestList.HasQuest("MusicFestival3Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (MusicFestivalIntroCutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    foreach (NPCAI npc in this.npcs)
      this.SetNPCOneLiners(npc);
    this.guiseppe.SetLayer(1, true);
    this.SetKittyOneLiner();
    this.SetGuiseppeOneLiner();
    this.SetBernardOneLiner();
  }

  protected override IEnumerator SceneRoutine()
  {
    MusicFestivalIntroCutscene festivalIntroCutscene = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festivalIntroCutscene.\u003CSceneRoutine\u003Eb__8_0), new UnityAction(((Cutscene) festivalIntroCutscene).Continue));
    yield return (object) festivalIntroCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) festivalIntroCutscene.DialogueSingle(ScriptLocalization.MusicFest_StartEvent_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MusicFest_StartEvent_O1, (UnityAction) (() => { }))
    }, false);
    yield return (object) festivalIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_StartEvent_D2, false);
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festivalIntroCutscene.\u003CSceneRoutine\u003Eb__8_1), new UnityAction(((Cutscene) festivalIntroCutscene).Continue));
    yield return (object) festivalIntroCutscene.WaitForContinue();
    festivalIntroCutscene.Complete();
  }

  private void SetNPCOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Albert":
        str = ScriptLocalization.MusicFest_Albert_OL1;
        break;
      case "Allison":
        str = ScriptLocalization.MusicFest_Allison_OL1;
        break;
      case "Anne":
        str = ScriptLocalization.MusicFest_Anne_OL1;
        break;
      case "Camila":
        str = ScriptLocalization.MusicFest_Camila_OL1;
        break;
      case "Catherine":
        str = ScriptLocalization.MusicFest_Catherine_OL1;
        break;
      case "Claude":
        str = ScriptLocalization.MusicFest_Claude_OL1;
        break;
      case "Darius":
        str = ScriptLocalization.MusicFest_Darius_OL1;
        break;
      case "Donovan":
        str = ScriptLocalization.MusicFest_Donovan_OL1;
        break;
      case "Elyssia":
        str = ScriptLocalization.MusicFest_Elyssia_OL1;
        break;
      case "Giuseppe":
        str = ScriptLocalization.MusicFest_Guiseppe_OL2;
        break;
      case "Iris":
        str = ScriptLocalization.MusicFest_Iris_OL1;
        break;
      case "Judith":
        str = ScriptLocalization.MusicFest_Judith_OL1;
        break;
      case "Jun":
        str = ScriptLocalization.MusicFest_Jun_OL1;
        break;
      case "Kai":
        str = ScriptLocalization.MusicFest_Kai_OL1;
        break;
      case "Kara":
        str = ScriptLocalization.MusicFest_Kara_OL1;
        break;
      case "Karish":
        str = ScriptLocalization.MusicFest_Karish_OL1;
        break;
      case "Liam":
        str = ScriptLocalization.MusicFest_Liam_OL1;
        break;
      case "Lucia":
        str = ScriptLocalization.MusicFest_Lucia_OL1;
        break;
      case "Lucius":
        str = ScriptLocalization.MusicFest_Lucius_OL1;
        break;
      case "Lynn":
        str = ScriptLocalization.MusicFest_Lynn_OL1;
        break;
      case "Miyeon":
        str = ScriptLocalization.MusicFest_Miyeon_OL1;
        break;
      case "Nathaniel":
        str = ScriptLocalization.MusicFest_Nathaniel_OL1;
        break;
      case "Peter":
        str = ScriptLocalization.MusicFest_Peter_OL1;
        break;
      case "Raimi":
        str = ScriptLocalization.MusicFest_Raimi_OL1;
        break;
      case "Rex":
        str = ScriptLocalization.MusicFest_Rex_OL1;
        break;
      case "Roza":
        str = ScriptLocalization.MusicFest_Roza_OL1;
        break;
      case "Scott":
        str = ScriptLocalization.MusicFest_Scott_OL1;
        break;
      case "Shang":
        str = ScriptLocalization.MusicFest_Shang_OL1;
        break;
      case "Solon":
        str = ScriptLocalization.MusicFest_Solon_OL1;
        break;
      case "Sophie":
        str = ScriptLocalization.MusicFest_Sophie_OL1;
        break;
      case "Thorian":
        str = ScriptLocalization.MusicFest_Thorian_OL1;
        break;
      case "Tonya":
        str = ScriptLocalization.MusicFest_Tonya_OL1;
        break;
      case "Vaan":
        str = ScriptLocalization.MusicFest_Vaan_OL1;
        break;
      case "Vivi":
        str = ScriptLocalization.MusicFest_Vivi_OL1;
        break;
      case "Wesley":
        str = ScriptLocalization.MusicFest_Wesley_OL1;
        break;
      case "Wornhardt":
        str = ScriptLocalization.MusicFest_Wornhardt_OL1;
        break;
      case "Xyla":
        str = ScriptLocalization.MusicFest_Xyla_OL1;
        break;
      case "Zaria":
        str = ScriptLocalization.MusicFest_Zaria_OL1;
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

  private void SetBernardOneLiner()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MusicFest_StartEvent_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_StartEvent_O1),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void SetKittyOneLiner()
  {
    string response = ScriptLocalization.MusicFest_Kitty_D2;
    this.kitty.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MusicFest_Kitty_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_Kitty_O1a),
            action = (UnityAction) (() => MusicFestivalController.Instance.KittyResponseDialogue(this.kitty, response))
          }
        }
      }
    });
  }

  private void SetGuiseppeOneLiner()
  {
    string response = ScriptLocalization.MusicFest_Guiseppe_D2;
    this.guiseppe.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MusicFest_Guiseppe_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LetsStartTheShow),
            action = (UnityAction) (() => MusicFestivalController.Instance.GuiseppeResponseDialogue(this.guiseppe, response))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_Guiseppe_O2),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }
}
