// Decompiled with JetBrains decompiler
// Type: Wish.ANewHomeCutscene4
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

public class ANewHomeCutscene4 : Cutscene
{
  private NPCAI Lily;
  [SerializeField]
  private Griffon griffon;
  [SerializeField]
  private CinematicCamera cinCamera;

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("ANewHome5Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Griffon", true);
    UIHandler.Instance.ShowAllUI();
    this.griffon.canChangeActive = true;
    this.griffon.Initialize();
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.Lily)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.Lily);
  }

  protected override IEnumerator SceneRoutine()
  {
    ANewHomeCutscene4 anewHomeCutscene4 = this;
    anewHomeCutscene4.griffon.SetActive(false);
    anewHomeCutscene4.griffon.canChangeActive = false;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) anewHomeCutscene4).Continue));
    yield return (object) anewHomeCutscene4.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(131.0417f, 102.4126f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    anewHomeCutscene4.Lily = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lily", new Vector3(135.5f, 85.14745f, 0.0f));
    anewHomeCutscene4.Lily.FacingDirection = Direction.West;
    CraftingTable[] tables = Object.FindObjectsOfType(typeof (CraftingTable)) as CraftingTable[];
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Griffon);
    int response = -1;
    do
    {
      do
      {
        do
        {
          string opener = ScriptLocalization.ANewHome4_D1;
          switch (response)
          {
            case 0:
              opener = ScriptLocalization.ANewHome4_D2;
              break;
            case 2:
              opener = ScriptLocalization.ANewHome4_D3;
              break;
            case 3:
              opener = ScriptLocalization.ANewHome4_D4;
              break;
            case 4:
              opener = ScriptLocalization.ANewHome4_D5;
              break;
            case 6:
              opener = $"{ScriptLocalization.ANewHome4_D6A}  <sprite=\"berry_icon\" index=0>{ScriptLocalization.ANewHome4_D6B}";
              break;
            case 8:
              opener = ScriptLocalization.ANewHome4_D7;
              break;
          }
          yield return (object) anewHomeCutscene4.DialogueSingle(opener, new List<(string, UnityAction)>()
          {
            (ScriptLocalization.ANewHome4_O1, (UnityAction) (() => response = 0)),
            (ScriptLocalization.ANewHome4_O2, (UnityAction) (() => response = 1)),
            (ScriptLocalization.ANewHome4_O3, (UnityAction) (() => response = 2))
          }, false);
        }
        while (response != 1);
        anewHomeCutscene4.griffon.Pet();
        yield return (object) anewHomeCutscene4.DialogueSingle(ScriptLocalization.ANewHome4_D8, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.ANewHome4_O4, (UnityAction) (() => response = 3)),
          (ScriptLocalization.ANewHome4_O5, (UnityAction) (() => response = 4)),
          (ScriptLocalization.ANewHome4_O6, (UnityAction) (() => response = 5))
        }, false);
      }
      while (response != 5);
      anewHomeCutscene4.griffon.SetActive(true);
      yield return (object) anewHomeCutscene4.DialogueSingle($"{ScriptLocalization.ANewHome4_D9A}  <sprite=\"berry_icon\" index=0>{ScriptLocalization.ANewHome4_D9B}", new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ANewHome4_O7 + "  <sprite=\"berry_icon\" index=0>)", (UnityAction) (() => response = 6)),
        ($"{ScriptLocalization.ANewHome4_O8A}  <sprite=\"berry_icon\" index=0> {ScriptLocalization.ANewHome4_O8B}", (UnityAction) (() => response = 7)),
        ("(Prod the   <sprite=\"berry_icon\" index=0> " + ScriptLocalization.ANewHome4_O9B, (UnityAction) (() => response = 8))
      }, false);
    }
    while (response != 7);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) anewHomeCutscene4.DialogueSingleNoResponse("<i>(You bow your head and look at the ground. Though you can not see the griffon, after a few tentative moments you finally feel it gently pluck the berry  <sprite=\"berry_icon\" index=0>from your hand.)</i>", false);
    anewHomeCutscene4.Lily._moveSpeedMultiplier = 2.6f;
    anewHomeCutscene4.griffon.Feed();
    NPCAI lily = anewHomeCutscene4.Lily;
    List<PathDescription> path = new List<PathDescription>();
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(135.5f, 86.09025f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(135.5f, 102.4126f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(133.0417f, 102.4126f, 0.0f)
    });
    UnityAction onComplete = new UnityAction(((Cutscene) anewHomeCutscene4).Continue);
    lily.SetFullPath(path, onComplete, 0.0f, true);
    yield return (object) anewHomeCutscene4.WaitForContinue();
    anewHomeCutscene4.Lily._moveSpeedMultiplier = 1f;
    yield return (object) anewHomeCutscene4.DialogueSingleNoResponse($"{ScriptLocalization.ANewHome4_D11A}  <sprite=\"berry_icon\" index=0>{ScriptLocalization.ANewHome4_D11B}", false);
    DialogueController.Instance.SetDialogueBustVisuals(SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Lily"));
    yield return (object) anewHomeCutscene4.DialogueSingle(ScriptLocalization.ANewHome4_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome4_O10, (UnityAction) null)
    }, true);
    if (!((IList<CraftingTable>) tables).IsNullOrEmpty<CraftingTable>())
    {
      Vector3 tablePos = new Vector3(tables[0].gameObject.transform.position.x, tables[0].gameObject.transform.position.y - 50f, -51f);
      yield return (object) new WaitForSeconds(1f);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
      {
        if ((bool) (Object) this.Lily)
          SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.Lily);
        if (!((IList<CraftingTable>) tables).IsNullOrEmpty<CraftingTable>())
        {
          this.cinCamera.gameObject.transform.position = tablePos;
          this.cinCamera.gameObject.SetActive(true);
        }
        this.Continue();
      }));
      yield return (object) anewHomeCutscene4.WaitForContinue();
      if (!((IList<CraftingTable>) tables).IsNullOrEmpty<CraftingTable>())
      {
        yield return (object) new WaitForSeconds(2f);
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) anewHomeCutscene4.DialogueSingleNoResponse(ScriptLocalization.ANewHome4_D13, true);
        SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => this.cinCamera.gameObject.SetActive(false)), new UnityAction(((Cutscene) anewHomeCutscene4).Continue));
        yield return (object) anewHomeCutscene4.WaitForContinue();
      }
    }
    anewHomeCutscene4.Complete();
  }
}
