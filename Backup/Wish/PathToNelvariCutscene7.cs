// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene7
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

public class PathToNelvariCutscene7 : Cutscene
{
  [SerializeField]
  protected GameObject barrier;
  [SerializeField]
  protected ManaInfusable plant;
  private NPCAI lucia;

  private void OnEnable() => this.plant.onInfuse += new UnityAction(((Cutscene) this).Begin);

  private void OnDisable()
  {
    if ((bool) (Object) this.lucia)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    this.plant.onInfuse -= new UnityAction(((Cutscene) this).Begin);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("PathToNelvari16Quest", "Lucia");
    Cutscene.WithinMultipartCutscene = false;
    this.barrier.SetActive(false);
    if (!(bool) (Object) this.lucia)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene7 nelvariCutscene7 = this;
    Cutscene.WithinMultipartCutscene = true;
    nelvariCutscene7.barrier.SetActive(true);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene7).Continue));
    yield return (object) nelvariCutscene7.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(59.33334f, 82.08331f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    nelvariCutscene7.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(55.75f, 82.08331f, 0.0f));
    nelvariCutscene7.lucia.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene7.lucia);
    yield return (object) nelvariCutscene7.DialogueSingle(ScriptLocalization.PathToNelvari7_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari7_O01, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene7.DialogueSingle(ScriptLocalization.PathToNelvari7_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari7_O02, (UnityAction) null)
    }, true);
    Player.Instance.Inventory.AddItem(3080, 2, true);
    yield return (object) nelvariCutscene7.DialogueSingle(ScriptLocalization.PathToNelvari7_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari7_O03, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene7).Continue));
    yield return (object) nelvariCutscene7.WaitForContinue();
    nelvariCutscene7.Complete();
  }
}
