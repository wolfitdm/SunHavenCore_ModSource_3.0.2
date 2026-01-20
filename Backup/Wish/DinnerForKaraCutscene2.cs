// Decompiled with JetBrains decompiler
// Type: Wish.DinnerForKaraCutscene2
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

public class DinnerForKaraCutscene2 : Cutscene
{
  private NPCAI kara;
  [SerializeField]
  private PathDescription karaPath;
  [SerializeField]
  private PathDescription playerPath;

  private void OnDisable()
  {
    if (!(bool) (Object) this.kara)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.kara);
  }

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.ShowAllUI(true);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.kara);
    Player.Instance.QuestList.CompleteQuest("GetTheSpaghettiReadyQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DinnerForKaraCutscene2 forKaraCutscene2 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) forKaraCutscene2).Continue));
    yield return (object) forKaraCutscene2.WaitForContinue();
    UIHandler.Instance.HideAllUI();
    Player.Instance.facingDirection = Direction.North;
    Player.Instance.SetPosition((Vector3) forKaraCutscene2.playerPath.location);
    forKaraCutscene2.kara = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kara", (Vector3) forKaraCutscene2.karaPath.location);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) forKaraCutscene2.DialogueSingle("Oh? You have something for me, XX?", new List<(string, UnityAction)>()
    {
      ("Hey Kara, I've brought you a spaghetti dinner.", (UnityAction) null)
    }, false);
    yield return (object) forKaraCutscene2.DialogueSingle("Oh! Why thank you, XX. Erm, what's the occasion, if I might ask?[]... ... ...[]Oh, I see. Pod's pen pal letter?[]... ... ...[]He told you that <i>my</i>  favorite food is spaghetti?[]Spaghetti is <i>Pod's</i>  favorite food! Oh, Pod... he's always trying to help me. He's really a good boy...[]<i>Kara looks down at the spaghetti and you think you spot a soft twinkle in her eyes... but only for a moment, before she regains her composure.</i>[]Oh Pod, you're too young to be worrying about me like this... you're growing up so fast...[]Everything's going to be okay...[]...Oh but nevermind that, XX. Pod and I can share this, we usually split our dinner anyways. I'm sure he'll be pleased. ...It looks absolutely delicious, did you make it yourself?", new List<(string, UnityAction)>()
    {
      ("The ingredients are fresh from my farm.", (UnityAction) null),
      ("It wasn't too much work, don't worry about it!", (UnityAction) null)
    }, false);
    yield return (object) forKaraCutscene2.DialogueSingle("Hehe... well, thank you again, XX. It was very thoughtful of you to do this.", new List<(string, UnityAction)>()
    {
      ("You're welcome.", (UnityAction) null),
      ("Don't mention it.", (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) forKaraCutscene2).Continue));
    yield return (object) forKaraCutscene2.WaitForContinue();
    forKaraCutscene2.Complete();
  }
}
