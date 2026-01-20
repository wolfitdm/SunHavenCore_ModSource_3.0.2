// Decompiled with JetBrains decompiler
// Type: Wish.FerrisWheelSeats
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class FerrisWheelSeats : MonoBehaviour
{
  public int SeatNumber;
  public bool IsSeatEmpty;

  private void OnTriggerEnter2D(Collider2D col)
  {
    if (!(col.name == "FerrisWheelStopZone") || !this.IsSeatEmpty)
      return;
    FerrisWheel.Instance.EnterSeat(this.SeatNumber);
  }

  private void OnTriggerExit2D(Collider2D col)
  {
    if (!(col.name == "FerrisWheelStopZone") || !this.IsSeatEmpty)
      return;
    FerrisWheel.Instance.ExitSeat();
  }
}
