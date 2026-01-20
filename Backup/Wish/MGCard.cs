// Decompiled with JetBrains decompiler
// Type: Wish.MGCard
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class MGCard : MonoBehaviour
{
  public Animator anim;
  public int CardPos;
  private string cardType;
  public bool isSelected;
  public bool isFlipped;
  private bool canBePressed = true;

  public void SetCardType(string type) => this.cardType = type;

  public void OnPress()
  {
    if (!this.canBePressed)
      return;
    this.anim.SetTrigger(this.cardType);
    AudioManager.Instance.PlayAudio(MGController.Instance.SFX_CardFlip, 1f);
    this.DisableButton();
    this.isSelected = true;
    this.isFlipped = true;
    if (MGController.Instance.SelectAmt == 0)
      MGController.Instance.SelectOne = this.CardPos;
    else
      MGController.Instance.SelectTwo = this.CardPos;
    ++MGController.Instance.SelectAmt;
    if (MGController.Instance.SelectAmt != 2)
      return;
    MGController.Instance.CompareCards();
  }

  public IEnumerator ResetFlip()
  {
    yield return (object) new WaitForSeconds(0.5f);
    this.ResetCards();
  }

  public void ResetCards()
  {
    this.isSelected = false;
    this.isFlipped = false;
    this.anim.SetTrigger("Normal");
    for (int index = 0; index < MGController.Instance.cards.Length; ++index)
      MGController.Instance.cards[index].EnableButton();
  }

  public void DisableButton()
  {
    if (this.isSelected || this.isFlipped)
      return;
    this.canBePressed = false;
  }

  public void EnableButton()
  {
    if (this.isSelected || this.isFlipped)
      return;
    this.canBePressed = true;
  }
}
