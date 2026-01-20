// Decompiled with JetBrains decompiler
// Type: Wish.StartIdleRandomly
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class StartIdleRandomly : MonoBehaviour
{
  [SerializeField]
  private bool startRandom = true;
  [SerializeField]
  private float startTime;

  private void Start()
  {
    if ((Object) this.GetComponent<Animator>().runtimeAnimatorController == (Object) null)
      return;
    if (this.startRandom)
      this.GetComponent<Animator>().Play("Base Layer.Idle", 0, Random.Range(0.0f, 1f));
    else
      this.GetComponent<Animator>().Play("Base Layer.Idle", 0, this.startTime);
  }
}
