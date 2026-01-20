// Decompiled with JetBrains decompiler
// Type: Wish.CraftingUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class CraftingUI : MonoBehaviour
{
  public TextMeshProUGUI titleText;
  public Transform notificationContainer;
  public Transform craftingPane;
  public Slider worldProgressSlider;
  public Slider screenProgressSlider;
  public UnityEngine.UI.Button cancelButton;
  public UnityEngine.UI.Button closeButton;
  public List<ItemImage> craftingQueueImages;
  public List<UnityEngine.UI.Button> craftingQueueCancelButtons;
  public NavigationElement exitNavElement;
  public NavigationElement hasMatsNavElement;
  [Header("Sort/Filter")]
  public SunHavenInputField sortByInput;
  public Toggle sortHasMats;
  public Toggle sortUseNearbyChests;
  public Toggle sortLowToHighRarityToggle;
  public Toggle sortHighToLowRarityToggle;
  public Toggle sortLowToHighPriceToggle;
  public Toggle sortHighToLowPriceToggle;
  public List<Image> tabs;
  [HideInInspector]
  public float value;
}
