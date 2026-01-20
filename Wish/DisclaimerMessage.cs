// Decompiled with JetBrains decompiler
// Type: Wish.DisclaimerMessage
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class DisclaimerMessage : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
  [SerializeField]
  private Transform transformToEnable;
  [SerializeField]
  private Toggle agreeToggle;
  private const string AGREED_TO_DISCLAIMER_KEY = "AGREED_TO_DISCLAIMER";

  private void Start()
  {
    if (PlayerPrefs.GetInt("AGREED_TO_DISCLAIMER", 0) != 1)
      return;
    this.enabled = false;
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    this.transformToEnable.gameObject.SetActive(true);
  }

  public void HandleContinueClick()
  {
    if (this.agreeToggle.isOn)
    {
      PlayerPrefs.SetInt("AGREED_TO_DISCLAIMER", 1);
      PlayerPrefs.Save();
      this.enabled = false;
    }
    else
      Debug.LogWarning((object) "User must agree to the disclaimer before proceeding.");
    this.transformToEnable.gameObject.SetActive(false);
  }
}
