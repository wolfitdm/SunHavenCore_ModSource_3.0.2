// Decompiled with JetBrains decompiler
// Type: Wish.PetFestPickEggCutscene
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

public class PetFestPickEggCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCamera01;
  [SerializeField]
  private GameObject cinCamera02;
  [SerializeField]
  private GameObject bernardGO;
  [SerializeField]
  private NPCAI anne;
  [SerializeField]
  private NPCAI jun;
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private List<PathDescription> junPathToBernard;
  [SerializeField]
  private List<PathDescription> junPathToBack;
  [SerializeField]
  private List<PathDescription> luciaPathToBernard;
  [SerializeField]
  private List<PathDescription> luciaPathToBack;
  [SerializeField]
  private List<PathDescription> annePathToBernard;
  [SerializeField]
  private List<PathDescription> annePathToBack;

  protected override IEnumerator SceneRoutine()
  {
    PetFestPickEggCutscene festPickEggCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(festPickEggCutscene.\u003CSceneRoutine\u003Eb__12_0), new UnityAction(((Cutscene) festPickEggCutscene).Continue));
    yield return (object) festPickEggCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) festPickEggCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Starting_D0, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(festPickEggCutscene.\u003CSceneRoutine\u003Eb__12_1), new UnityAction(((Cutscene) festPickEggCutscene).Continue));
    yield return (object) festPickEggCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) festPickEggCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Starting_D1, false);
    festPickEggCutscene.lucia.SetFullPath(festPickEggCutscene.luciaPathToBernard, new UnityAction(((Cutscene) festPickEggCutscene).Continue), 0.0f, true);
    festPickEggCutscene.anne.SetFullPath(festPickEggCutscene.annePathToBernard, new UnityAction(((Cutscene) festPickEggCutscene).Continue), 0.0f, true);
    festPickEggCutscene.jun.SetFullPath(festPickEggCutscene.junPathToBernard, new UnityAction(((Cutscene) festPickEggCutscene).Continue), 0.0f, true);
    Player instance1 = Player.Instance;
    List<PathDescription> path1 = new List<PathDescription>();
    path1.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y + 1.5f, Player.Instance.transform.position.z)
    });
    UnityAction onComplete1 = new UnityAction(((Cutscene) festPickEggCutscene).Continue);
    instance1.SetFullPath(path1, 2.1f, onComplete1);
    yield return (object) festPickEggCutscene.WaitForContinue();
    yield return (object) festPickEggCutscene.WaitForContinue();
    yield return (object) festPickEggCutscene.WaitForContinue();
    yield return (object) festPickEggCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    festPickEggCutscene.lucia.SetFullPath(festPickEggCutscene.luciaPathToBack, new UnityAction(festPickEggCutscene.\u003CSceneRoutine\u003Eb__12_2), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    festPickEggCutscene.anne.SetFullPath(festPickEggCutscene.annePathToBack, new UnityAction(festPickEggCutscene.\u003CSceneRoutine\u003Eb__12_3), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    festPickEggCutscene.jun.SetFullPath(festPickEggCutscene.junPathToBack, new UnityAction(festPickEggCutscene.\u003CSceneRoutine\u003Eb__12_4), 0.0f, true);
    Player instance2 = Player.Instance;
    List<PathDescription> path2 = new List<PathDescription>();
    path2.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 1.5f, Player.Instance.transform.position.z)
    });
    UnityAction onComplete2 = new UnityAction(((Cutscene) festPickEggCutscene).Continue);
    instance2.SetFullPath(path2, 2.1f, onComplete2);
    yield return (object) festPickEggCutscene.WaitForContinue();
    yield return (object) festPickEggCutscene.WaitForContinue();
    yield return (object) festPickEggCutscene.WaitForContinue();
    yield return (object) festPickEggCutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) festPickEggCutscene.DialogueSingle(ScriptLocalization.PetFest_Event_Starting_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Event_Starting_O2, (UnityAction) null)
    }, false);
    yield return (object) festPickEggCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Starting_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(festPickEggCutscene.anne.Bust, festPickEggCutscene.anne.NPCName);
    yield return (object) festPickEggCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Starting_D4, false);
    DialogueController.Instance.SetDialogueBustVisuals(festPickEggCutscene.jun.Bust, festPickEggCutscene.jun.NPCName);
    yield return (object) festPickEggCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Starting_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(festPickEggCutscene.lucia.Bust, festPickEggCutscene.lucia.NPCName);
    yield return (object) festPickEggCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Starting_D6, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) festPickEggCutscene.DialogueSingle(ScriptLocalization.PetFest_Event_Starting_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Event_Starting_O7, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festPickEggCutscene.\u003CSceneRoutine\u003Eb__12_5), new UnityAction(((Cutscene) festPickEggCutscene).Continue));
    yield return (object) festPickEggCutscene.WaitForContinue();
    festPickEggCutscene.Complete();
  }
}
