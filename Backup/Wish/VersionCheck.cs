// Decompiled with JetBrains decompiler
// Type: Wish.VersionCheck
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class VersionCheck : MonoBehaviour
{
  private const string VersionKey = "GameVersion";

  private void Start() => this.CheckVersion();

  private void CheckVersion()
  {
    string version = Application.version;
    string str = PlayerPrefs.GetString("GameVersion", string.Empty);
    if (!string.IsNullOrEmpty(str))
    {
      if (!version.Equals(str))
      {
        Debug.Log((object) $"Version has changed from {str} to {version}");
        Action<string, string> playingNewVersion = GlobalEvents.OnPlayingNewVersion;
        if (playingNewVersion != null)
          playingNewVersion(str, version);
      }
    }
    else
    {
      Debug.Log((object) ("No previous version found. Current version is " + version));
      Action<string, string> playingNewVersion = GlobalEvents.OnPlayingNewVersion;
      if (playingNewVersion != null)
        playingNewVersion(string.Empty, version);
    }
    PlayerPrefs.SetString("GameVersion", version);
    PlayerPrefs.Save();
  }
}
