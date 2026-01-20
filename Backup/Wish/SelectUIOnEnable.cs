// Decompiled with JetBrains decompiler
// Type: Wish.SelectUIOnEnable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class SelectUIOnEnable : MonoBehaviour
{
  public void Select()
  {
    if (!MouseVisualManager.UsingController)
      return;
    this.StartCoroutine(this.SelectDefaultButton());
  }

  private void OnEnable() => this.Select();

  private IEnumerator SelectDefaultButton()
  {
    SelectUIOnEnable selectUiOnEnable = this;
    yield return (object) null;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    yield return (object) null;
    EventSystem.current.SetSelectedGameObject(selectUiOnEnable.gameObject);
    yield return (object) null;
  }
}
