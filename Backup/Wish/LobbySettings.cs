// Decompiled with JetBrains decompiler
// Type: Wish.LobbySettings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Steamworks;

#nullable disable
namespace Wish;

public static class LobbySettings
{
  public static bool SharedMoney
  {
    get
    {
      return !GameManager.Multiplayer || !SteamManager.Initialized || SingletonBehaviour<GameSave>.Instance.CurrentWorld.sharedMoney;
    }
  }

  public static ulong MyID
  {
    get
    {
      return GameManager.Multiplayer && SteamManager.Initialized ? SteamUser.GetSteamID().m_SteamID : 0UL;
    }
  }

  public static ulong MySharedID
  {
    get => !LobbySettings.SharedMoney && !GameManager.Host ? LobbySettings.MyID : 0UL;
  }
}
