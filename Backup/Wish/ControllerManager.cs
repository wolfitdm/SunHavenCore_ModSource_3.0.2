// Decompiled with JetBrains decompiler
// Type: Wish.ControllerManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Rewired;

#nullable disable
namespace Wish;

public class ControllerManager : SingletonBehaviour<ControllerManager>
{
  public static bool HasController;

  private void Update()
  {
    Rewired.Player.ControllerHelper controllers = ReInput.players.GetPlayer(0).controllers;
    Controller activeController = controllers.GetLastActiveController();
    ControllerManager.HasController = controllers.joystickCount > 0 && activeController != null && activeController.type == ControllerType.Joystick;
  }
}
