// Decompiled with JetBrains decompiler
// Type: Wish.Skills
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Skills : MonoBehaviour
{
  public static Dictionary<ProfessionType, int> skillPointsUsed = new Dictionary<ProfessionType, int>();
  public static Dictionary<ProfessionType, int> numActiveNodes = new Dictionary<ProfessionType, int>();
  [SerializeField]
  private SkillNode skillNodePrefab;
  [SerializeField]
  private SkillTree _combatPanel;
  [SerializeField]
  private SkillTree _farmingPanel;
  [SerializeField]
  private SkillTree _miningPanel;
  [SerializeField]
  private SkillTree _artisanryPanel;
  [SerializeField]
  private SkillTree _fishingPanel;
  [SerializeField]
  private SkillTreeAsset combatSkillTreeAsset;
  [SerializeField]
  private SkillTreeAsset farmingSkillTreeAsset;
  [SerializeField]
  private SkillTreeAsset miningSkillTreeAsset;
  [SerializeField]
  private SkillTreeAsset explorationSkillTreeAsset;
  [SerializeField]
  private SkillTreeAsset fishingSkillTreeAsset;
  [SerializeField]
  private Image combatSkillPointAvailable;
  [SerializeField]
  private Image farmingSkillPointAvailable;
  [SerializeField]
  private Image explorationSkillPointAvailable;
  [SerializeField]
  private Image miningSkillPointAvailable;
  [SerializeField]
  private Image fishingSkillPointAvailable;
  public Sprite[] enabledButtonSprites;
  public Sprite[] enabledIconSprites;
  public Sprite[] disabledButtonSprites;
  public Sprite[] disabledIconSprites;
  public Image[] buttonImages;
  public Image[] iconImages;
  public TextMeshProUGUI[] buttonTMPs;
  [SerializeField]
  private List<NavigationElement> skillButtons;
  [SerializeField]
  private GameObject skillsPanel;
  public Dictionary<ProfessionType, SkillNode[]> _professionNodeDictionary = new Dictionary<ProfessionType, SkillNode[]>();
  private bool updatedOnce;
  private static readonly Color disabledColor = new Color(0.7176471f, 0.7176471f, 0.7176471f, 1f);

  private void OnEnable()
  {
    CharacterData.onLevelUp += new UnityAction<ProfessionType, int>(this.SendSkillPointNotification);
    CharacterData.onLevelUp += new UnityAction<ProfessionType, int>(Skills.SetLevelProgress);
  }

  private void OnDisable()
  {
    CharacterData.onLevelUp -= new UnityAction<ProfessionType, int>(this.SendSkillPointNotification);
    CharacterData.onLevelUp -= new UnityAction<ProfessionType, int>(Skills.SetLevelProgress);
  }

  private void Awake()
  {
    this.SetupProfessions();
    this.UpdateProfessions();
    this.EnablePanel(this._artisanryPanel.transform);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ResetSkillTree"))
    {
      foreach (ProfessionType professionType in (ProfessionType[]) Enum.GetValues(typeof (ProfessionType)))
      {
        foreach (SkillNode skillNode in this._professionNodeDictionary[professionType])
          skillNode?.DeactivateNode(false);
        Skills.SetLevelProgress(professionType, GameSave.CurrentCharacter.professions[professionType].level);
        GameSave.CurrentCharacter.professions[professionType].nodes = new Dictionary<int, int>();
      }
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ResetSkillTree", true);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ResetFarmingSkillTree"))
      return;
    foreach (SkillNode skillNode in this._professionNodeDictionary[ProfessionType.Farming])
      skillNode?.DeactivateNode(false);
    Skills.SetLevelProgress(ProfessionType.Farming, GameSave.CurrentCharacter.professions[ProfessionType.Farming].level);
    GameSave.CurrentCharacter.professions[ProfessionType.Farming].nodes = new Dictionary<int, int>();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ResetFarmingSkillTree", true);
  }

  private void LateUpdate()
  {
    if (this.updatedOnce && !this.skillsPanel.activeInHierarchy)
      return;
    this.UpdateProfessions();
    this.updatedOnce = true;
  }

  private void UpdateProfessions()
  {
    this.UpdateProfession(ProfessionType.Combat, this._combatPanel, this.combatSkillPointAvailable, this.combatSkillTreeAsset);
    this.UpdateProfession(ProfessionType.Farming, this._farmingPanel, this.farmingSkillPointAvailable, this.farmingSkillTreeAsset);
    this.UpdateProfession(ProfessionType.Mining, this._miningPanel, this.miningSkillPointAvailable, this.miningSkillTreeAsset);
    this.UpdateProfession(ProfessionType.Exploration, this._artisanryPanel, this.explorationSkillPointAvailable, this.explorationSkillTreeAsset);
    this.UpdateProfession(ProfessionType.Fishing, this._fishingPanel, this.fishingSkillPointAvailable, this.fishingSkillTreeAsset);
    foreach (ProfessionType profession in (ProfessionType[]) Enum.GetValues(typeof (ProfessionType)))
    {
      if (Skills.AvailableSkillPoint(profession))
      {
        string controllerGlyph = JoystickGlyphs.GetControllerGlyph(nameof (Skills));
        string text;
        if (!controllerGlyph.Equals(""))
          text = $"{ScriptLocalization.ToolTips_UnspentSkillPoints_Text02} {controllerGlyph} {ScriptLocalization.ToolTips_UnspentSkillPoints_Text03}";
        else
          text = ScriptLocalization.ToolTips_UnspentSkillPoints_Text01;
        SingletonBehaviour<HelpNotification>.Instance.SendNotification(text, 10);
        if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SkillTree"))
          return;
        SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_SkillTree_Title, controllerGlyph.Equals("") ? ScriptLocalization.Tooltips_Inventory_05 : $"{ScriptLocalization.Tooltips_Inventory_03} <style=\"KeyPress\">'K'</style> {ScriptLocalization.Tooltips_SkillTree_Text}", new List<(Transform, Vector3, Direction)>(), 20, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SkillTree", true)));
        return;
      }
    }
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(10);
  }

  private void SetupProfessions()
  {
    this.SetupProfession(ProfessionType.Combat, this._combatPanel, this.combatSkillTreeAsset);
    this.SetupProfession(ProfessionType.Farming, this._farmingPanel, this.farmingSkillTreeAsset);
    this.SetupProfession(ProfessionType.Mining, this._miningPanel, this.miningSkillTreeAsset);
    this.SetupProfession(ProfessionType.Exploration, this._artisanryPanel, this.explorationSkillTreeAsset);
    this.SetupProfession(ProfessionType.Fishing, this._fishingPanel, this.fishingSkillTreeAsset);
  }

  private void SetupProfession(
    ProfessionType profession,
    SkillTree panel,
    SkillTreeAsset skillTreeAsset)
  {
    this._professionNodeDictionary[profession] = new SkillNode[40];
    for (int index1 = 0; index1 < 10; ++index1)
    {
      for (int index2 = 0; index2 < skillTreeAsset.numRows; ++index2)
      {
        this._professionNodeDictionary[profession][index1 * 4 + index2] = UnityEngine.Object.Instantiate<SkillNode>(this.skillNodePrefab, panel.skillNodesParent);
        this._professionNodeDictionary[profession][index1 * 4 + index2].SetSkillNodeAsset(skillTreeAsset.skillNodes[index1, index2]);
      }
    }
  }

  private void UpdateProfession(
    ProfessionType profession,
    SkillTree panel,
    Image availableSkillPointImage,
    SkillTreeAsset skillTreeAsset)
  {
    Skills.skillPointsUsed[profession] = 0;
    Skills.numActiveNodes[profession] = 0;
    foreach (SkillNode skillNode in this._professionNodeDictionary[profession])
    {
      if (!((UnityEngine.Object) skillNode == (UnityEngine.Object) null))
      {
        if (skillNode.enabled)
          Skills.numActiveNodes[profession] += skillNode.nodePoints;
        if (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions.ContainsKey(profession))
          SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession] = new Profession();
        try
        {
          if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].Nodes.ContainsKey(skillNode.nodeName.GetStableHashCode()))
          {
            skillNode.SetActive(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].GetNode(skillNode.nodeName, false), nodeAmount: SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].GetNodeAmount(skillNode.nodeName, checkMultiplayer: false));
          }
          else
          {
            SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].Nodes.Add(skillNode.nodeName.GetStableHashCode(), 0);
            skillNode.SetActive(false);
          }
        }
        catch (Exception ex)
        {
          SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].nodes = new Dictionary<int, int>();
        }
        if (skillNode.active)
          Skills.skillPointsUsed[profession] += skillNode.NodeAmount;
      }
    }
    int level = Skills.skillPointsUsed[profession] - SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(profession.ToString() + "SkillPoints") + 1;
    if (level > SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].level)
    {
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].level = level;
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].experience = Profession.GetExpFromLevel(level);
    }
    panel.UpdateLevelText(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].level);
    string expString;
    float levelPercentFromExp = Profession.GetLevelPercentFromExp(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].experience, out expString);
    panel.UpdateExperience(levelPercentFromExp, expString);
    int skillPoints = Mathf.Min(Skills.numActiveNodes[profession] + 1, Skills.NumberOfSkillPoints(profession)) - Skills.skillPointsUsed[profession] - 1;
    panel.UpdateSkillPointText(skillPoints);
    availableSkillPointImage.enabled = skillPoints > 0;
    panel.SetTier(profession, Skills.skillPointsUsed[profession]);
  }

  public void EnablePanel(Transform panel)
  {
    this.buttonImages[0].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._artisanryPanel.transform ? this.enabledButtonSprites[0] : this.disabledButtonSprites[0];
    this.buttonImages[1].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._farmingPanel.transform ? this.enabledButtonSprites[1] : this.disabledButtonSprites[1];
    this.buttonImages[2].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._miningPanel.transform ? this.enabledButtonSprites[2] : this.disabledButtonSprites[2];
    this.buttonImages[3].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._combatPanel.transform ? this.enabledButtonSprites[3] : this.disabledButtonSprites[3];
    this.buttonImages[4].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._fishingPanel.transform ? this.enabledButtonSprites[4] : this.disabledButtonSprites[4];
    this.iconImages[0].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._artisanryPanel.transform ? this.enabledIconSprites[0] : this.disabledIconSprites[0];
    this.iconImages[1].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._farmingPanel.transform ? this.enabledIconSprites[1] : this.disabledIconSprites[1];
    this.iconImages[2].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._miningPanel.transform ? this.enabledIconSprites[2] : this.disabledIconSprites[2];
    this.iconImages[3].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._combatPanel.transform ? this.enabledIconSprites[3] : this.disabledIconSprites[3];
    this.iconImages[4].sprite = (UnityEngine.Object) panel == (UnityEngine.Object) this._fishingPanel.transform ? this.enabledIconSprites[4] : this.disabledIconSprites[4];
    this.buttonTMPs[0].color = (UnityEngine.Object) panel == (UnityEngine.Object) this._artisanryPanel.transform ? Color.white : Skills.disabledColor;
    this.buttonTMPs[1].color = (UnityEngine.Object) panel == (UnityEngine.Object) this._farmingPanel.transform ? Color.white : Skills.disabledColor;
    this.buttonTMPs[2].color = (UnityEngine.Object) panel == (UnityEngine.Object) this._miningPanel.transform ? Color.white : Skills.disabledColor;
    this.buttonTMPs[3].color = (UnityEngine.Object) panel == (UnityEngine.Object) this._combatPanel.transform ? Color.white : Skills.disabledColor;
    this.buttonTMPs[4].color = (UnityEngine.Object) panel == (UnityEngine.Object) this._fishingPanel.transform ? Color.white : Skills.disabledColor;
    this._combatPanel.gameObject.SetActive((UnityEngine.Object) this._combatPanel.transform == (UnityEngine.Object) panel);
    this._farmingPanel.gameObject.SetActive((UnityEngine.Object) this._farmingPanel.transform == (UnityEngine.Object) panel);
    this._miningPanel.gameObject.SetActive((UnityEngine.Object) this._miningPanel.transform == (UnityEngine.Object) panel);
    this._artisanryPanel.gameObject.SetActive((UnityEngine.Object) this._artisanryPanel.transform == (UnityEngine.Object) panel);
    this._fishingPanel.gameObject.SetActive((UnityEngine.Object) this._fishingPanel.transform == (UnityEngine.Object) panel);
  }

  public void EnablePanelWithAvailableSkillPoint()
  {
    foreach (ProfessionType profession in (ProfessionType[]) Enum.GetValues(typeof (ProfessionType)))
    {
      if (Skills.AvailableSkillPoint(profession))
      {
        switch (profession)
        {
          case ProfessionType.Combat:
            this.EnablePanel(this._combatPanel.transform);
            return;
          case ProfessionType.Farming:
            this.EnablePanel(this._farmingPanel.transform);
            return;
          case ProfessionType.Fishing:
            this.EnablePanel(this._fishingPanel.transform);
            return;
          case ProfessionType.Mining:
            this.EnablePanel(this._miningPanel.transform);
            return;
          case ProfessionType.Exploration:
            this.EnablePanel(this._artisanryPanel.transform);
            return;
          default:
            continue;
        }
      }
    }
  }

  public static bool AvailableSkillPoint(ProfessionType profession)
  {
    int num;
    return Mathf.Min(1 + (Skills.numActiveNodes.TryGetValue(profession, out num) ? num : 0), Skills.NumberOfSkillPoints(profession)) - Skills.skillPointsUsed[profession] - 1 >= 1;
  }

  public static int NumberOfSkillPoints(ProfessionType profession)
  {
    return SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[profession].level + SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(profession.ToString() + "SkillPoints");
  }

  public static int NumberOfSkillPointsSpent(ProfessionType profession)
  {
    return Skills.skillPointsUsed[profession];
  }

  private void SendSkillPointNotification(ProfessionType profession, int level)
  {
    this.updatedOnce = false;
  }

  public static bool UnlockedAllSkills(ProfessionType profession)
  {
    int num;
    return (Skills.numActiveNodes.TryGetValue(profession, out num) ? num : 0) <= Skills.skillPointsUsed[profession];
  }

  public static void SetLevelProgress(ProfessionType profession, int level)
  {
    for (int index = 1; index <= level; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter($"{profession.ToString()}Level{index.ToString()}", true);
    for (int index = level + 1; index <= 70; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter($"{profession.ToString()}Level{index.ToString()}", false);
  }
}
