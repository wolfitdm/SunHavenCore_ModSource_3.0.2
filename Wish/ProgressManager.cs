// Decompiled with JetBrains decompiler
// Type: Wish.ProgressManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;

#nullable disable
namespace Wish;

public class ProgressManager : SingletonBehaviour<ProgressManager>
{
  public List<ProgressResetWithOffset> resetEveryXDay;
  public List<ProgressReset> resetAfterXDays;

  public void UpdateProgress()
  {
    foreach (ProgressResetWithOffset progressResetWithOffset in this.resetEveryXDay)
    {
      if (DayCycle.Day % progressResetWithOffset.day == progressResetWithOffset.offset)
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(progressResetWithOffset.progress.progressID, false);
    }
    foreach (ProgressReset resetAfterXday in this.resetAfterXDays)
    {
      int num = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(resetAfterXday.progress.progressID + "day");
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(resetAfterXday.progress.progressID) && num == 0)
      {
        num = DayCycle.Day;
        SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(resetAfterXday.progress.progressID + "day", num);
      }
      if (DayCycle.Day - num + 1 >= resetAfterXday.day)
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(resetAfterXday.progress.progressID, false);
        SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(resetAfterXday.progress.progressID + "day", 0);
      }
    }
  }
}
