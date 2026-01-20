// Decompiled with JetBrains decompiler
// Type: OptionsMenu
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class OptionsMenu : MonoBehaviour
{
  [SerializeField]
  private MainMenuController mainMenuController;
  [SerializeField]
  private UnityEngine.UI.Button backButton;

  private void Start()
  {
    this.backButton.onClick.AddListener(new UnityAction(this.mainMenuController.HomeMenu));
  }

  public void FromCC()
  {
    this.backButton.onClick.RemoveAllListeners();
    this.backButton.onClick.AddListener(new UnityAction(this.mainMenuController.NewCharacterMenu));
  }

  public void LeavingCC()
  {
    this.backButton.onClick.RemoveAllListeners();
    this.backButton.onClick.AddListener(new UnityAction(this.mainMenuController.HomeMenu));
  }
}
