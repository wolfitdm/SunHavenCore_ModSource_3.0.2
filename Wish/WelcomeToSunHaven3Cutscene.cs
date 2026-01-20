// Decompiled with JetBrains decompiler
// Type: Wish.WelcomeToSunHaven3Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WelcomeToSunHaven3Cutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  public NPCAI anneAi;
  [SerializeField]
  private List<PathDescription> _annePathToExit;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    WelcomeToSunHaven3Cutscene sunHaven3Cutscene = this;
    while (!(bool) (Object) Player.Instance)
      yield return (object) null;
    Player.Instance.transform.position = (Vector3) new Vector2(359.1667f, 124f);
    Player.Instance.facingDirection = Direction.East;
    CraftingTable[] tables = Object.FindObjectsOfType(typeof (CraftingTable)) as CraftingTable[];
    FarmSellingCrate[] sellPortal = Object.FindObjectsOfType(typeof (FarmSellingCrate)) as FarmSellingCrate[];
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(sunHaven3Cutscene.anneAi.Bust, sunHaven3Cutscene.anneAi.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven3_D1
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete1 = new UnityAction(sunHaven3Cutscene.\u003CSceneRoutine\u003Eb__4_0);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) sunHaven3Cutscene.WaitForContinue();
    Vector3 tablePos;
    if (!((IList<CraftingTable>) tables).IsNullOrEmpty<CraftingTable>())
    {
      tablePos = new Vector3(tables[0].gameObject.transform.position.x, tables[0].gameObject.transform.position.y - 50f, -51f);
      yield return (object) new WaitForSeconds(0.25f);
      sunHaven3Cutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
      sunHaven3Cutscene.cinCamera.cameraSpots[0].zoom = 11.25f;
      sunHaven3Cutscene.cinCamera.cameraSpots[1].location = tablePos;
      sunHaven3Cutscene.cinCamera.gameObject.SetActive(true);
      sunHaven3Cutscene.cinCamera.CameraRoutine();
      yield return (object) new WaitForSeconds(3f);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(sunHaven3Cutscene.\u003CSceneRoutine\u003Eb__4_7), new UnityAction(((Cutscene) sunHaven3Cutscene).Continue));
      yield return (object) sunHaven3Cutscene.WaitForContinue();
      tablePos = new Vector3();
    }
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven3_D2
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven3_O2)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete2 = new UnityAction(sunHaven3Cutscene.\u003CSceneRoutine\u003Eb__4_1);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) sunHaven3Cutscene.WaitForContinue();
    string controllerGlyph = JoystickGlyphs.GetControllerGlyph("Map");
    string str = controllerGlyph.Equals("") ? ScriptLocalization.WelcomeToSunHaven3_D4 : $"{ScriptLocalization.WelcomeToSunHaven3_D5} <Style=\"KeyPress\">'{controllerGlyph}'</style>";
    yield return (object) sunHaven3Cutscene.DialogueSingleNoResponse(ScriptLocalization.WelcomeToSunHaven3_D3 + str, false);
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven3_D6
    };
    dialogue3.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.ImPlayer)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven3_O6B)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete3 = new UnityAction(sunHaven3Cutscene.\u003CSceneRoutine\u003Eb__4_2);
    instance3.PushDialogue(dialogue3, onComplete3, false);
    yield return (object) sunHaven3Cutscene.WaitForContinue();
    DialogueController instance4 = DialogueController.Instance;
    DialogueNode dialogue4 = new DialogueNode();
    dialogue4.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven3_D7
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete4 = new UnityAction(sunHaven3Cutscene.\u003CSceneRoutine\u003Eb__4_3);
    instance4.PushDialogue(dialogue4, onComplete4);
    yield return (object) sunHaven3Cutscene.WaitForContinue();
    if (!((IList<FarmSellingCrate>) sellPortal).IsNullOrEmpty<FarmSellingCrate>())
    {
      tablePos = new Vector3(sellPortal[0].gameObject.transform.position.x, sellPortal[0].gameObject.transform.position.y - 50f, -51f);
      yield return (object) new WaitForSeconds(0.25f);
      sunHaven3Cutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
      sunHaven3Cutscene.cinCamera.cameraSpots[0].zoom = 11.25f;
      sunHaven3Cutscene.cinCamera.cameraSpots[1].location = tablePos;
      sunHaven3Cutscene.cinCamera.gameObject.SetActive(true);
      sunHaven3Cutscene.cinCamera.CameraRoutine();
      yield return (object) new WaitForSeconds(3f);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(sunHaven3Cutscene.\u003CSceneRoutine\u003Eb__4_11), new UnityAction(((Cutscene) sunHaven3Cutscene).Continue));
      yield return (object) sunHaven3Cutscene.WaitForContinue();
      tablePos = new Vector3();
    }
    Player.Instance.QuestList.StartQuest("HarvestingWheat1Quest");
    DialogueController instance5 = DialogueController.Instance;
    DialogueNode dialogue5 = new DialogueNode();
    dialogue5.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven3_D8
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete5 = new UnityAction(sunHaven3Cutscene.\u003CSceneRoutine\u003Eb__4_4);
    instance5.PushDialogue(dialogue5, onComplete5, false);
    yield return (object) sunHaven3Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    sunHaven3Cutscene.anneAi.SetFullPath(sunHaven3Cutscene._annePathToExit, new UnityAction(sunHaven3Cutscene.\u003CSceneRoutine\u003Eb__4_5), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(sunHaven3Cutscene.\u003CSceneRoutine\u003Eb__4_6), new UnityAction(((Cutscene) sunHaven3Cutscene).Continue));
    yield return (object) sunHaven3Cutscene.WaitForContinue();
    sunHaven3Cutscene.Complete();
  }
}
