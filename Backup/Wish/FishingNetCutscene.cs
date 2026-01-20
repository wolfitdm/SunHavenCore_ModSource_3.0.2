// Decompiled with JetBrains decompiler
// Type: Wish.FishingNetCutscene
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

public class FishingNetCutscene : Cutscene
{
  public NPCAI peter;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.peter.EndInteract(0);
    this.peter.canInteract = false;
    NPCAI peter = this.peter;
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
      this.peter.onInteract = (UnityAction) null;
      this.peter.canInteract = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.peter);
    });
    peter.SetFullPath(path, onComplete, 0.0f, true);
  }

  protected override IEnumerator SceneRoutine()
  {
    FishingNetCutscene fishingNetCutscene = this;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) fishingNetCutscene.DialogueSingle(ScriptLocalization.FishingNet_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FishingNet_O1A, (UnityAction) null),
      (ScriptLocalization.FishingNet_O1B, (UnityAction) null)
    }, false);
    yield return (object) fishingNetCutscene.DialogueSingle(ScriptLocalization.FishingNet_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FishingNet_O2, (UnityAction) null)
    }, false);
    Player.Instance.Inventory.AddItem(10455);
    yield return (object) fishingNetCutscene.DialogueSingle(ScriptLocalization.FishingNet_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FishingNet_O3, (UnityAction) null)
    }, false);
    Player.Instance.Inventory.AddItem(11201);
    yield return (object) fishingNetCutscene.DialogueSingle(ScriptLocalization.FishingNet_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FishingNet_O4, (UnityAction) null)
    }, false);
    yield return (object) fishingNetCutscene.DialogueSingleNoResponse(ScriptLocalization.FishingNet_D5, true);
    fishingNetCutscene.Complete();
  }
}
