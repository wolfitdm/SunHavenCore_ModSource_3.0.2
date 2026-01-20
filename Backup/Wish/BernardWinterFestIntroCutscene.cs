// Decompiled with JetBrains decompiler
// Type: Wish.BernardWinterFestIntroCutscene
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

public class BernardWinterFestIntroCutscene : Cutscene
{
  public NPCAI bernard;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.bernard.EndInteract(0);
    this.bernard.canInteract = false;
    NPCAI bernard = this.bernard;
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
      this.bernard.onInteract = (UnityAction) null;
      this.bernard.canInteract = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernard);
    });
    bernard.SetFullPath(path, onComplete, 0.0f, true);
  }

  protected override IEnumerator SceneRoutine()
  {
    BernardWinterFestIntroCutscene festIntroCutscene = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) festIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_Intro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatDoYouNeed, (UnityAction) null),
      (ScriptLocalization.WinterFest_Intro_O1B, (UnityAction) null)
    }, false);
    yield return (object) festIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_Intro_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_Intro_O2A, (UnityAction) null),
      (ScriptLocalization.WinterFest_Intro_O2B, (UnityAction) null)
    }, false);
    yield return (object) festIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_Intro_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_Intro_O3A, (UnityAction) null),
      (ScriptLocalization.WinterFest_Intro_O3B, (UnityAction) null)
    }, false);
    yield return (object) festIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_Intro_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_Intro_O4A, (UnityAction) null)
    }, false);
    yield return (object) festIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_Intro_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_Intro_O5A, (UnityAction) null)
    }, true);
    Player.Instance.QuestList.StartQuest("HolidaySoup");
    festIntroCutscene.Complete();
  }
}
