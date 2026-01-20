// Decompiled with JetBrains decompiler
// Type: Wish.RelationshipPanel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class RelationshipPanel : MonoBehaviour
{
  public Image npcImage;
  public TextMeshProUGUI npcNameTMP;
  public List<Image> hearts;
  public Image giftedImage;
  public Image keepsakeImage;
  public Image keepSakeCompleteImage;
  public Image magazineImage;
  public Popup magazineInfoText;
  public Sprite checkBoxOn;
  public Sprite checkBoxOff;
  public Image marriedImage;
  public Image marriedCompleteImage;
  public NavigationElement keepsakeNavElement;
  public NavigationElement marriedNavElement;
  public NavigationElement magazineNavElement;

  public void SetGifted(bool gifted)
  {
    this.giftedImage.sprite = gifted ? this.checkBoxOn : this.checkBoxOff;
  }

  public void SetGaveKeepsake(bool gaveKeepsake, Sprite keepsakeIcon)
  {
    this.keepsakeImage.sprite = keepsakeIcon;
    if (gaveKeepsake)
    {
      this.keepsakeImage.color = Color.white;
      this.keepSakeCompleteImage.enabled = true;
    }
    else
    {
      this.keepsakeImage.color = new Color(1f, 1f, 1f, 0.4f);
      this.keepSakeCompleteImage.enabled = false;
    }
  }

  public void SetMagazine(
    bool readMagazine,
    Sprite magazineIcon,
    string NPCname,
    string magazineInfo)
  {
    this.magazineImage.sprite = magazineIcon;
    this.magazineImage.SetNativeSize();
    if (readMagazine)
    {
      this.magazineImage.color = Color.white;
      this.magazineInfoText.text = Regex.Replace(ScriptLocalization.NPCLikes, "1111", NPCname);
      this.magazineInfoText.description = magazineInfo;
      this.magazineInfoText.enabled = true;
    }
    else
    {
      this.magazineImage.color = new Color(1f, 1f, 1f, 0.4f);
      this.magazineInfoText.enabled = false;
    }
  }
}
