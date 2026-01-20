// Decompiled with JetBrains decompiler
// Type: Wish.Selector
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class Selector : MonoBehaviour
{
  [SerializeField]
  private RectTransform selection;

  private void Awake() => this.DisableSelector();

  public void SetSelectionOnImage(RectTransform image)
  {
    this.EnableSelector();
    this.selection.transform.position = image.transform.position;
    this.selection.sizeDelta = image.sizeDelta + new Vector2(2f, 2f);
  }

  public void EnableSelector() => this.selection.gameObject.SetActive(true);

  public void DisableSelector() => this.selection.gameObject.SetActive(false);
}
