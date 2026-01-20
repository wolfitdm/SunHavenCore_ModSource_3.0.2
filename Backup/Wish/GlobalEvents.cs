// Decompiled with JetBrains decompiler
// Type: Wish.GlobalEvents
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;

#nullable disable
namespace Wish;

public static class GlobalEvents
{
  public static Action<string, Action> OnStartPartyEvent;
  public static Action OnWaitingForOtherPlayersStart;
  public static Action OnWaitingForOtherPlayersEnd;
  public static Action OnCoinsChanged;
  public static Action OnOrbsChanged;
  public static Action OnTicketsChanged;
  public static Action<string, string> OnPlayingNewVersion;
}
