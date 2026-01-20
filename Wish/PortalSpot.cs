// Decompiled with JetBrains decompiler
// Type: Wish.PortalSpot
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class PortalSpot : MonoBehaviour
{
  [SerializeField]
  private Direction _facingDirection;
  [SerializeField]
  private bool _oneWay;
  [SerializeField]
  private Transform _teleportDestination;
  [SerializeField]
  private PortalSpot _linkedPortal;
  private bool _usedPortal;

  public void UsePortal() => this._usedPortal = true;

  public void SetDestination(PortalSpot linkedPortal)
  {
    this._linkedPortal = linkedPortal;
    this._oneWay = false;
  }

  public void SetDestination(Transform teleportDestination)
  {
    this._teleportDestination = teleportDestination;
    this._oneWay = true;
  }
}
