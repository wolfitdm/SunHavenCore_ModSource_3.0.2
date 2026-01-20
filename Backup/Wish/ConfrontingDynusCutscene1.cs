// Decompiled with JetBrains decompiler
// Type: Wish.ConfrontingDynusCutscene1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ConfrontingDynusCutscene1 : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> cordeliaPath;
  private NPCAI cordelia;

  private void OnDisable()
  {
    if (!(bool) (Object) this.cordelia)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.cordelia);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("ConfrontingDynus1Quest");
    Player.Instance.QuestList.StartQuest("ConfrontingDynus2Quest");
    if (!(bool) (Object) this.cordelia)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.cordelia);
  }

  protected override IEnumerator SceneRoutine()
  {
    ConfrontingDynusCutscene1 confrontingDynusCutscene1 = this;
    confrontingDynusCutscene1.cordelia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordelia", (Vector3) confrontingDynusCutscene1.cordeliaPath[0].location);
    confrontingDynusCutscene1.cordelia.FacingDirection = Direction.South;
    Player.Instance.SetPosition((Vector3) confrontingDynusCutscene1.playerPath[0].location);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.7f);
    DialogueController.Instance.SetDialogueBustVisuals(confrontingDynusCutscene1.cordelia.Bust, confrontingDynusCutscene1.cordelia.NPCName);
    yield return (object) confrontingDynusCutscene1.DialogueSingle("Ew, it's you again. I hope you've bathed since I caught you climbing out of the sewer, but from the smell of you I'd guess you haven't.[]Only citizens are allowed to see the castle. Did the guard let you past? I'll have his head for this...", new List<(string, UnityAction)>()
    {
      ("I have an apartment, so I'm a citizen now.", (UnityAction) null)
    }, false);
    yield return (object) confrontingDynusCutscene1.DialogueSingleNoResponse("Is that so? Flemmett needs to raise his standards...[]Fine then. You were asking to see King Minos, correct?", false);
    confrontingDynusCutscene1.cordelia.SetFullPath(confrontingDynusCutscene1.cordeliaPath, (UnityAction) (() => this.Continue()), 0.0f, true);
    Player.Instance.SetFullPath(confrontingDynusCutscene1.playerPath, 2.1f, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.North;
      this.cordelia.FacingDirection = Direction.South;
    }));
    bool saidSomething = false;
    yield return (object) confrontingDynusCutscene1.DialogueSingle("I'll take you to him. Just don't talk to me on the way.", new List<(string, UnityAction)>()
    {
      ("This castle is really something.", (UnityAction) (() => saidSomething = true)),
      ("<i>(Say nothing.)</i>", (UnityAction) null)
    }, false);
    if (saidSomething)
    {
      saidSomething = false;
      yield return (object) confrontingDynusCutscene1.DialogueSingle("Ugh...", new List<(string, UnityAction)>()
      {
        ("So what do you do here?", (UnityAction) (() => saidSomething = true)),
        ("<i>(Say nothing.)</i>", (UnityAction) null)
      }, false);
    }
    if (saidSomething)
    {
      saidSomething = false;
      yield return (object) confrontingDynusCutscene1.DialogueSingleNoResponse("My job is to chaperone annoying twerps like you who can't follow instructions. Surely I have nothing better to do.", true);
    }
    yield return (object) confrontingDynusCutscene1.WaitForContinue();
    yield return (object) confrontingDynusCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(confrontingDynusCutscene1.cordeliaPath[confrontingDynusCutscene1.cordeliaPath.Count - 1].location + new Vector2(-2f, 0.0f), confrontingDynusCutscene1.cordeliaPath[confrontingDynusCutscene1.cordeliaPath.Count - 1].sceneToLoadString, new UnityAction(((Cutscene) confrontingDynusCutscene1).Continue), (UnityAction) (() =>
    {
      this.cordelia.transform.position = (Vector3) this.cordeliaPath[this.cordeliaPath.Count - 1].location;
      this.cordelia.Scene = this.cordeliaPath[this.cordeliaPath.Count - 1].sceneToLoadString;
      this.cordelia.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
    }), (UnityAction) (() => { }));
    yield return (object) confrontingDynusCutscene1.WaitForContinue();
    yield return (object) confrontingDynusCutscene1.DialogueSingleNoResponse("The king is through this door. Try not to act like a complete fool.", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) confrontingDynusCutscene1).Continue));
    yield return (object) confrontingDynusCutscene1.WaitForContinue();
    confrontingDynusCutscene1.Complete();
  }
}
