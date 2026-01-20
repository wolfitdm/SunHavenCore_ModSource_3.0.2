// Decompiled with JetBrains decompiler
// Type: Wish.SkillNode
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.Utilities;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SkillNode : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  ISelectHandler,
  IDeselectHandler,
  ISubmitHandler
{
  public NavigationElement navElement;
  [SerializeField]
  private TextMeshProUGUI _skillNodeNameTMP;
  public Image skillNodeImage;
  public bool active;
  public static UnityAction<int, int> onSetSkillNode;
  [SerializeField]
  private Image _skillImage;
  [SerializeField]
  private Image _skillBackground;
  [SerializeField]
  private TextMeshProUGUI _skillAmountTMP;
  [SerializeField]
  private List<Sprite> _activeBorders;
  [SerializeField]
  private Material activateMat;
  [SerializeField]
  private Material deactiveMat;
  private SkillNodeAsset skillNodeAsset;
  public Sprite[] skillNodeSprites;

  public string nodeTitle
  {
    get
    {
      return LocalizeText.TranslateText(this.skillNodeAsset.keyNodeTitle, this.skillNodeAsset.nodeTitle);
    }
  }

  public string nodeName => this.skillNodeAsset.nodeName;

  public string description
  {
    get
    {
      return LocalizeText.TranslateText(this.skillNodeAsset.keyDescription, this.skillNodeAsset.description);
    }
  }

  public int tier => this.skillNodeAsset.tier;

  public int nodePoints => this.skillNodeAsset.nodePoints;

  public bool multiplayer => this.skillNodeAsset.multiplayer;

  public List<Wish.SkillDescription> descriptionItems => this.skillNodeAsset.skillDescriptionsItems;

  public List<string> backupdescriptionItems => this.skillNodeAsset.backupdescriptionItems;

  public List<string> thirdDescriptionItems => this.skillNodeAsset.thirdDescriptionItems;

  public string singleDescriptionItem
  {
    get
    {
      return LocalizeText.TranslateText(this.skillNodeAsset.keySingleDescriptionItem, this.skillNodeAsset.singleDescriptionItem);
    }
  }

  public ProfessionType profession => this.skillNodeAsset.skillTree.profession;

  public int NodeAmount { get; private set; }

  private bool Available
  {
    get
    {
      return this.tier == 1 || Skills.NumberOfSkillPointsSpent(this.profession) >= 5 * (this.tier - 1);
    }
  }

  private string SkillDescription
  {
    get
    {
      if (this.descriptionItems == null || this.descriptionItems.Count <= 0)
        return $"<color=#EFEFEF>{this.description}</color>";
      string input1 = Regex.Replace(this.description, "{|}", "");
      for (int index = 0; index < this.descriptionItems.Count; ++index)
      {
        input1 = this.NodeAmount != index + 1 ? Regex.Replace(input1, "ITEM" + (index + 1).ToString(), $"<color=#F8F377>{LocalizeText.TranslateText(this.descriptionItems[index].keyText, this.descriptionItems[index].text)}</color>") : Regex.Replace(input1, "ITEM" + (index + 1).ToString(), $"<color=#3FFB45>{LocalizeText.TranslateText(this.descriptionItems[index].keyText, this.descriptionItems[index].text)}</color>");
        if (this.backupdescriptionItems.Count > index)
          input1 = this.NodeAmount != index + 1 ? Regex.Replace(input1, "ITEM" + ((index + 1 + this.nodePoints) % 10).ToString(), $"<color=#F8F377>{this.backupdescriptionItems[index]}</color>") : Regex.Replace(input1, "ITEM" + ((index + 1 + this.nodePoints) % 10).ToString(), $"<color=#3FFB45>{this.backupdescriptionItems[index]}</color>");
        char ch;
        if (this.thirdDescriptionItems.Count > index)
        {
          if (this.NodeAmount == index + 1)
          {
            string input2 = input1;
            ch = (char) (index + 65);
            string pattern = "ITEM" + ch.ToString();
            string replacement = $"<color=#3FFB45>{this.thirdDescriptionItems[index]}</color>";
            input1 = Regex.Replace(input2, pattern, replacement);
          }
          else
          {
            string input3 = input1;
            ch = (char) (index + 65);
            string pattern = "ITEM" + ch.ToString();
            string replacement = $"<color=#F8F377>{this.thirdDescriptionItems[index]}</color>";
            input1 = Regex.Replace(input3, pattern, replacement);
          }
        }
      }
      string input4 = this.NodeAmount < 1 ? Regex.Replace(input1, "UNLOCK", $"<color=#F8F377>{this.singleDescriptionItem}</color>") : Regex.Replace(input1, "UNLOCK", $"<color=#3FFB45>{this.singleDescriptionItem}</color>");
      if (this.nodeName == "Combat6b")
        return MouseVisualManager.UsingController ? $"<color=#EFEFEF>{Regex.Replace(input4, "KEYBIND", JoystickGlyphs.GetControllerGlyph("Use2"))}</color>" : $"<color=#EFEFEF>{Regex.Replace(input4, "KEYBIND", "Right-Clicking")}</color>";
      if (!(this.nodeName == "Combat6c"))
        return $"<color=#EFEFEF>{input4}</color>";
      return MouseVisualManager.UsingController ? $"<color=#EFEFEF>{Regex.Replace(input4, "KEYBIND", JoystickGlyphs.GetControllerGlyph("Use2"))}</color>" : $"<color=#EFEFEF>{Regex.Replace(input4, "KEYBIND", "Right-Clicking")}</color>";
    }
  }

  private string SkillTitle
  {
    get
    {
      return !this.nodeTitle.IsNullOrWhitespace() ? this.nodeTitle + this.SkillNodeAmountText : this.nodeName;
    }
  }

  private string SkillNodeAmountText
  {
    get
    {
      if (this.nodePoints <= 1)
        return "";
      return $"\n<size=105%><i>{(this.NodeAmount > 0 ? "<color=#F8FFA5>" : "<color=#FF8484>")}({ScriptLocalization.Rank} {this.NodeAmount.ToString()}/{this.nodePoints.ToString()})</color></line-height></i>";
    }
  }

  private string SkillNodeAmountTextNoParenthesis(bool active)
  {
    int num = this.NodeAmount;
    string str1 = num.ToString();
    num = this.nodePoints;
    string str2 = num.ToString();
    return $"{str1}/{str2}";
  }

  public void SetSkillNodeAsset(SkillNodeAsset skillNodeAsset)
  {
    this.skillNodeAsset = skillNodeAsset;
    this._skillImage.sprite = skillNodeAsset.icon;
    if (!((Object) this.skillNodeImage != (Object) null))
      return;
    int profession = (int) this.profession;
    if (profession < 0 || profession >= this.skillNodeSprites.Length)
      return;
    this.skillNodeImage.sprite = this.skillNodeSprites[profession];
  }

  public void SetActive(bool active, bool sendEvent = false, int nodeAmount = 1)
  {
    this.active = active;
    if (active)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter($"{this.profession.ToString()}tier{this.tier.ToString()}", 1);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SpentSkillpoint", true);
      bool flag = this.NodeAmount >= this.nodePoints;
      this._skillAmountTMP.color = flag ? new Color(0.6431373f, 1f, 0.5803922f, 1f) : new Color(1f, 1f, 1f, 1f);
      this._skillAmountTMP.text = this.SkillNodeAmountTextNoParenthesis(active);
      this._skillBackground.sprite = flag ? this._activeBorders[3] : this._activeBorders[this.NodeAmount];
      this._skillImage.material = this.activateMat;
    }
    else
    {
      this._skillAmountTMP.text = "";
      this._skillAmountTMP.color = new Color(0.9254902f, 0.831372559f, 0.8f, 1f);
      this._skillBackground.sprite = this._activeBorders[0];
      this._skillImage.material = this.deactiveMat;
    }
    this._skillBackground.SetNativeSize();
    int num = nodeAmount - this.NodeAmount;
    this.NodeAmount = nodeAmount;
    if (!sendEvent || !this.multiplayer)
      return;
    UnityAction<int, int> onSetSkillNode = SkillNode.onSetSkillNode;
    if (onSetSkillNode == null)
      return;
    onSetSkillNode(this.nodeName.GetStableHashCode(), num);
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
    this.UpdateToolTip();
  }

  public void DeactivateNode(bool playSound = true)
  {
    this.SetActive(false, true, 0);
    if (playSound)
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.assignSkillPointSound);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[this.profession].SetNode(this.nodeName, this.active);
    if (this.active)
    {
      GameSave instance1 = SingletonBehaviour<GameSave>.Instance;
      ProfessionType profession = this.profession;
      string progressID1 = $"{profession.ToString()}tier{this.tier.ToString()}";
      GameSave instance2 = SingletonBehaviour<GameSave>.Instance;
      profession = this.profession;
      string progressID2 = $"{profession.ToString()}tier{this.tier.ToString()}";
      int num = instance2.GetProgressIntCharacter(progressID2) + 1;
      instance1.SetProgressIntCharacter(progressID1, num);
    }
    else
    {
      GameSave instance3 = SingletonBehaviour<GameSave>.Instance;
      ProfessionType profession = this.profession;
      string progressID3 = $"{profession.ToString()}tier{this.tier.ToString()}";
      GameSave instance4 = SingletonBehaviour<GameSave>.Instance;
      profession = this.profession;
      string progressID4 = $"{profession.ToString()}tier{this.tier.ToString()}";
      int num = instance4.GetProgressIntCharacter(progressID4) - 1;
      instance3.SetProgressIntCharacter(progressID3, num);
    }
  }

  private void UpdateToolTip()
  {
    if (!(bool) (Object) Tooltip.Instance)
      return;
    Tooltip.Instance.EnableTooltip((Object) this);
    if (this.multiplayer && GameManager.Multiplayer)
    {
      int b = 0;
      foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in NetworkLobbyManager.Instance.GamePlayers)
      {
        int num;
        if (!((Object) gamePlayer.Value.player == (Object) Player.Instance) && gamePlayer.Value.multiplayerNodes.TryGetValue(this.nodeName.GetStableHashCode(), out num) && num > 0)
          b += num;
      }
      int num1 = Mathf.Min(this.nodePoints, b);
      string str = "\n (Multiplayer Global Skill)";
      if (num1 > 0)
        str = $"{str}\n (Someone else already has {num1.ToString()} point(s) in this skill)";
      Tooltip.Instance.SetText(this.SkillTitle, this.SkillDescription + str);
    }
    else
      Tooltip.Instance.SetText(this.SkillTitle, this.SkillDescription);
  }

  private void OnDisable() => Tooltip.Instance?.DisableTooltip((Object) this);

  private void UpdateName() => this.name = this.nodeName + "_node";

  public void OnSelect(BaseEventData eventData) => this.UpdateToolTip();

  public void OnDeselect(BaseEventData eventData)
  {
    Tooltip.Instance?.DisableTooltip((Object) this);
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (Skills.AvailableSkillPoint(this.profession) && this.Available && this.NodeAmount < this.nodePoints)
    {
      this.SetActive(true, true, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[this.profession].GetNodeAmount(this.nodeName, this.nodePoints, false) + 1);
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.assignSkillPointSound);
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[this.profession].SetNode(this.nodeName, this.NodeAmount);
      if (this.active)
      {
        GameSave instance1 = SingletonBehaviour<GameSave>.Instance;
        string str1 = this.profession.ToString();
        int tier = this.tier;
        string str2 = tier.ToString();
        string progressID1 = $"{str1}tier{str2}";
        GameSave instance2 = SingletonBehaviour<GameSave>.Instance;
        string str3 = this.profession.ToString();
        tier = this.tier;
        string str4 = tier.ToString();
        string progressID2 = $"{str3}tier{str4}";
        int num = instance2.GetProgressIntCharacter(progressID2) + 1;
        instance1.SetProgressIntCharacter(progressID1, num);
        if (this.profession == ProfessionType.Farming && GameSave.Farming.GetNodeAmount("Farming2b") == 1)
          Debug.Log((object) "farming 2b selected ");
      }
      else
      {
        GameSave instance3 = SingletonBehaviour<GameSave>.Instance;
        string str5 = this.profession.ToString();
        int tier = this.tier;
        string str6 = tier.ToString();
        string progressID3 = $"{str5}tier{str6}";
        GameSave instance4 = SingletonBehaviour<GameSave>.Instance;
        string str7 = this.profession.ToString();
        tier = this.tier;
        string str8 = tier.ToString();
        string progressID4 = $"{str7}tier{str8}";
        int num = instance4.GetProgressIntCharacter(progressID4) - 1;
        instance3.SetProgressIntCharacter(progressID3, num);
      }
    }
    this.UpdateToolTip();
  }
}
