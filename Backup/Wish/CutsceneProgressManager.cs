// Decompiled with JetBrains decompiler
// Type: Wish.CutsceneProgressManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class CutsceneProgressManager : MonoBehaviour
{
  private void Awake() => CutsceneProgressManager.HandleCutsceneProgress();

  public static void HandleCutsceneProgress()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BarracksIntroCutscene1") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BarracksIntroCutscene2") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BarracksIntroCutscene3") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BarracksIntroCutscene4"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BarracksIntroCutscene1", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BarracksIntroCutscene2", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BarracksIntroCutscene3", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BarracksIntroCutscene4", false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("QuarryCutscene1") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("QuarryCutscene2"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("QuarryCutscene1", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("QuarryCutscene2", false);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheMysteryOfNelvari2Quest") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheMysteryOfNelvari3Quest") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheMysteryOfNelvari4Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadNelvariBook", true);
    CutsceneProgressManager.CheckForGroupCutsceneProgress(new List<string>()
    {
      "BeachIntroCutscene1",
      "BeachIntroCutscene2"
    });
    CutsceneProgressManager.CheckForGroupCutsceneProgress(new List<string>()
    {
      "BulletinBoardCutscene1",
      "BulletinBoardCutscene2"
    });
    CutsceneProgressManager.CheckForGroupCutsceneProgress(new List<string>()
    {
      "PathToNelvariCutscene6",
      "PathToNelvariCutscene7"
    });
  }

  private static void CheckForGroupCutsceneProgress(List<string> progressIDs)
  {
    foreach (string progressId in progressIDs)
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(progressId))
      {
        using (List<string>.Enumerator enumerator = progressIDs.GetEnumerator())
        {
          if (enumerator.MoveNext())
          {
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(enumerator.Current, false);
            break;
          }
        }
      }
    }
  }
}
