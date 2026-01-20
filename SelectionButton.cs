// Decompiled with JetBrains decompiler
// Type: SelectionButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class SelectionButton : MonoBehaviour
{
  [SerializeField]
  private Image buttonImage;
  [SerializeField]
  private Sprite normalSprite;
  [SerializeField]
  private Sprite hoverSprite;
  [SerializeField]
  private Sprite selectedSprite;
  [SerializeField]
  private Sprite disabledSprite;
  private Button buttonComponent;
  public bool IsSelected;
  [SerializeField]
  private SelectionPanelController SelectionPanelController;

  private void Start()
  {
    this.buttonComponent = this.GetComponent<Button>();
    this.buttonComponent.transition = UnityEngine.UI.Selectable.Transition.SpriteSwap;
    this.buttonComponent.spriteState = new SpriteState()
    {
      disabledSprite = this.disabledSprite,
      highlightedSprite = this.hoverSprite,
      pressedSprite = this.selectedSprite,
      selectedSprite = this.hoverSprite
    };
    this.gameObject.AddComponent<PSS.UI.Selectable>();
  }

  public void SetButtonState(bool interactable)
  {
    if (interactable)
      this.ResetButtonToNormal();
    else
      this.DisableButton();
  }

  public void ResetButtonToNormal()
  {
    this.buttonImage.sprite = this.normalSprite;
    this.IsSelected = false;
  }

  private void DisableButton()
  {
    this.buttonImage.sprite = this.disabledSprite;
    this.IsSelected = false;
  }
}
