// Decompiled with JetBrains decompiler
// Type: EncylopediaItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;
using Wish;

#nullable disable
public class EncylopediaItem : MonoBehaviour
{
  [SerializeField]
  private GameObject discoveredImage;
  [SerializeField]
  private RectTransform itemSpawnPoint;
  [SerializeField]
  private GameObject itemPrefab;
  [SerializeField]
  private Material disabledShader;
  [SerializeField]
  public NavigationElement navElement;
  [SerializeField]
  private ItemImage itemImage;
  [SerializeField]
  private Image image;

  public void Initialize(ItemData item, bool isDisabled)
  {
    this.itemImage.Initialize(item.GenerateItem(), false);
    if (isDisabled)
    {
      this.discoveredImage.SetActive(false);
      this.image.material = this.disabledShader;
    }
    else
    {
      this.discoveredImage.SetActive(true);
      this.image.material = (Material) null;
    }
    this.itemImage.CanHover = Settings.EnableCheats || !isDisabled;
    this.image.SetNativeSize();
  }
}
