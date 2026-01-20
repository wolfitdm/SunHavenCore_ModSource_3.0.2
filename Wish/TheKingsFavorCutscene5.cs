// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorCutscene5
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

public class TheKingsFavorCutscene5 : Cutscene
{
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private List<PathDescription> playerPathToTownHall;
  [SerializeField]
  private List<PathDescription> playerPathToMeeting;
  [SerializeField]
  private List<PathDescription> playerPathToOffCenter;
  [SerializeField]
  private List<PathDescription> playerPathToCenter;
  [SerializeField]
  private List<PathDescription> luciaPathFromTownHall;
  [SerializeField]
  private List<PathDescription> luciaPathToMeeting;
  [SerializeField]
  private List<PathDescription> luciaPathAtMeeting;
  [SerializeField]
  private List<PathDescription> luciaPathToOffCenter;
  [SerializeField]
  private List<PathDescription> luciaPathToCenter;
  private NPCAI lucia;
  [SerializeField]
  private List<PathDescription> bernardPathFromTownHall;
  [SerializeField]
  private List<PathDescription> bernardPathToMeeting;
  [SerializeField]
  private List<PathDescription> bernardPathAtMeeting;
  private NPCAI bernard;
  private NPCAI nathaniel;
  [SerializeField]
  private PathDescription nathanielSpawnPoint;
  private NPCAI riami;
  [SerializeField]
  private PathDescription riamiSpawnPoint;
  private NPCAI solon;
  [SerializeField]
  private PathDescription solonSpawnPoint;
  private NPCAI camila;
  [SerializeField]
  private PathDescription camilaSpawnPoint;
  private NPCAI peter;
  [SerializeField]
  private PathDescription peterSpawnPoint;
  private NPCAI scott;
  [SerializeField]
  private PathDescription scottSpawnPoint;
  private NPCAI kara;
  [SerializeField]
  private PathDescription karaSpawnPoint;
  private NPCAI tonya;
  [SerializeField]
  private PathDescription tonyaSpawnPoint;
  private NPCAI giuseppe;
  [SerializeField]
  private PathDescription giuseppeSpawnPoint;
  private NPCAI jun;
  [SerializeField]
  private PathDescription junSpawnPoint;
  private NPCAI catherine;
  [SerializeField]
  private PathDescription catherineSpawnPoint;
  private NPCAI liam;
  [SerializeField]
  private PathDescription liamSpawnPoint;
  private NPCAI emma;
  [SerializeField]
  private PathDescription emmaSpawnPoint;
  private NPCAI elizabeth;
  [SerializeField]
  private PathDescription elizabethSpawnPoint;
  private NPCAI albert;
  [SerializeField]
  private PathDescription albertSpawnPoint;
  private NPCAI judith;
  [SerializeField]
  private PathDescription judithSpawnPoint;
  private NPCAI billie;
  [SerializeField]
  private PathDescription billieSpawnPoint;
  private NPCAI mari;
  [SerializeField]
  private PathDescription mariSpawnPoint;
  private NPCAI ronald;
  [SerializeField]
  private PathDescription ronaldSpawnPoint;
  private NPCAI roza;
  [SerializeField]
  private PathDescription rozaSpawnPoint;
  private NPCAI claude;
  [SerializeField]
  private PathDescription claudeSpawnPoint;
  private NPCAI lynn;
  [SerializeField]
  private PathDescription lynnSpawnPoint;
  private NPCAI vaan;
  [SerializeField]
  private PathDescription vaanSpawnPoint;
  private NPCAI wornhardt;
  [SerializeField]
  private PathDescription wornhardtSpawnPoint;
  private NPCAI kitty;
  [SerializeField]
  private PathDescription kittySpawnPoint;
  private NPCAI anne;
  [SerializeField]
  private PathDescription anneSpawnPoint;

  private void OnDisable() => this.DestroyNPCs();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.cinCam.SetActive(false);
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor5Quest");
    Player.Instance.QuestList.StartQuest("TheKingsFavor6Quest");
    this.DestroyNPCs();
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorCutscene5 kingsFavorCutscene5 = this;
    Player.Instance.SetFullPath(kingsFavorCutscene5.playerPathToTownHall, 2.1f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    kingsFavorCutscene5.bernard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", (Vector3) kingsFavorCutscene5.bernardPathFromTownHall[0].location);
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene5.bernard.SetFullPath(kingsFavorCutscene5.bernardPathFromTownHall, new UnityAction(kingsFavorCutscene5.\u003CSceneRoutine\u003Eb__69_1), 0.0f, true);
    yield return (object) kingsFavorCutscene5.WaitForContinue();
    kingsFavorCutscene5.bernard.FacingDirection = Direction.South;
    kingsFavorCutscene5.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) kingsFavorCutscene5.luciaPathFromTownHall[0].location);
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene5.lucia.SetFullPath(kingsFavorCutscene5.luciaPathFromTownHall, new UnityAction(kingsFavorCutscene5.\u003CSceneRoutine\u003Eb__69_2), 0.0f, true);
    yield return (object) kingsFavorCutscene5.WaitForContinue();
    kingsFavorCutscene5.lucia.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene5.lucia.Bust, kingsFavorCutscene5.lucia.NPCName);
    yield return (object) kingsFavorCutscene5.DialogueSingle(ScriptLocalization.TheKingsFavor5_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor5_O01, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene5.DialogueSingleWithResponse(ScriptLocalization.TheKingsFavor5_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor5_O02A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor5_O02B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.TheKingsFavor5_D03,
      ScriptLocalization.TheKingsFavor5_D04
    }, true);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(kingsFavorCutscene5.playerPathToMeeting, 2.1f, new UnityAction(kingsFavorCutscene5.\u003CSceneRoutine\u003Eb__69_3));
    kingsFavorCutscene5.lucia.SetFullPath(kingsFavorCutscene5.luciaPathToMeeting, (UnityAction) (() => { }), 0.0f, true);
    kingsFavorCutscene5.bernard.SetFullPath(kingsFavorCutscene5.bernardPathToMeeting, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) kingsFavorCutscene5.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(kingsFavorCutscene5.\u003CSceneRoutine\u003Eb__69_6), new UnityAction(((Cutscene) kingsFavorCutscene5).Continue));
    yield return (object) kingsFavorCutscene5.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    yield return (object) kingsFavorCutscene5.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor5_D05, true);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Raimi);
    yield return (object) kingsFavorCutscene5.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor5_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) kingsFavorCutscene5.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor5_D07, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) kingsFavorCutscene5.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor5_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Albert);
    yield return (object) kingsFavorCutscene5.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor5_D09, true);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene5.lucia.Bust, kingsFavorCutscene5.lucia.NPCName);
    yield return (object) kingsFavorCutscene5.DialogueSingle(ScriptLocalization.TheKingsFavor5_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor5_O10A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor5_O10B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene5.lucia.SetFullPath(kingsFavorCutscene5.luciaPathToOffCenter, new UnityAction(kingsFavorCutscene5.\u003CSceneRoutine\u003Eb__69_7), 0.0f, true);
    yield return (object) kingsFavorCutscene5.WaitForContinue();
    kingsFavorCutscene5.lucia.FacingDirection = Direction.South;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(kingsFavorCutscene5.playerPathToCenter, 2.1f, new UnityAction(kingsFavorCutscene5.\u003CSceneRoutine\u003Eb__69_8));
    yield return (object) kingsFavorCutscene5.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kingsFavorCutscene5.DialogueSingle(ScriptLocalization.TheKingsFavor5_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor5_O11A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor5_O11B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene5.DialogueSingle(ScriptLocalization.TheKingsFavor5_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor5_O12A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor5_O12B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene5.DialogueSingle(ScriptLocalization.TheKingsFavor5_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor5_O13A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor5_O13B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene5.DialogueSingle(ScriptLocalization.TheKingsFavor5_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor5_O14A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor5_O14B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene5.DialogueSingle(ScriptLocalization.TheKingsFavor5_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor5_O15A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor5_O15B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene5.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor5_D16, true);
    Player.Instance.facingDirection = Direction.East;
    kingsFavorCutscene5.lucia.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene5.lucia.Bust, kingsFavorCutscene5.lucia.NPCName);
    yield return (object) kingsFavorCutscene5.DialogueSingle(ScriptLocalization.TheKingsFavor5_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor5_O17A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor5_O17B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene5.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor5_D18, true);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(kingsFavorCutscene5.playerPathToOffCenter, 2.1f, new UnityAction(kingsFavorCutscene5.\u003CSceneRoutine\u003Eb__69_9));
    yield return (object) kingsFavorCutscene5.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene5.lucia.SetFullPath(kingsFavorCutscene5.luciaPathToCenter, new UnityAction(kingsFavorCutscene5.\u003CSceneRoutine\u003Eb__69_10), 0.0f, true);
    yield return (object) kingsFavorCutscene5.WaitForContinue();
    kingsFavorCutscene5.lucia.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(kingsFavorCutscene5.\u003CSceneRoutine\u003Eb__69_11), new UnityAction(((Cutscene) kingsFavorCutscene5).Continue));
    yield return (object) kingsFavorCutscene5.WaitForContinue();
  }

  private void SpawnNPCs()
  {
    this.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", (Vector3) this.nathanielSpawnPoint.location);
    this.nathaniel.FacingDirection = Direction.South;
    this.riami = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Raimi", (Vector3) this.riamiSpawnPoint.location);
    this.riami.FacingDirection = Direction.North;
    this.solon = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Solon", (Vector3) this.solonSpawnPoint.location);
    this.solon.FacingDirection = Direction.North;
    this.camila = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Camila", (Vector3) this.camilaSpawnPoint.location);
    this.camila.FacingDirection = Direction.North;
    this.peter = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Peter", (Vector3) this.peterSpawnPoint.location);
    this.peter.FacingDirection = Direction.North;
    this.scott = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Scott", (Vector3) this.scottSpawnPoint.location);
    this.scott.FacingDirection = Direction.North;
    this.kara = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kara", (Vector3) this.karaSpawnPoint.location);
    this.kara.FacingDirection = Direction.North;
    this.tonya = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Tonya", (Vector3) this.tonyaSpawnPoint.location);
    this.tonya.FacingDirection = Direction.North;
    this.giuseppe = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Giuseppe", (Vector3) this.giuseppeSpawnPoint.location);
    this.giuseppe.FacingDirection = Direction.North;
    this.jun = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Jun", (Vector3) this.junSpawnPoint.location);
    this.jun.FacingDirection = Direction.North;
    this.catherine = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Catherine", (Vector3) this.catherineSpawnPoint.location);
    this.catherine.FacingDirection = Direction.North;
    this.liam = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Liam", (Vector3) this.liamSpawnPoint.location);
    this.liam.FacingDirection = Direction.North;
    this.emma = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Emma", (Vector3) this.emmaSpawnPoint.location);
    this.emma.FacingDirection = Direction.North;
    this.elizabeth = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elizabeth", (Vector3) this.elizabethSpawnPoint.location);
    this.elizabeth.FacingDirection = Direction.North;
    this.albert = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Albert", (Vector3) this.albertSpawnPoint.location);
    this.albert.FacingDirection = Direction.North;
    this.judith = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Judith", (Vector3) this.judithSpawnPoint.location);
    this.judith.FacingDirection = Direction.North;
    this.billie = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Billie", (Vector3) this.billieSpawnPoint.location);
    this.billie.FacingDirection = Direction.North;
    this.mari = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Mari", (Vector3) this.mariSpawnPoint.location);
    this.mari.FacingDirection = Direction.North;
    this.ronald = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Ronald", (Vector3) this.ronaldSpawnPoint.location);
    this.ronald.FacingDirection = Direction.North;
    this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", (Vector3) this.rozaSpawnPoint.location);
    this.roza.FacingDirection = Direction.North;
    this.claude = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Claude", (Vector3) this.claudeSpawnPoint.location);
    this.claude.FacingDirection = Direction.East;
    this.lynn = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lynn", (Vector3) this.lynnSpawnPoint.location);
    this.lynn.FacingDirection = Direction.North;
    this.vaan = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Vaan", (Vector3) this.vaanSpawnPoint.location);
    this.vaan.FacingDirection = Direction.North;
    this.wornhardt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wornhardt", (Vector3) this.wornhardtSpawnPoint.location);
    this.wornhardt.FacingDirection = Direction.North;
    this.kitty = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kitty", (Vector3) this.kittySpawnPoint.location);
    this.kitty.FacingDirection = Direction.North;
    this.anne = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Anne", (Vector3) this.anneSpawnPoint.location);
    this.anne.FacingDirection = Direction.North;
  }

  private void DestroyNPCs()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernard);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathaniel);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.riami);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.solon);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.camila);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.peter);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.scott);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.kara);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.tonya);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.giuseppe);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.jun);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.catherine);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.liam);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.emma);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.elizabeth);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.albert);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.judith);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.billie);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.mari);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.ronald);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.claude);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lynn);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.vaan);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wornhardt);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.kitty);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.anne);
  }
}
