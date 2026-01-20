// Decompiled with JetBrains decompiler
// Type: Wish.ProfessionEXPBars
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ProfessionEXPBars : MonoBehaviour
{
  [SerializeField]
  private List<ProfessionBarInfo> professionEXPBars;
  private Dictionary<ProfessionType, ProfessionBarInfo> professionEXPBarDictionary = new Dictionary<ProfessionType, ProfessionBarInfo>();

  private void OnEnable()
  {
    CharacterData.onAddEXP += new UnityAction<ProfessionType, float>(this.OnAddExp);
    for (int index = 0; index < this.professionEXPBars.Count; ++index)
    {
      ProfessionBarInfo professionExpBar = this.professionEXPBars[index];
      this.professionEXPBarDictionary[(ProfessionType) index] = professionExpBar;
      this.professionEXPBarDictionary[(ProfessionType) index].slider.value = Profession.GetLevelPercentFromExp(0.0f, out string _);
      this.professionEXPBarDictionary[(ProfessionType) index].slider.gameObject.SetActive(false);
      this.professionEXPBarDictionary[(ProfessionType) index].levelTMP.text = "Lv." + 1.ToString();
    }
  }

  private void OnDisable()
  {
    CharacterData.onAddEXP -= new UnityAction<ProfessionType, float>(this.OnAddExp);
  }

  private void OnAddExp(ProfessionType profession, float exp)
  {
    ProfessionBarInfo bar = this.professionEXPBarDictionary[profession];
    string expString;
    float percent = Profession.GetLevelPercentFromExp(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].experience, out expString);
    if (!bar.slider.gameObject.activeInHierarchy)
      bar.slider.value = percent;
    bar.slider.gameObject.SetActive(true);
    bar.slider.DOKill();
    if ((double) percent < (double) bar.slider.value)
      bar.slider.DOValue(1f, 0.5f).OnComplete<TweenerCore<float, float, FloatOptions>>((TweenCallback) (() =>
      {
        bar.slider.value = 0.0f;
        bar.slider.DOValue(percent, 0.5f);
      }));
    else
      bar.slider.DOValue(percent, 1f);
    Tween fadeTween = bar.fadeTween;
    if (fadeTween != null)
      fadeTween.Kill();
    bar.fadeTween = DOVirtual.DelayedCall(30f, (TweenCallback) (() => bar.slider.gameObject.SetActive(false)));
    bar.levelTMP.text = "Lv." + SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].level.ToString();
    bar.currentEXPTMP.text = expString;
    bar.AddEXP(exp);
  }
}
