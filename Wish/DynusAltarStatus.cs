// Decompiled with JetBrains decompiler
// Type: Wish.DynusAltarStatus
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public class DynusAltarStatus
{
  public static int GetNumAltars()
  {
    int numAltars = 0;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarFarming"))
      ++numAltars;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarFishing"))
      ++numAltars;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarForaging"))
      ++numAltars;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarFruit"))
      ++numAltars;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarGold"))
      ++numAltars;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarMining"))
      ++numAltars;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarCooking"))
      ++numAltars;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarRareItems"))
      ++numAltars;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarWithergate"))
      ++numAltars;
    return numAltars;
  }
}
