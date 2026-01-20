// Decompiled with JetBrains decompiler
// Type: Wish.RollerCoaster
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class RollerCoaster : MonoBehaviour
{
  [SerializeField]
  private Animator[] _cartAnims;

  private void Start() => this.StartCoroutine("RunRollerCoaster");

  private IEnumerator RunRollerCoaster()
  {
    while (true)
    {
      this._cartAnims[3].Play("Idle");
      this._cartAnims[0].Play("Coaster_Track00");
      yield return (object) new WaitForSeconds(7f);
      this._cartAnims[0].Play("Idle");
      this._cartAnims[1].Play("Coaster_Track01");
      yield return (object) new WaitForSeconds(5f);
      this._cartAnims[1].Play("Idle");
      this._cartAnims[2].Play("Coaster_Track02");
      yield return (object) new WaitForSeconds(5f);
      this._cartAnims[2].Play("Idle");
      this._cartAnims[3].Play("Coaster_Track03");
      yield return (object) new WaitForSeconds(15f);
    }
  }
}
