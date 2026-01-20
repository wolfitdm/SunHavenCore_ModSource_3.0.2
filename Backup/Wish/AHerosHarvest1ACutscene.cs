// Decompiled with JetBrains decompiler
// Type: Wish.AHerosHarvest1ACutscene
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

public class AHerosHarvest1ACutscene : Cutscene
{
  public NPCAI tonya;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.tonya.EndInteract(0);
    this.tonya.canInteract = false;
    NPCAI tonya = this.tonya;
    List<PathDescription> path = new List<PathDescription>();
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(368.5f, 126.3953f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(370.5f, 126.3953f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(370.5f, 124.3953f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(384.5f, 124.3953f, 0.0f)
    });
    UnityAction onComplete = (UnityAction) (() =>
    {
      this.tonya.onInteract = (UnityAction) null;
      this.tonya.canInteract = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.tonya);
    });
    tonya.SetFullPath(path, onComplete, 0.0f, true);
    Player.Instance.QuestList.CompleteQuest("AHerosHarvest1AQuest");
    Player.Instance.QuestList.StartQuest("AHerosHarvest1BQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    AHerosHarvest1ACutscene harvest1Acutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      harvest1Acutscene.Complete();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Tonya);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) harvest1Acutscene.DialogueSingle(ScriptLocalization.AHerosHarvest1A_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest1A_O1A, (UnityAction) null),
      (ScriptLocalization.AHerosHarvest1A_O1B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
