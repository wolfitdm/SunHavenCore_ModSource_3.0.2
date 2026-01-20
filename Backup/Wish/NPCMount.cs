// Decompiled with JetBrains decompiler
// Type: Wish.NPCMount
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class NPCMount : MonoBehaviour
{
  [SerializeField]
  private AI ai;
  private Animator animator;

  private void Awake() => this.animator = this.GetComponent<Animator>();

  private void LateUpdate() => this.animator.SetInteger("Direction", (int) this.ai.FacingDirection);
}
