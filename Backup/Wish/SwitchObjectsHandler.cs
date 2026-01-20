// Decompiled with JetBrains decompiler
// Type: Wish.SwitchObjectsHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-100000000)]
public class SwitchObjectsHandler : MonoBehaviour
{
  [SerializeField]
  private List<GameObject> objectsToDisableOnSwitch = new List<GameObject>();
  [SerializeField]
  private List<Component> componentsToDisableOnSwitch = new List<Component>();
}
