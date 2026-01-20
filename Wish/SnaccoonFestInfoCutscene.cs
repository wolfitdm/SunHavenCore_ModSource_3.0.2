// Decompiled with JetBrains decompiler
// Type: Wish.SnaccoonFestInfoCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SnaccoonFestInfoCutscene : Cutscene
{
  [SerializeField]
  private GameObject basket;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DOVirtual.DelayedCall(1f, (TweenCallback) (() => SnaccoonFestController.Instance.StartMiniGame()));
  }

  protected override IEnumerator SceneRoutine()
  {
    SnaccoonFestInfoCutscene festInfoCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festInfoCutscene.\u003CSceneRoutine\u003Eb__2_0), new UnityAction(((Cutscene) festInfoCutscene).Continue));
    yield return (object) festInfoCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) festInfoCutscene.DialogueSingle(ScriptLocalization.SnaccoonFest_Event_Info_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SnaccoonFest_Event_Info_R1, (UnityAction) (() => { }))
    }, true);
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => { }), new UnityAction(((Cutscene) festInfoCutscene).Continue));
    yield return (object) festInfoCutscene.WaitForContinue();
    festInfoCutscene.Complete();
  }

  private void SpawnBasket()
  {
    this.LiftArms();
    GameObject gameObject = Object.Instantiate<GameObject>(this.basket, Vector3.zero, Quaternion.identity);
    gameObject.transform.SetParent(Player.Instance.transform);
    gameObject.transform.localPosition = new Vector3(0.0f, 0.25f, 0.75f);
    gameObject.name = "PlayerBasket";
    SnaccoonFestController.Instance.PlayerBasket = gameObject;
  }

  private void LiftArms()
  {
    Player.Instance.SetPlayerAnimation(new PlayerAnimation()
    {
      facingDirection = Player.Instance.facingDirection,
      hideUseItem = true,
      hold = WeaponHold.NoGrip,
      swing = SwingAnimation.ItemHold
    });
  }
}
