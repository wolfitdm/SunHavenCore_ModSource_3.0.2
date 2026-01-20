// Decompiled with JetBrains decompiler
// Type: Wish.PetCursor
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class PetCursor : MonoBehaviour
{
  private Pet pet;
  private Ray ray;
  private RaycastHit hit;

  private void Awake()
  {
    this.pet = this.GetComponentInParent<Pet>();
    Physics.queriesHitTriggers = true;
  }

  private void Update()
  {
    this.ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    if (!Physics.Raycast(this.ray, out this.hit, 1000f, (int) SingletonBehaviour<Prefabs>.Instance.interactables))
      return;
    MonoBehaviour.print((object) this.hit.collider.name);
  }
}
