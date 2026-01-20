// Decompiled with JetBrains decompiler
// Type: Wish.PlayerBirthdaySummonsCutscene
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

public class PlayerBirthdaySummonsCutscene : Cutscene
{
  private NPCAI ronald;
  [SerializeField]
  private PlayerFarmQuestManager manager;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.manager.SpawnPorchVisitor();
  }

  protected override IEnumerator SceneRoutine()
  {
    PlayerBirthdaySummonsCutscene birthdaySummonsCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.ronald = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Ronald", new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 5f, 0.0f));
      this.ronald.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
    }), new UnityAction(((Cutscene) birthdaySummonsCutscene).Continue));
    yield return (object) birthdaySummonsCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.8f);
    birthdaySummonsCutscene.ronald.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(1f);
    birthdaySummonsCutscene.ronald.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1.5f);
    birthdaySummonsCutscene.ronald.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.75f);
    birthdaySummonsCutscene.ronald.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 5f, 0.0f)
      },
      new PathDescription()
      {
        location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 1.7f, 0.0f)
      }
    });
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ronald);
    yield return (object) birthdaySummonsCutscene.DialogueSingle(ScriptLocalization.Birthday_Intro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatsGoingOn, (UnityAction) (() => response = 1)),
      (ScriptLocalization.Birthday_Intro_O1B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) birthdaySummonsCutscene.DialogueSingle(ScriptLocalization.Birthday_Intro_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Birthday_Intro_O2, (UnityAction) null)
      }, false);
    else
      yield return (object) birthdaySummonsCutscene.DialogueSingle(ScriptLocalization.Birthday_Intro_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Birthday_Intro_O2, (UnityAction) null)
      }, false);
    yield return (object) birthdaySummonsCutscene.DialogueSingle(ScriptLocalization.Birthday_Intro_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Intro_O4A, (UnityAction) null),
      (ScriptLocalization.Birthday_Intro_O4B, (UnityAction) null)
    }, true);
    Player.Instance.QuestList.StartQuest("PlayerBirthdayQuest");
    birthdaySummonsCutscene.ronald.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 1.7f, 0.0f)
      },
      new PathDescription()
      {
        location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 5f, 0.0f)
      }
    });
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.ronald)), new UnityAction(((Cutscene) birthdaySummonsCutscene).Continue));
    yield return (object) birthdaySummonsCutscene.WaitForContinue();
    birthdaySummonsCutscene.Complete();
  }
}
