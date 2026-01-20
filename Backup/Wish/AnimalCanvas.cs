// Decompiled with JetBrains decompiler
// Type: Wish.AnimalCanvas
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class AnimalCanvas : MonoBehaviour
{
  public TextMeshProUGUI level;
  public TextMeshProUGUI name;
  public Slider hungerSlider;
  public Slider relationshipSlider;
  public Slider goldenRelationshipSlider;
  public Image fullHungerImage;
  public Image hasFoodImage;
  public Image hungerSliderFill;
  public Gradient hungerGradient;
  public GameObject namePlateContainer;
  public GameObject hasFoodContainer;
  public GameObject wasPetToday;
}
