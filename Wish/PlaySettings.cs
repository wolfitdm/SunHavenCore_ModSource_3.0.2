// Decompiled with JetBrains decompiler
// Type: Wish.PlaySettings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "PlaySettings", menuName = "Settings/PlaySettings", order = 11)]
[Serializable]
public class PlaySettings : ScriptableObject
{
  public bool spawnEnemies;
  public bool spawnFish;
  public bool enableEmotes;
  public bool enableDayCycle;
  public bool requireBed;
  public bool skipEndOfDayScreen;
  public bool allowDeath;
  public bool unlockAllSpells = true;
  public bool fastDialogue;
  public Speed DayCycleSpeed;

  public float daySpeed
  {
    get
    {
      switch (this.DayCycleSpeed)
      {
        case Speed.x0:
          return 0.0f;
        case Speed.x1:
          return 60f;
        case Speed.x10:
          return 600f;
        case Speed.x100:
          return 6000f;
        case Speed.x1000:
          return 60000f;
        default:
          return 60f;
      }
    }
  }
}
