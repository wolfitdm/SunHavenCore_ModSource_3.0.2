// Decompiled with JetBrains decompiler
// Type: Wish.WorldInteraction
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class WorldInteraction : Entity
{
  public GameObject interactionObject;
  [SerializeField]
  private Transform interactionImage;
  [SerializeField]
  private Transform interaction2Image;
  [SerializeField]
  private Transform controllerInteractionImage;
  [SerializeField]
  private Transform controllerInteraction2Image;
  [SerializeField]
  private Transform interactionsParent;
  [SerializeField]
  private GameObject interactionPrefab;
  [SerializeField]
  private TextMeshProUGUI interactButtonTMP;
  [SerializeField]
  private TextMeshProUGUI interact2ButtonTMP;

  public void SetInteractionText(List<string> text)
  {
    if (MouseVisualManager.UsingController)
    {
      this.interactionImage.gameObject.SetActive(false);
      this.interaction2Image.gameObject.SetActive(false);
      this.controllerInteractionImage.gameObject.SetActive(true);
      this.controllerInteraction2Image.gameObject.SetActive(text != null && text.Count >= 2);
    }
    else
    {
      this.interactionImage.gameObject.SetActive(true);
      this.interaction2Image.gameObject.SetActive(text != null && text.Count >= 2);
      this.controllerInteractionImage.gameObject.SetActive(false);
      this.controllerInteraction2Image.gameObject.SetActive(false);
      this.interactButtonTMP.text = JoystickGlyphs.GetControllerGlyph("Interact");
      this.interact2ButtonTMP.text = JoystickGlyphs.GetControllerGlyph("Pickup");
    }
    foreach (Component component in this.interactionsParent)
      DestroyUtilities.DestroyDebug((Object) component.gameObject);
    if (text == null || text.Count <= 0)
      return;
    for (int index = 0; index < text.Count; ++index)
      Object.Instantiate<GameObject>(this.interactionPrefab, this.interactionsParent).GetComponentInChildren<TextMeshProUGUI>().text = LocalizeText.TranslateText(text[index].Trim().RemoveWhitespace(), text[index]);
  }

  public void SetInteractionImage(int index)
  {
    this.interactionImage.localPosition = new Vector3(-1f, (float) (-0.02083333395421505 - (double) (index * 35) / 48.0));
  }
}
