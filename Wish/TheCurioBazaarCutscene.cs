// Decompiled with JetBrains decompiler
// Type: Wish.TheCurioBazaarCutscene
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

public class TheCurioBazaarCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCam;
  private NPCAI curioShopmaster;
  private NPCAI thorian;

  public override void Initialize()
  {
    base.Initialize();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (TheCurioBazaarCutscene)) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ManForTheJobCutscene"))
      return;
    this.InitializeThorian();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("TheCurioBazaarQuest");
    this.InitializeThorian();
  }

  private void InitializeThorian()
  {
    this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", new Vector3(2274.83325f, 154.0314f, 0.0f));
    this.thorian.FacingDirection = Direction.South;
    this.thorian.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.TheCurioBazaar_D08
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void OnDisable()
  {
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
  }

  protected override IEnumerator SceneRoutine()
  {
    TheCurioBazaarCutscene curioBazaarCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(curioBazaarCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) curioBazaarCutscene).Continue));
    yield return (object) curioBazaarCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_CurioShopmaster);
    yield return (object) curioBazaarCutscene.DialogueSingle(ScriptLocalization.TheCurioBazaar_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCurioBazaar_O01, (UnityAction) null)
    }, false);
    yield return (object) curioBazaarCutscene.DialogueSingle(ScriptLocalization.TheCurioBazaar_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCurioBazaar_O02, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(curioBazaarCutscene.thorian.Bust, curioBazaarCutscene.thorian.NPCName);
    yield return (object) curioBazaarCutscene.DialogueSingleNoResponse(ScriptLocalization.TheCurioBazaar_D03, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_CurioShopmaster);
    yield return (object) curioBazaarCutscene.DialogueSingle(ScriptLocalization.TheCurioBazaar_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCurioBazaar_O04a, (UnityAction) null),
      (ScriptLocalization.TheCurioBazaar_O04b, (UnityAction) null)
    }, false);
    yield return (object) curioBazaarCutscene.DialogueSingleNoResponse(ScriptLocalization.TheCurioBazaar_D05, false);
    DialogueController.Instance.SetDialogueBustVisuals(curioBazaarCutscene.thorian.Bust, curioBazaarCutscene.thorian.NPCName);
    yield return (object) curioBazaarCutscene.DialogueSingleNoResponse(ScriptLocalization.TheCurioBazaar_D06, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) curioBazaarCutscene.DialogueSingleNoResponse(ScriptLocalization.TheCurioBazaar_D07, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(curioBazaarCutscene.\u003CSceneRoutine\u003Eb__7_1));
    yield return (object) curioBazaarCutscene.WaitForContinue();
    curioBazaarCutscene.Complete();
  }
}
