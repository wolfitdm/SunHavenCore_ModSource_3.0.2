// Decompiled with JetBrains decompiler
// Type: Wish.StuffHappeningOvernight
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class StuffHappeningOvernight : MonoBehaviour
{
  [SerializeField]
  private Player player;
  [SerializeField]
  private List<StuffHappeningOvernight.ProgressAndCutscene> cutscenes = new List<StuffHappeningOvernight.ProgressAndCutscene>();

  private void Awake()
  {
    this.player.OnStartSleep += new UnityAction(this.OnBeginOvernightScreen);
    this.player.OnBeginOvernightScreen += new UnityAction(this.QueueRoutines);
  }

  private void OnDestroy()
  {
    if (!((UnityEngine.Object) this.player != (UnityEngine.Object) null))
      return;
    this.player.OnStartSleep -= new UnityAction(this.OnBeginOvernightScreen);
    this.player.OnBeginOvernightScreen -= new UnityAction(this.QueueRoutines);
  }

  private void OnBeginOvernightScreen()
  {
    if (!GameManager.Host)
      return;
    foreach (StuffHappeningOvernight.ProgressAndCutscene cutscene in this.cutscenes)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(cutscene.progress.progressID, false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ForceOvernightCutscene"))
    {
      if (DayCycle.Day >= 10)
        StuffHappeningOvernight.RollForCutscene("Cutscene_TimeMachine", 0.1f);
      if (DayCycle.Day >= 30)
        StuffHappeningOvernight.RollForCutscene("Cutscene_ShootingStar", 0.1f);
      if (DayCycle.Day >= 5)
        StuffHappeningOvernight.RollForCutscene("Cutscene_GhostWatering", 0.2f);
      if (DayCycle.Day >= 3)
        StuffHappeningOvernight.RollForCutscene("Cutscene_DeliveryDragon", 0.35f);
      if (DayCycle.Day >= 7)
        StuffHappeningOvernight.RollForCutscene("Cutscene_EliosShadow", 0.15f);
      if (DayCycle.Day >= 7)
        StuffHappeningOvernight.RollForCutscene("Cutscene_DynusShadow", 0.15f);
      if (SingletonBehaviour<DayCycle>.Instance.Season == Season.Fall || SingletonBehaviour<DayCycle>.Instance.Season == Season.Summer)
        StuffHappeningOvernight.RollForCutscene("Cutscene_Seedil", 0.025f);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ForceOvernightCutscene", false);
    }
    else
    {
      if (DayCycle.Day >= 10)
        StuffHappeningOvernight.RollForCutscene("Cutscene_TimeMachine", 0.01f);
      if (DayCycle.Day >= 30)
        StuffHappeningOvernight.RollForCutscene("Cutscene_ShootingStar", 0.01f);
      if (DayCycle.Day >= 5)
        StuffHappeningOvernight.RollForCutscene("Cutscene_GhostWatering", 0.02f);
      if (DayCycle.Day >= 3)
        StuffHappeningOvernight.RollForCutscene("Cutscene_DeliveryDragon", 0.035f);
      if (DayCycle.Day >= 7)
        StuffHappeningOvernight.RollForCutscene("Cutscene_EliosShadow", 0.015f);
      if (DayCycle.Day >= 7)
        StuffHappeningOvernight.RollForCutscene("Cutscene_DynusShadow", 0.015f);
      if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Fall && SingletonBehaviour<DayCycle>.Instance.Season != Season.Summer)
        return;
      StuffHappeningOvernight.RollForCutscene("Cutscene_Seedil", 0.025f);
    }
  }

  private void QueueRoutines()
  {
    foreach (StuffHappeningOvernight.ProgressAndCutscene cutscene in this.cutscenes)
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(cutscene.progress.progressID))
        this.player.overnightQueue.EnqueueCoroutine(cutscene.cutscene.BeginRoutine());
    }
  }

  private static void RollForCutscene(string cutscene, float chance)
  {
    if (!Utilities.Chance(chance))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(cutscene, true);
  }

  [Serializable]
  public class ProgressAndCutscene
  {
    public Progress progress;
    public Cutscene cutscene;
  }
}
