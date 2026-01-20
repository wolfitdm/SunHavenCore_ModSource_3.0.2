// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters21CCutscene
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

public class DarkWaters21CCutscene : Cutscene
{
  private NPCAI karish;
  [SerializeField]
  private GameObject breakOutNotes;
  [SerializeField]
  private GameObject normalNotes;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private DarkWaters22Cutscene darkWaters22Cutscene;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToCell;

  public override void Initialize()
  {
    base.Initialize();
    if (Player.Instance.QuestList.HasQuest("DarkWaters21Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters21CCutscene), false);
    if (!Player.Instance.QuestList.HasQuest("DarkWaters21Quest") && !Player.Instance.QuestList.HasQuest("DarkWaters22Quest"))
      return;
    this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToCell[0].location);
    this.karish.FacingDirection = Direction.South;
    this.darkWaters22Cutscene.karish = this.karish;
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters21Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters22Quest");
    this.breakOutNotes.SetActive(true);
    this.normalNotes.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters21CCutscene waters21Ccutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => this.cinCamera01.gameObject.SetActive(true)), new UnityAction(((Cutscene) waters21Ccutscene).Continue));
    yield return (object) waters21Ccutscene.WaitForContinue();
    int response = 0;
    Player.Instance.SetFullPath(waters21Ccutscene.playerPathToKarish, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) waters21Ccutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters21Ccutscene.karish.Bust, waters21Ccutscene.karish._bustOffset, waters21Ccutscene.karish.NPCName);
    yield return (object) waters21Ccutscene.DialogueSingle(ScriptLocalization.DarkWaters21C_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters21C_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters21C_O01B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) waters21Ccutscene.DialogueSingle(ScriptLocalization.DarkWaters21C_D02, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.DarkWaters21C_O03, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) waters21Ccutscene.DialogueSingle(ScriptLocalization.DarkWaters21C_D03, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.DarkWaters21C_O03, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) waters21Ccutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters21C_D04, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => this.cinCamera01.gameObject.SetActive(false)), new UnityAction(((Cutscene) waters21Ccutscene).Continue));
    yield return (object) waters21Ccutscene.WaitForContinue();
    waters21Ccutscene.Complete();
  }
}
