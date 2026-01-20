// Decompiled with JetBrains decompiler
// Type: Wish.HelpNotification
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class HelpNotification : SingletonBehaviour<HelpNotification>
{
  [SerializeField]
  private Transform notificationsParent;
  [SerializeField]
  private HelpObjective helpObjectivePrefab;
  private Dictionary<int, HelpObjective> callers = new Dictionary<int, HelpObjective>();
  public const int AirSkip = 1;
  public const int PlaceHouse = 2;
  public const int HitDummy = 3;
  public const int HitDummyAirborne = 4;
  public const int HitDummyCrossbow = 5;
  public const int OpenBulletinBoard = 6;
  public const int BreakQuarryRocks = 7;
  public const int CatchFish = 8;
  public const int CatchFishHelp = 9;
  public const int UnspentSkillpoints = 10;
  public const int UsedHoe = 11;
  public const int UsedWateringCan = 12;
  public const int FilledWateringCan = 13;
  public const int PlantSeeds = 14;

  public void SendNotification(string text, int notificationID)
  {
    HelpObjective helpObjective1;
    if (this.callers.TryGetValue(notificationID, out helpObjective1))
    {
      helpObjective1.notificationTMP.text = text;
    }
    else
    {
      HelpObjective helpObjective2 = Object.Instantiate<HelpObjective>(this.helpObjectivePrefab, this.notificationsParent);
      helpObjective2.notificationTMP.text = text;
      this.callers[notificationID] = helpObjective2;
    }
  }

  public void DisableNotification(int notificationID)
  {
    HelpObjective helpObjective;
    if (!this.callers.TryGetValue(notificationID, out helpObjective))
      return;
    DestroyUtilities.DestroyDebug((Object) helpObjective.gameObject);
    this.callers.Remove(notificationID);
  }
}
