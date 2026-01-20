// Decompiled with JetBrains decompiler
// Type: Wish.MiningMuseumRewardCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class MiningMuseumRewardCutscene : Cutscene
{
  private Progress altar;

  public void BeginCutscene(Progress progress)
  {
    this.altar = progress;
    this.Begin();
  }

  public override void Complete()
  {
    DialogueController.Instance.CancelDialogue();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    MiningMuseumRewardCutscene museumRewardCutscene = this;
    yield return (object) new WaitForSeconds(2.5f);
    DialogueController.Instance.SetDefaultBox((string) null);
    if (museumRewardCutscene.altar.progressID == "GoldenBundle")
    {
      Utilities.UnlockAcheivement(26);
      yield return (object) museumRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.MiningMuseumReward_D, false);
    }
    museumRewardCutscene.Complete();
  }
}
