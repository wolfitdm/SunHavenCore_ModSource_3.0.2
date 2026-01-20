// Decompiled with JetBrains decompiler
// Type: Wish.SWArrow
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class SWArrow : MonoBehaviour
{
  public string StopPoint;
  [SerializeField]
  private SpriteRenderer _wheelSRen;
  [SerializeField]
  private Sprite[] _wheelHighLights;

  public void OnTriggerEnter2D(Collider2D other)
  {
    this.StopPoint = other.name;
    string name = other.name;
    // ISSUE: reference to a compiler-generated method
    switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(name))
    {
      case 8029348:
        if (!(name == "AppleCore"))
          break;
        this._wheelSRen.sprite = this._wheelHighLights[0];
        break;
      case 748583519:
        if (!(name == "10RTickets"))
          break;
        this._wheelSRen.sprite = this._wheelHighLights[4];
        break;
      case 771216480:
        if (!(name == "Damage"))
          break;
        this._wheelSRen.sprite = this._wheelHighLights[2];
        break;
      case 1044774115:
        if (!(name == "5RTickets"))
          break;
        this._wheelSRen.sprite = this._wheelHighLights[1];
        break;
      case 1091948930:
        if (!(name == "Random"))
          break;
        this._wheelSRen.sprite = this._wheelHighLights[7];
        break;
      case 2840227364:
        if (!(name == "20Tickets"))
          break;
        this._wheelSRen.sprite = this._wheelHighLights[5];
        break;
      case 3488619379:
        if (!(name == "50RTickets"))
          break;
        this._wheelSRen.sprite = this._wheelHighLights[3];
        break;
      case 3545880983:
        if (!(name == "100RTickets"))
          break;
        this._wheelSRen.sprite = this._wheelHighLights[6];
        break;
    }
  }
}
