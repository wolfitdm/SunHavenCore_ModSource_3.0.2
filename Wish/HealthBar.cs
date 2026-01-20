// Decompiled with JetBrains decompiler
// Type: Wish.HealthBar
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class HealthBar : MonoBehaviour
{
  [SerializeField]
  private Image healthBarFill;
  [SerializeField]
  private TextMeshProUGUI healthBarTMP;
  [SerializeField]
  private Image manaBarFill;
  [SerializeField]
  private TextMeshProUGUI manaBarTMP;
  private HealthBar.PreviousValues previousValues = new HealthBar.PreviousValues();

  private void LateUpdate()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    if (this.previousValues.health != (int) Player.Instance.Health || this.previousValues.maxHealth != (int) Player.Instance.MaxHealth)
    {
      this.healthBarTMP.text = $"{((int) Player.Instance.Health).ToString()}/{((int) Player.Instance.MaxHealth).ToString()}";
      this.previousValues.health = (int) Player.Instance.Health;
      this.previousValues.maxHealth = (int) Player.Instance.MaxHealth;
    }
    this.healthBarFill.fillAmount = Mathf.Clamp01(Mathf.Lerp(this.healthBarFill.fillAmount, Mathf.Clamp01(Player.Instance.HealthPercentage), Time.deltaTime * 4f));
    if (this.previousValues.mana != (int) Player.Instance.Mana || this.previousValues.MaxMana != (int) Player.Instance.MaxMana)
    {
      this.manaBarTMP.text = $"{((int) Player.Instance.Mana).ToString()}/{((int) Player.Instance.MaxMana).ToString()}";
      this.previousValues.mana = (int) Player.Instance.Mana;
      this.previousValues.MaxMana = (int) Player.Instance.MaxMana;
    }
    this.manaBarFill.fillAmount = Mathf.Clamp01(Mathf.Lerp(this.manaBarFill.fillAmount, Mathf.Clamp01(Player.Instance.ManaPercentage), Time.deltaTime * 4f));
  }

  private class PreviousValues
  {
    public int health = -1;
    public int maxHealth = -1;
    public int mana = -1;
    public int MaxMana = -1;
  }
}
