// Decompiled with JetBrains decompiler
// Type: Wish.LanternFestMainCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LanternFestMainCutscene : Cutscene
{
  [SerializeField]
  private GameObject groupedNPCs;
  [SerializeField]
  private GameObject scatteredNPCs;
  [SerializeField]
  private GameObject lanternPrefab;
  [SerializeField]
  private GameObject playerLantern;
  [SerializeField]
  private LanternFestLantern[] npcLanterns;
  [SerializeField]
  private Transform dragon;
  [SerializeField]
  private PathDescription playerLocation;
  [SerializeField]
  private PathDescription luciaStartLocation;
  [SerializeField]
  private PathDescription luciaEndLocation;
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI catherine;
  [SerializeField]
  private CinematicCamera cinCamera0;
  [SerializeField]
  private CinematicCamera cinCamera1;
  [SerializeField]
  private bool dragonFly;

  public override void Complete()
  {
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("LanternFestival5Quest")), (UnityAction) (() =>
    {
      DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
      DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
      int year = time.Year;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int month = time.Month;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int day = time.Day;
      int hour = Mathf.Clamp(23, 6, 23);
      DateTime dateTime = new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Utc);
      instance.Time = dateTime;
      Player.Instance.facingDirection = Direction.South;
    }));
    base.Complete();
  }

  protected override IEnumerator SceneRoutine()
  {
    LanternFestMainCutscene festMainCutscene = this;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) festMainCutscene.DialogueSingleNoResponse(ScriptLocalization.LanternFestMain_D1, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) festMainCutscene).Continue));
    yield return (object) festMainCutscene.WaitForContinue();
    festMainCutscene.cinCamera0.gameObject.SetActive(true);
    festMainCutscene.groupedNPCs.SetActive(true);
    festMainCutscene.scatteredNPCs.SetActive(false);
    festMainCutscene.catherine.SetLayer(0, true);
    Player.Instance.SetPosition((Vector3) festMainCutscene.playerLocation.location);
    Player.Instance.facingDirection = Direction.South;
    GameObject tempLantern = UnityEngine.Object.Instantiate<GameObject>(festMainCutscene.lanternPrefab, new Vector3(107.5f, 103f, -5f), Quaternion.identity);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) festMainCutscene.DialogueSingleNoResponse(ScriptLocalization.LanternFestMain_D2, false);
    tempLantern.GetComponent<LanternFestLantern>().ReleaseLantern();
    yield return (object) new WaitForSeconds(1.25f);
    Player.Instance.Emote((byte) 6);
    yield return (object) new WaitForSeconds(2f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 100f, new UnityAction(((Cutscene) festMainCutscene).Continue));
    yield return (object) festMainCutscene.WaitForContinue();
    festMainCutscene.playerLantern.SetActive(true);
    festMainCutscene.cinCamera0.gameObject.SetActive(false);
    festMainCutscene.cinCamera1.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(3f);
    yield return (object) festMainCutscene.DialogueSingleNoResponse(ScriptLocalization.LanternFestMain_D3, false);
    festMainCutscene.dragon.DOLocalMoveX(80f, 15f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>();
    for (int i = 0; i < festMainCutscene.npcLanterns.Length; ++i)
    {
      festMainCutscene.npcLanterns[i].gameObject.SetActive(true);
      int num1 = UnityEngine.Random.Range(15, 35);
      festMainCutscene.npcLanterns[i].amount = (float) num1;
      int num2 = num1 / 2;
      festMainCutscene.npcLanterns[i].duration = (float) num2;
      festMainCutscene.npcLanterns[i].ReleaseLantern();
      yield return (object) new WaitForSeconds(0.25f);
    }
    yield return (object) new WaitForSeconds(12f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 100f, new UnityAction(((Cutscene) festMainCutscene).Continue));
    yield return (object) festMainCutscene.WaitForContinue();
    festMainCutscene.cinCamera1.gameObject.SetActive(false);
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Lucia);
    yield return (object) festMainCutscene.DialogueSingleNoResponse(ScriptLocalization.LanternFestMain_D4, false);
    yield return (object) new WaitForSeconds(2.6f);
    festMainCutscene.Complete();
  }
}
