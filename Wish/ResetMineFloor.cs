// Decompiled with JetBrains decompiler
// Type: Wish.ResetMineFloor
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ResetMineFloor : MonoBehaviour
{
  private void Start() => this.ResetMinecartRoom();

  private void ResetMinecartRoom()
  {
    Cart.currentRoom = 0;
    Cart.rewardRoom = "";
  }
}
