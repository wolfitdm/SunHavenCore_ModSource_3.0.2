// Decompiled with JetBrains decompiler
// Type: Wish.EncylopediaEnemyItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class EncylopediaEnemyItem : MonoBehaviour
{
  [SerializeField]
  private GameObject discoveredImage;
  [SerializeField]
  private Image enemyImage;
  [SerializeField]
  private Material disabledShader;
  [SerializeField]
  public NavigationElement navElement;
  [SerializeField]
  public Popup popup;

  public void Initalize(EnemyAI enemy, int killed, bool isDisabled)
  {
    this.enemyImage.sprite = EnemyManager.Instance.GetEnemyIcon(enemy);
    this.enemyImage.SetNativeSize();
    this.popup.text = enemy.enemyName;
    this.popup.description = $"{killed} Defeated";
    if (isDisabled)
    {
      this.discoveredImage.SetActive(false);
      if ((Object) this.disabledShader != (Object) null)
        this.enemyImage.material = this.disabledShader;
    }
    else
    {
      this.discoveredImage.SetActive(true);
      this.enemyImage.material = (Material) null;
    }
    if (!Settings.EnableCheats)
      this.popup.enabled = !isDisabled;
    else
      this.popup.enabled = true;
  }
}
