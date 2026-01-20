// Decompiled with JetBrains decompiler
// Type: Wish.ConfrontingDynusCutscene5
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

public class ConfrontingDynusCutscene5 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private NPCAI demonKing;
  [SerializeField]
  private NPCAI xyla;
  [SerializeField]
  private NPCAI darius;

  private void OnDisable()
  {
    if ((bool) (Object) this.xyla)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.xyla);
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("ConfrontingDynus3Quest");
    Player.Instance.QuestList.StartQuest("ConfrontingDynus4Quest");
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.xyla)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.xyla);
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  protected override IEnumerator SceneRoutine()
  {
    ConfrontingDynusCutscene5 confrontingDynusCutscene5 = this;
    confrontingDynusCutscene5.xyla = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Xyla", new Vector3(-100f, 0.0f, 0.0f));
    confrontingDynusCutscene5.darius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Darius", new Vector3(-100f, 0.0f, 0.0f));
    Player.Instance.SetFullPath(confrontingDynusCutscene5._playerPath, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    foreach (CameraSpot cameraSpot in confrontingDynusCutscene5.cinCamera.cameraSpots)
      cameraSpot.zoom = Player.Instance.Camera.orthographicSize;
    confrontingDynusCutscene5.cinCamera.gameObject.SetActive(true);
    confrontingDynusCutscene5.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(4f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) confrontingDynusCutscene5.DialogueSingleNoResponse("You've returned, eh? I thought maybe the forest would eat you alive. It looks like you've got some tricks up your sleeve - not a bad quality for a citizen of Withergate![]You have all ten crystals? Very good. A deal is a deal, newcomer. You may pass into Dynus's chambers. Head through the altar room to find the Moon Dragon... and good luck.", true);
    confrontingDynusCutscene5.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    confrontingDynusCutscene5.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(confrontingDynusCutscene5.cinCamera.transform.position);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) confrontingDynusCutscene5).Continue));
    yield return (object) confrontingDynusCutscene5.WaitForContinue();
    confrontingDynusCutscene5.Complete();
  }
}
