// Decompiled with JetBrains decompiler
// Type: RacePreview
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class RacePreview : MonoBehaviour
{
  [SerializeField]
  private Image raceImage;
  [SerializeField]
  private Sprite humanImage;
  [SerializeField]
  private Sprite elfImage;
  [SerializeField]
  private Sprite amariImage;
  [SerializeField]
  private Sprite demonImage;
  [SerializeField]
  private Sprite angelImage;
  [SerializeField]
  private Sprite elementalImage;
  [SerializeField]
  private Sprite nagaImage;

  public void SetImage(int index)
  {
    switch (index)
    {
      case 0:
        this.raceImage.sprite = this.humanImage;
        break;
      case 1:
        this.raceImage.sprite = this.elfImage;
        break;
      case 2:
        this.raceImage.sprite = this.demonImage;
        break;
      case 3:
        this.raceImage.sprite = this.angelImage;
        break;
      case 4:
        this.raceImage.sprite = this.amariImage;
        break;
      case 5:
        this.raceImage.sprite = this.elementalImage;
        break;
      case 6:
        this.raceImage.sprite = this.nagaImage;
        break;
    }
  }
}
