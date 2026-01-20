// Decompiled with JetBrains decompiler
// Type: Wish.TimeTravelerCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class TimeTravelerCutscene : OvernightCutscene
{
  [SerializeField]
  private GameObject timeMachinePrefab;
  private GameObject timeMachine;

  protected override void OnStartOvernightCutscene()
  {
    Vector3 position = new Vector3(366.6667f, 120.7385f, 0.0f);
    this.timeMachine = Object.Instantiate<GameObject>(this.timeMachinePrefab, position, Quaternion.identity);
    Player.Instance.OverrideCameraZoomLevel = true;
    float num = 5.625f;
    Player.Instance.CameraZoomLevel = num;
    Player.Instance.SetPosition(position);
  }

  protected override IEnumerator OnMiddleOfOvernightCutscene()
  {
    TimeTravelerCutscene travelerCutscene = this;
    yield return (object) new WaitForSeconds(2.5f);
    DialogueController.Instance.SetDefaultBox("???");
    yield return (object) travelerCutscene.DialogueSingleNoResponse(ScriptLocalization.TimeTraveler_D1, false);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) travelerCutscene.DialogueSingleNoResponse(ScriptLocalization.TimeTraveler_D2, true);
    Player.Instance.Inventory.AddItem(11595);
    travelerCutscene.timeMachine.GetComponentInChildren<Animator>().Play("Leave");
    yield return (object) new WaitForSeconds(6.3f);
    if ((bool) (Object) travelerCutscene.timeMachine)
      DestroyUtilities.DestroyDebug((Object) travelerCutscene.timeMachine.gameObject);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.OverrideCameraZoomLevel = false;
  }

  private void OnDestroy()
  {
    if (!(bool) (Object) this.timeMachine)
      return;
    DestroyUtilities.DestroyDebug((Object) this.timeMachine.gameObject);
  }
}
