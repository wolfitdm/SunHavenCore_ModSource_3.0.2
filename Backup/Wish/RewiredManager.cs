// Decompiled with JetBrains decompiler
// Type: Wish.RewiredManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Rewired;
using UnityEngine;

#nullable disable
namespace Wish;

public class RewiredManager : SingletonBehaviour<RewiredManager>
{
  [SerializeField]
  private Rewired.UI.ControlMapper.ControlMapper controlMapper;

  public static bool KeybindsOpen
  {
    get => SingletonBehaviour<RewiredManager>.Instance.controlMapper.isOpen;
  }

  public void OpenKeybinds()
  {
    this.controlMapper.Open();
    ReInput.players.GetPlayer(0).controllers.maps.SetMapsEnabled(false, "Default");
  }

  public void CloseKeybinds()
  {
    this.controlMapper.Close(true);
    ReInput.players.GetPlayer(0).controllers.maps.SetMapsEnabled(true, "Default");
  }
}
