// Decompiled with JetBrains decompiler
// Type: Wish.EasySelection
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class EasySelection
{
  public static void EasySelectOn()
  {
    Utilities.FindObject(GameObject.Find("Player"), "UI")?.SetActive(false);
    Utilities.FindObject(GameObject.Find("Player"), "UI_Quests")?.SetActive(false);
    Utilities.FindObject(GameObject.Find("SharedManager"), "ScreenFade")?.SetActive(false);
    Utilities.FindObject(GameObject.Find("Manager"), "UI")?.SetActive(false);
    Utilities.FindObject(GameObject.Find("SharedManager"), "Quantum Console")?.SetActive(false);
    Utilities.FindObject(GameObject.Find("SharedManager"), "MainUIManager")?.SetActive(false);
    Utilities.FindObject(GameObject.Find("SharedManager"), "UI")?.SetActive(false);
    Utilities.FindObject(GameObject.Find("SharedManager"), "UI_VirtualKeyboard")?.SetActive(false);
    Utilities.FindObject(GameObject.Find("SharedManager"), "PartyEventsUI")?.SetActive(false);
  }

  public static void EasySelectOff()
  {
    Utilities.FindObject(GameObject.Find("Player"), "UI")?.SetActive(true);
    Utilities.FindObject(GameObject.Find("Player"), "UI_Quests")?.SetActive(true);
    Utilities.FindObject(GameObject.Find("SharedManager"), "ScreenFade")?.SetActive(true);
    Utilities.FindObject(GameObject.Find("Manager"), "UI")?.SetActive(true);
    Utilities.FindObject(GameObject.Find("SharedManager"), "Quantum Console")?.SetActive(true);
    Utilities.FindObject(GameObject.Find("SharedManager"), "MainUIManager")?.SetActive(true);
    Utilities.FindObject(GameObject.Find("SharedManager"), "UI")?.SetActive(true);
    Utilities.FindObject(GameObject.Find("SharedManager"), "UI_VirtualKeyboard")?.SetActive(true);
    Utilities.FindObject(GameObject.Find("SharedManager"), "PartyEventsUI")?.SetActive(true);
  }
}
