// Decompiled with JetBrains decompiler
// Type: Wish.SliderIncrementController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[RequireComponent(typeof (Slider))]
public class SliderIncrementController : 
  MonoBehaviour,
  ISelectHandler,
  IEventSystemHandler,
  IDeselectHandler
{
  public float incrementAmount = 0.1f;
  public float startingIncrementAmount = 0.33333f;
  private Slider slider;
  private Rewired.Player rewiredPlayer;
  private bool selected;
  private float value;
  private bool isReadyToMove;
  private bool wasAxisZero = true;

  private void Start()
  {
    this.slider = this.GetComponent<Slider>();
    this.value = this.slider.value;
    this.rewiredPlayer = ReInput.players.GetPlayer(0);
  }

  private void Update()
  {
    if (!this.selected || !MouseVisualManager.UsingController)
      return;
    float axis = this.rewiredPlayer.GetAxis("UIHorizontal");
    if ((double) axis == 0.0)
    {
      this.isReadyToMove = true;
      this.wasAxisZero = true;
    }
    else
    {
      if (!this.isReadyToMove)
        return;
      if (this.wasAxisZero && (double) this.startingIncrementAmount > 0.0)
      {
        if ((double) axis < -0.5)
        {
          this.value -= (float) ((double) this.startingIncrementAmount / 1.5 - 0.0099999997764825821);
          this.value = Mathf.Round(this.value / this.startingIncrementAmount) * this.startingIncrementAmount;
          this.wasAxisZero = false;
        }
        else if ((double) axis > 0.5)
        {
          this.value += (float) ((double) this.startingIncrementAmount / 1.5 + 0.0099999997764825821);
          this.value = Mathf.Round(this.value / this.startingIncrementAmount) * this.startingIncrementAmount;
          this.wasAxisZero = false;
        }
      }
      else if ((double) axis < -0.89999997615814209)
        this.value -= this.incrementAmount * Time.unscaledDeltaTime;
      else if ((double) axis > 0.89999997615814209)
        this.value += this.incrementAmount * Time.unscaledDeltaTime;
      this.value = Mathf.Clamp(this.value, this.slider.minValue, this.slider.maxValue);
      this.slider.value = this.value;
    }
  }

  public void OnSelect(BaseEventData eventData)
  {
    this.selected = true;
    this.isReadyToMove = false;
    this.wasAxisZero = true;
  }

  public void OnDeselect(BaseEventData eventData)
  {
    this.selected = false;
    this.isReadyToMove = false;
  }

  private void OnDisable()
  {
    this.selected = false;
    this.isReadyToMove = false;
  }
}
