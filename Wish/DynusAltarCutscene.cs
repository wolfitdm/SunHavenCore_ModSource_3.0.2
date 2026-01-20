// Decompiled with JetBrains decompiler
// Type: Wish.DynusAltarCutscene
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

public class DynusAltarCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> playerPath2;
  [SerializeField]
  private List<PathDescription> butlerPath1;
  [SerializeField]
  private List<PathDescription> butlerPath2;
  [SerializeField]
  private NPCAI butler;
  private HungryMonster altar;

  public override void Initialize()
  {
    foreach (HungryMonster componentsInChild in GameManager.DecorationContainer.GetComponentsInChildren<HungryMonster>(true))
    {
      if (!componentsInChild.transform.parent.name.Equals("Pre-Placed") && componentsInChild.progressTokenWhenFull.progressID.Equals("DynusAltarRareItems"))
      {
        this.altar = componentsInChild;
        break;
      }
    }
    if (Player.Instance.QuestList.HasQuest("ConfrontingDynus4Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DynusAltarCutscene), false);
    base.Initialize();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.butler.FacingDirection = Direction.South;
    this.butler.canInteract = true;
    if ((bool) (Object) this.altar)
    {
      Player.Instance.Interactions.AddInteractable((IInteractable) this.altar);
      this.altar.Interact(0);
    }
    if (Player.Instance.QuestList.HasQuest("ConfrontingDynus4Quest"))
      Player.Instance.QuestList.CompleteQuest("ConfrontingDynus4Quest");
    Player.Instance.QuestList.StartQuest("ConfrontingDynus5Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DynusAltarCutscene dynusAltarCutscene = this;
    Player.Instance.SetFullPath(dynusAltarCutscene.playerPath, 2.75f, new UnityAction(((Cutscene) dynusAltarCutscene).Continue));
    dynusAltarCutscene.butler.transform.position = (Vector3) dynusAltarCutscene.butlerPath1[0].location;
    dynusAltarCutscene.butler.FacingDirection = Direction.South;
    dynusAltarCutscene.butler.canInteract = false;
    yield return (object) new WaitForSeconds(1f);
    dynusAltarCutscene.butler.SetFullPath(dynusAltarCutscene.butlerPath1, new UnityAction(((Cutscene) dynusAltarCutscene).Continue), 0.0f, true);
    yield return (object) dynusAltarCutscene.WaitForContinue();
    yield return (object) dynusAltarCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(dynusAltarCutscene.butler.Bust, dynusAltarCutscene.butler.NPCName);
    int response = 0;
    yield return (object) dynusAltarCutscene.DialogueSingle(ScriptLocalization.DynusAltar_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DynusAltar_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DynusAltar_O01B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) dynusAltarCutscene.DialogueSingle(ScriptLocalization.DynusAltar_D2, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.DynusAltar_O01B, (UnityAction) null)
        }, false);
        yield return (object) dynusAltarCutscene.DialogueSingleNoResponse(ScriptLocalization.DynusAltar_D3, true);
        break;
      case 1:
        yield return (object) dynusAltarCutscene.DialogueSingle(ScriptLocalization.DynusAltar_D3, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.DynusAltar_O01A, (UnityAction) null)
        }, false);
        yield return (object) dynusAltarCutscene.DialogueSingleNoResponse(ScriptLocalization.DynusAltar_D2, true);
        break;
    }
    dynusAltarCutscene.butler.SetFullPath(dynusAltarCutscene.butlerPath2, new UnityAction(((Cutscene) dynusAltarCutscene).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(dynusAltarCutscene.playerPath2, 2.75f, (UnityAction) (() => Player.Instance.facingDirection = Direction.West));
    yield return (object) dynusAltarCutscene.WaitForContinue();
    dynusAltarCutscene.butler.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(dynusAltarCutscene.butler.Bust, dynusAltarCutscene.butler.NPCName);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.DynusAltar_D4
    };
    UnityAction onComplete = new UnityAction(((Cutscene) dynusAltarCutscene).Continue);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) dynusAltarCutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.North;
    dynusAltarCutscene.Complete();
  }
}
