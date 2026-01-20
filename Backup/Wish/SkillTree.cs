// Decompiled with JetBrains decompiler
// Type: Wish.SkillTree
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SkillTree : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI _levelTMP;
  [SerializeField]
  private TextMeshProUGUI _skillPointsTMP;
  [SerializeField]
  private TextMeshProUGUI _expTMP;
  [SerializeField]
  private Slider _expSlider;
  [SerializeField]
  private List<SkillTreeColumn> _skillTreeColumns;
  [SerializeField]
  private List<Popup> _popUps;
  [SerializeField]
  public Transform skillNodesParent;

  public void UpdateLevelText(int level)
  {
    this._levelTMP.text = $"{ScriptLocalization.Level} {level.ToString()}";
  }

  public void UpdateExperience(float percentEXP, string text)
  {
    this._expTMP.text = text;
    this._expSlider.value = percentEXP;
  }

  public void UpdateSkillPointText(int skillPoints)
  {
    this._skillPointsTMP.text = Mathf.Max(0, skillPoints).ToString() ?? "";
  }

  public void SetTier(ProfessionType profession, int pointsSpent)
  {
    for (int index = 0; index < this._skillTreeColumns.Count; ++index)
    {
      bool locked = index != 0 && pointsSpent < 5 * index;
      this._skillTreeColumns[index].SetLocked(locked);
      this._popUps[index].text = "Locked";
      this._popUps[index].description = $"Requires <color=#9EFF5D>{(5 * index).ToString()} points spent</color> in this skill tree to unlock this tier.";
    }
  }
}
