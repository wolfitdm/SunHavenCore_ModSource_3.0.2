// Decompiled with JetBrains decompiler
// Type: Wish.SnaccoonResultsCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SnaccoonResultsCutscene : Cutscene
{
  private NPCAI gorwin;
  private string scoreLevel;
  [SerializeField]
  private GameObject[] rewardSnaccoons;
  private string rewardText;
  private int rewardNumber;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    SnaccoonResultsCutscene snaccoonResultsCutscene = this;
    snaccoonResultsCutscene.scoreLevel = SnaccoonFestMiniGameController.Instance.ScoreLevel;
    snaccoonResultsCutscene.CheckRewardText();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(snaccoonResultsCutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) snaccoonResultsCutscene).Continue));
    yield return (object) snaccoonResultsCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) snaccoonResultsCutscene.DialogueSingleNoResponse(snaccoonResultsCutscene.rewardText, false);
    yield return (object) new WaitForSeconds(0.5f);
    snaccoonResultsCutscene.gorwin.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) snaccoonResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.SnaccoonFest_Event_Results_D5, true);
    yield return (object) new WaitForSeconds(1f);
    snaccoonResultsCutscene.GiveRewardItem();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(snaccoonResultsCutscene.\u003CSceneRoutine\u003Eb__6_1), new UnityAction(((Cutscene) snaccoonResultsCutscene).Continue));
    yield return (object) snaccoonResultsCutscene.WaitForContinue();
  }

  private void PutArmsDown() => Player.Instance.CancelPlayerAnimation();

  private void CheckRewardText()
  {
    if (this.scoreLevel == "High")
    {
      this.rewardText = ScriptLocalization.SnaccoonFest_Event_Results_D4;
      this.rewardNumber = 0;
    }
    else if (this.scoreLevel == "Medium")
    {
      this.rewardText = ScriptLocalization.SnaccoonFest_Event_Results_D2;
      this.rewardNumber = 1;
    }
    else
    {
      if (!(this.scoreLevel == "Low"))
        return;
      this.rewardText = ScriptLocalization.SnaccoonFest_Event_Results_D1;
      this.rewardNumber = 2;
    }
  }

  private void GiveRewardItem()
  {
    if (this.scoreLevel == "High")
      Player.Instance.Inventory.AddItem(4494, 1, true);
    else if (this.scoreLevel == "Medium")
    {
      Player.Instance.Inventory.AddItem(4399, 1, true);
    }
    else
    {
      if (!(this.scoreLevel == "Low"))
        return;
      Player.Instance.Inventory.AddItem(4398, 1, true);
    }
  }
}
