// Decompiled with JetBrains decompiler
// Type: Wish.BossWeedStartJumpCutscene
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

public class BossWeedStartJumpCutscene : Cutscene
{
  public List<PathDescription> _playerPath;
  public List<PathDescription> _playerPathWithHelp;
  [SerializeField]
  private List<PathDescription> _liamPath;
  [SerializeField]
  private List<PathDescription> _emmaPath;
  [SerializeField]
  private List<PathDescription> _elizabethPath;
  public NPCAI liamAi;
  private NPCAI emmaAi;
  private NPCAI elizabethAi;

  private void Start()
  {
  }

  protected override void Update() => this.Initialize();

  public override void Initialize() => this.Begin();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BossWeedStartJumpCutscene startJumpCutscene = this;
    JumpRopeGameController.Instance.Weedil.canInteract = true;
    if (!JumpRopeGameController.Instance.hasHelp)
    {
      yield return (object) new WaitForSeconds(0.25f);
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WeedilSoloJumpCutscene"))
      {
        startJumpCutscene.StartCoroutine(startJumpCutscene.NoHelpCutscene());
      }
      else
      {
        SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Help, ScriptLocalization.Tooltips_WeedilHelp_Text, new List<(Transform, Vector3, Direction)>(), 31 /*0x1F*/, (UnityAction) (() => { }));
        startJumpCutscene.Complete();
      }
    }
    else if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WeedilHelpJumpCutscene"))
    {
      startJumpCutscene.SpawnHelp();
      startJumpCutscene.StartCoroutine(startJumpCutscene.HelpCutscene());
    }
    else
    {
      startJumpCutscene.SpawnHelpTakeTwo();
      startJumpCutscene.Complete();
    }
  }

  private IEnumerator NoHelpCutscene()
  {
    BossWeedStartJumpCutscene startJumpCutscene = this;
    Player.Instance.facingDirection = Direction.North;
    bool rules = false;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    yield return (object) startJumpCutscene.DialogueSingle(ScriptLocalization.BossWeedStartJump_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.IGotIT, (UnityAction) (() => { })),
      (ScriptLocalization.BossWeedStartJump_O1B, (UnityAction) (() => rules = true))
    }, true);
    if (rules)
      yield return (object) startJumpCutscene.DialogueSingle(ScriptLocalization.BossWeedStartJump_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.IGotIT, (UnityAction) (() => { }))
      }, true);
    yield return (object) startJumpCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedStartJump_D3, false);
    Player.Instance.SetFullPath(startJumpCutscene._playerPath, 5f, (UnityAction) (() =>
    {
      JumpRopeGameController.Instance.DisablePlayer();
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) startJumpCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    JumpRopeGameController.Instance.StartJumpGame();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilSoloJumpCutscene", true);
    startJumpCutscene.Complete();
  }

  private IEnumerator HelpCutscene()
  {
    BossWeedStartJumpCutscene startJumpCutscene = this;
    Player.Instance.facingDirection = Direction.North;
    // ISSUE: reference to a compiler-generated method
    startJumpCutscene.emmaAi.SetFullPath(startJumpCutscene._emmaPath, new UnityAction(startJumpCutscene.\u003CHelpCutscene\u003Eb__14_0), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    startJumpCutscene.elizabethAi.SetFullPath(startJumpCutscene._elizabethPath, new UnityAction(startJumpCutscene.\u003CHelpCutscene\u003Eb__14_1), 0.0f, true);
    yield return (object) startJumpCutscene.WaitForContinue();
    JumpRopeGameController.Instance.LiamGO.SetActive(true);
    startJumpCutscene.liamAi.canInteract = true;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Liam");
    JumpRopeGameController.Instance.EmmaGO.SetActive(true);
    startJumpCutscene.emmaAi.canInteract = true;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Emma");
    JumpRopeGameController.Instance.ElizabethGO.SetActive(true);
    startJumpCutscene.elizabethAi.canInteract = true;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Elizabeth");
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    yield return (object) startJumpCutscene.DialogueSingle(ScriptLocalization.BossWeedStartJump_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedStartJump_O4, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emma);
    yield return (object) startJumpCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedStartJump_Emma_OL, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elizabeth);
    yield return (object) startJumpCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedStartJump_Elizabeth_OL, false);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(startJumpCutscene._playerPathWithHelp, 5f, new UnityAction(startJumpCutscene.\u003CHelpCutscene\u003Eb__14_2));
    yield return (object) startJumpCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    JumpRopeGameController.Instance.StartJumpGame();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilHelpJumpCutscene", true);
    startJumpCutscene.Complete();
  }

  public void SpawnHelp()
  {
    this.emmaAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Emma");
    this.emmaAi.transform.position = (Vector3) this._emmaPath[0].location;
    this.emmaAi.FacingDirection = Direction.North;
    this.emmaAi.canInteract = false;
    this.elizabethAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elizabeth");
    this.elizabethAi.transform.position = (Vector3) this._elizabethPath[0].location;
    this.elizabethAi.FacingDirection = Direction.North;
    this.elizabethAi.canInteract = false;
    this.liamAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Liam");
    this.liamAi.transform.position = (Vector3) this._liamPath[0].location;
    this.liamAi.FacingDirection = Direction.North;
    this.liamAi.canInteract = false;
  }

  public void SpawnHelpTakeTwo()
  {
    JumpRopeGameController.Instance.EmmaGO.SetActive(true);
    JumpRopeGameController.Instance.ElizabethGO.SetActive(true);
    JumpRopeGameController.Instance.LiamGO.SetActive(true);
  }
}
