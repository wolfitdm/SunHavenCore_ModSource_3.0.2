// Decompiled with JetBrains decompiler
// Type: Wish.GlowRingEquipFunction
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "GlowRingEquipFunction", menuName = "ArmorEquipFunction/GlowRingEquipFunction", order = 10)]
[Serializable]
public class GlowRingEquipFunction : ArmorEquipFunction
{
  [SerializeField]
  private GameObject glowPrefab;

  public override void EquipArmor(Player player, bool vanity)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.glowPrefab, player.AnimationLayers.transform);
    gameObject.name = "GlowRingGlow";
    gameObject.transform.localPosition = new Vector3(0.0f, 0.0f, -3f);
  }

  public override void UnequipArmor(Player player, bool vanity)
  {
    DestroyUtilities.DestroyDebug((UnityEngine.Object) player.AnimationLayers.transform.Find("GlowRingGlow").gameObject);
  }
}
