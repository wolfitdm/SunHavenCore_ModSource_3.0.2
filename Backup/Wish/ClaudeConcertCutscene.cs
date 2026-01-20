// Decompiled with JetBrains decompiler
// Type: Wish.ClaudeConcertCutscene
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

public class ClaudeConcertCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private GameObject npcsGrouped;
  [SerializeField]
  private GameObject npcsAfterKitty;
  [SerializeField]
  private GameObject npcsAfterClaude;
  [SerializeField]
  private GameObject claudeViolin;
  [SerializeField]
  private GameObject stageCrew;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI claude;
  [SerializeField]
  private NPCAI kitty;
  [SerializeField]
  private NPCAI[] npcs;
  [SerializeField]
  private List<PathDescription> _claudePath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    foreach (NPCAI npc in this.npcs)
      this.SetNPCOneLiners(npc);
    this.SetBernardOneLiner();
    MusicFestivalController.Instance.PlaceThirdRecordMerch();
  }

  protected override IEnumerator SceneRoutine()
  {
    ClaudeConcertCutscene claudeConcertCutscene = this;
    claudeConcertCutscene.bernard.EndInteract(0);
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(claudeConcertCutscene.\u003CSceneRoutine\u003Eb__12_0), new UnityAction(((Cutscene) claudeConcertCutscene).Continue));
    yield return (object) claudeConcertCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.VoiceFromCrowd);
    yield return (object) claudeConcertCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_ClaudeConcert_D1, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) claudeConcertCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_ClaudeConcert_D2, true);
    // ISSUE: reference to a compiler-generated method
    claudeConcertCutscene.claude.SetFullPath(claudeConcertCutscene._claudePath, new UnityAction(claudeConcertCutscene.\u003CSceneRoutine\u003Eb__12_1), 0.0f, true);
    yield return (object) claudeConcertCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(claudeConcertCutscene.claude.Bust, claudeConcertCutscene.claude.NPCName);
    yield return (object) claudeConcertCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_ClaudeConcert_D3, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(claudeConcertCutscene.\u003CSceneRoutine\u003Eb__12_2), new UnityAction(((Cutscene) claudeConcertCutscene).Continue));
    yield return (object) claudeConcertCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MansVoice);
    yield return (object) claudeConcertCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_ClaudeConcert_D4, true);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.ChildsVoice);
    yield return (object) claudeConcertCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_ClaudeConcert_D5, true);
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) claudeConcertCutscene.DialogueSingle("  ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MusicFest_ClaudeConcert_O6a, new UnityAction(claudeConcertCutscene.\u003CSceneRoutine\u003Eb__12_3)),
      (ScriptLocalization.MusicFest_KittyConcert_O5B, new UnityAction(claudeConcertCutscene.\u003CSceneRoutine\u003Eb__12_4))
    }, false);
  }

  private IEnumerator CheerClaude()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    ClaudeConcertCutscene claudeConcertCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DialogueController.Instance.SetDefaultBox();
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) claudeConcertCutscene.DialogueSingle(ScriptLocalization.MusicFest_ClaudeConcert_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MusicFest_ClaudeConcert_O6a, new UnityAction(claudeConcertCutscene.\u003CCheerClaude\u003Eb__13_0)),
      (ScriptLocalization.MusicFest_KittyConcert_O5B, new UnityAction(claudeConcertCutscene.\u003CCheerClaude\u003Eb__13_1))
    }, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void WatchConcert() => this.StartCoroutine(this.CheerClaude());

  private IEnumerator EndScene()
  {
    ClaudeConcertCutscene claudeConcertCutscene = this;
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(claudeConcertCutscene.\u003CEndScene\u003Eb__15_0), new UnityAction(((Cutscene) claudeConcertCutscene).Continue));
    yield return (object) claudeConcertCutscene.WaitForContinue();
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
        str = ScriptLocalization.MusicFest_Anne_OL3;
        break;
      case "Bernard":
        str = ScriptLocalization.MusicFest_StartEvent_D2;
        break;
      case "Camila":
        str = ScriptLocalization.MusicFest_Camila_OL3;
        break;
      case "Catherine":
        str = ScriptLocalization.MusicFest_Catherine_OL3;
        break;
      case "Claude":
        str = ScriptLocalization.MusicFest_Claude_OL3;
        break;
      case "Darius":
        str = ScriptLocalization.MusicFest_Darius_OL3;
        break;
      case "Donovan":
        str = ScriptLocalization.MusicFest_Donovan_OL3;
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
        str = ScriptLocalization.MusicFest_Jun_OL3;
        break;
      case "Kai":
        str = ScriptLocalization.MusicFest_Kai_OL3;
        break;
      case "Kara":
        str = ScriptLocalization.MusicFest_Kara_OL1;
        break;
      case "Karish":
        str = ScriptLocalization.MusicFest_Karish_OL3;
        break;
      case "Kitty":
        str = ScriptLocalization.MusicFest_Kitty_OL2;
        break;
      case "Liam":
        str = ScriptLocalization.MusicFest_Liam_OL1;
        break;
      case "Lucia":
        str = ScriptLocalization.MusicFest_Lucia_OL3;
        break;
      case "Lucius":
        str = ScriptLocalization.MusicFest_Lucius_OL3;
        break;
      case "Lynn":
        str = ScriptLocalization.MusicFest_Lynn_OL3;
        break;
      case "Miyeon":
        str = ScriptLocalization.MusicFest_Miyeon_OL3;
        break;
      case "Nathaniel":
        str = ScriptLocalization.MusicFest_Nathaniel_OL3;
        break;
      case "Peter":
        str = ScriptLocalization.MusicFest_Peter_OL3;
        break;
      case "Raimi":
        str = ScriptLocalization.MusicFest_Raimi_OL1;
        break;
      case "Rex":
        str = ScriptLocalization.MusicFest_Rex_OL1;
        break;
      case "Roza":
        str = ScriptLocalization.MusicFest_Roza_OL3;
        break;
      case "Scott":
        str = ScriptLocalization.MusicFest_Scott_OL1;
        break;
      case "Shang":
        str = ScriptLocalization.MusicFest_Shang_OL3;
        break;
      case "Solon":
        str = ScriptLocalization.MusicFest_Solon_OL3;
        break;
      case "Sophie":
        str = ScriptLocalization.MusicFest_Sophie_OL1;
        break;
      case "Thorian":
        str = ScriptLocalization.MusicFest_Thorian_OL1;
        break;
      case "Tonya":
        str = ScriptLocalization.MusicFest_Tonya_OL2;
        break;
      case "Vaan":
        str = ScriptLocalization.MusicFest_Vaan_OL1;
        break;
      case "Vivi":
        str = ScriptLocalization.MusicFest_Vivi_OL3;
        break;
      case "Wesley":
        str = ScriptLocalization.MusicFest_Wesley_OL3;
        break;
      case "Wornhardt":
        str = ScriptLocalization.MusicFest_Wornhardt_OL3;
        break;
      case "Xyla":
        str = ScriptLocalization.MusicFest_Xyla_OL1;
        break;
      case "Zaria":
        str = ScriptLocalization.MusicFest_Zaria_OL3;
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
        ScriptLocalization.MusicFest_EndEvent_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ReadyToLeave),
            action = (UnityAction) (() => MusicFestivalController.Instance.ReturnToPlayerFarm())
          }
        },
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.IdLikeToStayALittleLonger),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }
}
