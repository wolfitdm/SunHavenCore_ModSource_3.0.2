// Decompiled with JetBrains decompiler
// Type: Wish.JabbuSlug
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class JabbuSlug : MonoBehaviour
{
  [SerializeField]
  private Animator anim;

  public void Smacked()
  {
    this.anim.SetLayerWeight(1, 1f);
    this.anim.SetBool(nameof (Smacked), true);
  }

  public void Land() => this.anim.SetBool(nameof (Land), true);

  public void GuardPlayLand()
  {
    this.anim.SetLayerWeight(1, 1f);
    this.anim.Play("Jabbus_Slug_Land");
  }
}
