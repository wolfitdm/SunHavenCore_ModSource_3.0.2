// Decompiled with JetBrains decompiler
// Type: Wish.TrainWindowController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class TrainWindowController : MonoBehaviour
{
  [SerializeField]
  private Animator[] windowAnims;
  [SerializeField]
  private Animator[] npcAnims;

  public void WindowsNormal()
  {
    for (int index = 0; index < this.windowAnims.Length; ++index)
      this.windowAnims[index].Play("Idle");
    for (int index = 0; index < this.npcAnims.Length; ++index)
      this.npcAnims[index].SetBool("Worried", false);
  }

  public void WindowsBlackOut()
  {
    for (int index = 0; index < this.windowAnims.Length; ++index)
      this.windowAnims[index].Play("BlackOut");
    for (int index = 0; index < this.npcAnims.Length; ++index)
      this.npcAnims[index].SetBool("Worried", true);
  }
}
