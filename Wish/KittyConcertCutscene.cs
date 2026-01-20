// Decompiled with JetBrains decompiler
// Type: Wish.KittyConcertCutscene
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

public class KittyConcertCutscene : Cutscene
{
  [SerializeField]
  private ClaudeConcertCutscene claudeConcertCutscene;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private GameObject npcsGrouped;
  [SerializeField]
  private GameObject npcsScattered;
  [SerializeField]
  private GameObject npcsAfterKitty;
  [SerializeField]
  private GameObject stageCrew;
  [SerializeField]
  private GameObject kPopBand;
  [SerializeField]
  private Animator[] kPopBandAnimator;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI claude;
  [SerializeField]
  private NPCAI kitty;
  [SerializeField]
  private NPCAI[] npcs;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    foreach (NPCAI npc in this.npcs)
      this.SetNPCOneLiners(npc);
    this.SetBernardOneLiner();
    this.SetClaudeOneLiner();
    MusicFestivalController.Instance.PlaceSecondRecordMerch();
  }

  protected override IEnumerator SceneRoutine()
  {
    KittyConcertCutscene kittyConcertCutscene = this;
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(kittyConcertCutscene.\u003CSceneRoutine\u003Eb__13_0), new UnityAction(((Cutscene) kittyConcertCutscene).Continue));
    yield return (object) kittyConcertCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) kittyConcertCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_KittyConcert_D1, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(kittyConcertCutscene.\u003CSceneRoutine\u003Eb__13_1), new UnityAction(((Cutscene) kittyConcertCutscene).Continue));
    yield return (object) kittyConcertCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(kittyConcertCutscene.kitty.Bust, kittyConcertCutscene.kitty.NPCName);
    yield return (object) kittyConcertCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_KittyConcert_D2, true);
    for (int index = 0; index < kittyConcertCutscene.kPopBandAnimator.Length; ++index)
      kittyConcertCutscene.kPopBandAnimator[index].SetBool("Dance", true);
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.GruffVoice);
    yield return (object) kittyConcertCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_KittyConcert_D3, true);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.WomansVoice);
    yield return (object) kittyConcertCutscene.DialogueSingleNoResponse(ScriptLocalization.MusicFest_KittyConcert_D4, true);
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) kittyConcertCutscene.DialogueSingle("  ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MusicFest_KittyConcert_O5A, new UnityAction(kittyConcertCutscene.\u003CSceneRoutine\u003Eb__13_2)),
      (ScriptLocalization.MusicFest_KittyConcert_O5B, new UnityAction(kittyConcertCutscene.\u003CSceneRoutine\u003Eb__13_3))
    }, false);
  }

  private IEnumerator CheerKitty()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    KittyConcertCutscene kittyConcertCutscene = this;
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
    this.\u003C\u003E2__current = (object) kittyConcertCutscene.DialogueSingle(ScriptLocalization.MusicFest_KittyConcert_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MusicFest_KittyConcert_O5A, new UnityAction(kittyConcertCutscene.\u003CCheerKitty\u003Eb__14_0)),
      (ScriptLocalization.MusicFest_KittyConcert_O5B, new UnityAction(kittyConcertCutscene.\u003CCheerKitty\u003Eb__14_1))
    }, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void WatchConcert() => this.StartCoroutine(this.CheerKitty());

  private IEnumerator EndScene()
  {
    KittyConcertCutscene kittyConcertCutscene = this;
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(kittyConcertCutscene.\u003CEndScene\u003Eb__16_0), new UnityAction(((Cutscene) kittyConcertCutscene).Continue));
    yield return (object) kittyConcertCutscene.WaitForContinue();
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
      case "Bernard":
        str = ScriptLocalization.MusicFest_StartEvent_D2;
        break;
      case "Camila":
        str = ScriptLocalization.MusicFest_Camila_OL2;
        break;
      case "Catherine":
        str = ScriptLocalization.MusicFest_Catherine_OL2;
        break;
      case "Darius":
        str = ScriptLocalization.MusicFest_Darius_OL1;
        break;
      case "Donovan":
        str = ScriptLocalization.MusicFest_Donovan_OL2;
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
        str = ScriptLocalization.MusicFest_Jun_OL2;
        break;
      case "Kai":
        str = ScriptLocalization.MusicFest_Kai_OL2;
        break;
      case "Kara":
        str = ScriptLocalization.MusicFest_Kara_OL1;
        break;
      case "Karish":
        str = ScriptLocalization.MusicFest_Karish_OL2;
        break;
      case "Kitty":
        str = ScriptLocalization.MusicFest_Kitty_OL2;
        break;
      case "Liam":
        str = ScriptLocalization.MusicFest_Liam_OL1;
        break;
      case "Lucia":
        str = ScriptLocalization.MusicFest_Lucia_OL2;
        break;
      case "Lucius":
        str = ScriptLocalization.MusicFest_Lucius_OL2;
        break;
      case "Lynn":
        str = ScriptLocalization.MusicFest_Lynn_OL1;
        break;
      case "Miyeon":
        str = ScriptLocalization.MusicFest_Miyeon_OL2;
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
        str = ScriptLocalization.MusicFest_Shang_OL2;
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
        str = ScriptLocalization.MusicFest_Tonya_OL2;
        break;
      case "Vaan":
        str = ScriptLocalization.MusicFest_Vaan_OL1;
        break;
      case "Vivi":
        str = ScriptLocalization.MusicFest_Vivi_OL2;
        break;
      case "Wesley":
        str = ScriptLocalization.MusicFest_Wesley_OL2;
        break;
      case "Wornhardt":
        str = ScriptLocalization.MusicFest_Wornhardt_OL1;
        break;
      case "Xyla":
        str = ScriptLocalization.MusicFest_Xyla_OL1;
        break;
      case "Zaria":
        str = ScriptLocalization.MusicFest_Zaria_OL2;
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
        ScriptLocalization.MusicFest_StartClaude_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LetsStartTheShow),
            action = (UnityAction) (() => this.claudeConcertCutscene.Begin())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void SetClaudeOneLiner()
  {
    string response = ScriptLocalization.MusicFest_Claude_D2;
    this.claude.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MusicFest_Claude_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_Claude_O1B),
            action = (UnityAction) (() => MusicFestivalController.Instance.ClaudeResponseDialogue(this.claude, response))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_Claude_O1A),
            action = (UnityAction) (() => MusicFestivalController.Instance.ClaudeResponseDialogue(this.claude, response))
          }
        }
      }
    });
  }
}
