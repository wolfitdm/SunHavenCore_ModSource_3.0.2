// Decompiled with JetBrains decompiler
// Type: Wish.BarCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BarCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _luciaPath;
  private NPCAI luciaAI;

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(175.9167f, 97.81644f), "Bar", onFade: (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("luciacutscene", true);
    DestroyUtilities.DestroyDebug((Object) this.luciaAI.gameObject);
  }

  protected override IEnumerator SceneRoutine()
  {
    BarCutscene barCutscene = this;
    barCutscene.luciaAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia");
    barCutscene.luciaAI.transform.position = (Vector3) barCutscene._luciaPath[0].location;
    // ISSUE: reference to a compiler-generated method
    barCutscene.luciaAI.SetFullPath(barCutscene._luciaPath, new UnityAction(barCutscene.\u003CSceneRoutine\u003Eb__4_0), 0.0f, true);
    Player.Instance.SetPosition((Vector3) barCutscene._playerPath[0].location);
    Player.Instance.SetFullPath(barCutscene._playerPath, 2.5f);
    yield return (object) barCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(barCutscene.luciaAI.Bust, barCutscene.luciaAI.NPCName);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      "Hello traveler.",
      "I am your guide."
    };
    UnityAction onComplete = new UnityAction(((Cutscene) barCutscene).Continue);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) barCutscene.WaitForContinue();
    barCutscene.Complete();
  }
}
