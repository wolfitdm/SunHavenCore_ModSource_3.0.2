// Decompiled with JetBrains decompiler
// Type: Wish.PlayerBirthdayEndEventCutscene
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

public class PlayerBirthdayEndEventCutscene : Cutscene
{
  [SerializeField]
  private Animator pinataAnim;
  [SerializeField]
  private Transform pinata;
  [SerializeField]
  private List<RandomArray> candyDrops;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PlayerBirthdayEndEventCutscene endEventCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    endEventCutscene.pinataAnim.Play("elios_pinata_break");
    foreach (RandomArray candyDrop in endEventCutscene.candyDrops)
    {
      if (candyDrop.Length > 0)
      {
        int amount;
        ItemData itemData = candyDrop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
          Pickup.Spawn(endEventCutscene.pinata.position.x + 4f, endEventCutscene.pinata.position.y + 2f, endEventCutscene.pinata.position.z, itemData.id, amount, pickupTime: 1.77f, spawnForce: 350f);
      }
    }
    PlayerBirthdayController.Instance.StartNPCClapping();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Everyone);
    yield return (object) endEventCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_EndEvent_D1, true);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) endEventCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_EndEvent_D2, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      PlayerBirthdayController.Instance.npcsPreCakeGO.SetActive(true);
      PlayerBirthdayController.Instance.npcsDuringPinataGO.SetActive(false);
      PlayerBirthdayController.Instance.SetEventOverLines();
    }), new UnityAction(((Cutscene) endEventCutscene).Continue));
    yield return (object) endEventCutscene.WaitForContinue();
    endEventCutscene.Complete();
  }
}
