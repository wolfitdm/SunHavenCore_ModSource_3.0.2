// Decompiled with JetBrains decompiler
// Type: Wish.UIKeybindHelp
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class UIKeybindHelp : MonoBehaviour
{
  public string keyboardText;
  public string xboxText;
  public string xboxYText;
  public string switchText;
  public string switchYText;
  public TextMeshProUGUI keybindText;
  private static readonly HashSet<int> WallpaperAndFloorTileIDs = new HashSet<int>()
  {
    13013,
    13025,
    4256,
    4257,
    4258,
    4306,
    4307,
    4308,
    4280,
    4281,
    4282,
    4283,
    4284,
    4285,
    4373,
    4374,
    4375,
    4332,
    4333,
    4334,
    4346,
    4347,
    4348,
    4349,
    4350,
    4351,
    4352,
    3623,
    3624,
    4621,
    9600,
    9601,
    9602,
    9603,
    9604,
    9605,
    9606,
    9607,
    9608,
    9609,
    9610,
    9611,
    9612,
    9613,
    9614,
    9615,
    9616,
    9617,
    9618,
    9619,
    9620,
    9621,
    9622,
    9623,
    9624,
    9625,
    9626,
    9627,
    9628,
    9629,
    9630,
    9631,
    9632,
    9633,
    9634,
    9635,
    9636,
    9637,
    9638,
    9639,
    9640,
    9641,
    9642,
    9643,
    9644,
    9645,
    9646,
    9647,
    9648,
    9700,
    9701,
    9702,
    9703,
    9704,
    9705,
    9706,
    9707,
    9708,
    9709,
    9710,
    9711,
    9712,
    9713,
    9714,
    9715,
    9716,
    9717,
    9718,
    9719,
    9720,
    9721,
    9722,
    9723,
    9724,
    9725,
    9726,
    9727,
    9728,
    9729,
    9730,
    9731,
    9732,
    9733,
    9734,
    9735,
    9736,
    9737,
    9738,
    9739,
    9740,
    9741,
    9742,
    9743,
    9744,
    9745,
    9746,
    9747,
    9748,
    9749,
    9750,
    9751,
    13014,
    13024
  };

  private void OnEnable()
  {
    this.SetKeybindText();
    JoystickGlyphs.OnChangedControllerType += new Action(this.SetKeybindText);
    this.StartCoroutine(this.SubscribeToPlayerEvents());
  }

  private void OnDisable()
  {
    JoystickGlyphs.OnChangedControllerType -= new Action(this.SetKeybindText);
    if (!((UnityEngine.Object) Player.Instance != (UnityEngine.Object) null) || !((UnityEngine.Object) Player.Instance.PlayerInventory != (UnityEngine.Object) null))
      return;
    Player.Instance.PlayerInventory.playerUpdatedUseItem -= new UnityAction<int>(this.OnActionBarSlotChanged);
  }

  private IEnumerator SubscribeToPlayerEvents()
  {
    UIKeybindHelp uiKeybindHelp = this;
    while ((UnityEngine.Object) Player.Instance == (UnityEngine.Object) null || (UnityEngine.Object) Player.Instance.PlayerInventory == (UnityEngine.Object) null)
      yield return (object) null;
    Player.Instance.PlayerInventory.playerUpdatedUseItem += new UnityAction<int>(uiKeybindHelp.OnActionBarSlotChanged);
  }

  private void OnActionBarSlotChanged(int itemID) => this.SetKeybindText();

  public void SetKeybindText()
  {
    if ((UnityEngine.Object) this.keybindText == (UnityEngine.Object) null)
      return;
    int currentSlot = PlayerInventory.CurrentSlot;
    int num = 0;
    if ((UnityEngine.Object) Player.Instance != (UnityEngine.Object) null && (UnityEngine.Object) Player.Instance.PlayerInventory != (UnityEngine.Object) null && currentSlot >= 0 && currentSlot < Player.Instance.PlayerInventory.Items.Count)
      num = Player.Instance.PlayerInventory.Items[currentSlot].item.ID();
    bool flag = UIKeybindHelp.WallpaperAndFloorTileIDs.Contains(num);
    switch (JoystickGlyphs.ControllerType)
    {
      case SunHavenControllerType.Keyboard:
        this.SetText(this.keyboardText);
        break;
      case SunHavenControllerType.Xbox:
        if (flag)
        {
          this.SetText(this.xboxYText);
          break;
        }
        this.SetText(this.xboxText);
        break;
      case SunHavenControllerType.Switch:
        if (flag)
        {
          this.SetText(this.switchYText);
          break;
        }
        this.SetText(this.switchText);
        break;
    }
  }

  public void SetText(string value)
  {
    if (!value.IsNullOrWhitespace())
    {
      this.keybindText.gameObject.SetActive(true);
      this.keybindText.text = value;
    }
    else
      this.keybindText.gameObject.SetActive(false);
  }
}
