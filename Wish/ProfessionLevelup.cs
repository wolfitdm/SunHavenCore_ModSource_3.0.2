// Decompiled with JetBrains decompiler
// Type: Wish.ProfessionLevelup
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ProfessionLevelup : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI levelUpTMP;
  [SerializeField]
  private CanvasGroup canvasGroup;
  private Tween fadeTween;

  private void OnEnable()
  {
    CharacterData.onLevelUp += new UnityAction<ProfessionType, int>(this.OnLevelUp);
    this.levelUpTMP.gameObject.SetActive(false);
  }

  private void OnDisable()
  {
    CharacterData.onLevelUp -= new UnityAction<ProfessionType, int>(this.OnLevelUp);
  }

  private void OnLevelUp(ProfessionType profession, int level)
  {
    this.levelUpTMP.gameObject.SetActive(true);
    this.levelUpTMP.text = ScriptLocalization.ProfessionLevelUp.Replace("1111", level.ToString()).Replace("2222", Utilities.TranslateProfession(profession.ToString()));
    this.levelUpTMP.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
    this.levelUpTMP.GetComponent<RectTransform>().DOScale(1f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InBack);
    this.canvasGroup.alpha = 1f;
    Tween fadeTween = this.fadeTween;
    if (fadeTween != null)
      fadeTween.Kill();
    this.fadeTween = (Tween) this.canvasGroup.DOFade(0.0f, 2f).SetDelay<TweenerCore<float, float, FloatOptions>>(4f);
  }
}
