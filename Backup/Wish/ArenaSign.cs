// Decompiled with JetBrains decompiler
// Type: Wish.ArenaSign
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.Utilities;
using UnityEngine;

#nullable disable
namespace Wish;

public class ArenaSign : MonoBehaviour
{
  [SerializeField]
  private Inspectable inspectable;

  private void Start()
  {
    if (DayCycle.Weekday != 2 && DayCycle.Weekday != 6)
      this.inspectable.inspectionText = ScriptLocalization.Signs_Arena_NoBrawl;
    else
      this.inspectable.inspectionText = this.GetBossDescription();
  }

  private string GetBossDescription()
  {
    string progressStringWorld = SingletonBehaviour<GameSave>.Instance.GetProgressStringWorld("ArenaBoss");
    if (progressStringWorld.IsNullOrWhitespace() || !progressStringWorld.Contains("Boss"))
    {
      ArenaNPC.GetNewArenaBoss();
      progressStringWorld = SingletonBehaviour<GameSave>.Instance.GetProgressStringWorld("ArenaBoss");
    }
    if (progressStringWorld.Contains("SnakeBoss"))
      return ScriptLocalization.Signs_Arena_Tyrantviper;
    if (progressStringWorld.Contains("CandyBoss"))
      return ScriptLocalization.Signs_Arena_CandySlime;
    return progressStringWorld.Contains("TreeBoss") ? ScriptLocalization.Signs_Arena_OakGuardian : progressStringWorld;
  }
}
