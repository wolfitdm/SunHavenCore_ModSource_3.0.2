// Decompiled with JetBrains decompiler
// Type: MineLevelUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class MineLevelUI : MonoBehaviour
{
  [SerializeField]
  private Image keyIcon;
  [SerializeField]
  private TMP_Text floorLevel;
  [SerializeField]
  private Material disabledShader;
  [SerializeField]
  private Image lockIcon;
  [SerializeField]
  private Sprite normalFloor;
  [SerializeField]
  private Sprite closedChest;
  [SerializeField]
  private Sprite openChest;
  [SerializeField]
  private Sprite oreMuncherIcon;
  [SerializeField]
  private Sprite hedgehogIcon;
  [SerializeField]
  private GameObject threeKeys;
  private bool displayRoomSize;

  public void Initialize(
    bool isUnlocked,
    int roomNumber,
    Sprite key,
    bool isAward = false,
    string floorSize = "")
  {
    this.keyIcon.sprite = key;
    this.floorLevel.gameObject.SetActive(false);
    this.threeKeys.gameObject.SetActive(false);
    if (floorSize != "")
      this.displayRoomSize = true;
    if (isAward)
    {
      this.keyIcon.gameObject.SetActive(false);
      if (roomNumber == 20)
      {
        this.keyIcon.gameObject.SetActive(true);
        this.keyIcon.sprite = this.oreMuncherIcon;
      }
      if (roomNumber == 40)
      {
        this.keyIcon.gameObject.SetActive(true);
        this.keyIcon.sprite = this.oreMuncherIcon;
      }
      if (roomNumber == 50)
      {
        this.keyIcon.gameObject.SetActive(true);
        this.keyIcon.sprite = this.hedgehogIcon;
      }
      if (isUnlocked)
      {
        this.floorLevel.text = "T" + (roomNumber / 10).ToString();
        this.GetComponent<Image>().sprite = this.openChest;
      }
      else
      {
        this.floorLevel.text = "T" + (roomNumber / 10).ToString();
        this.GetComponent<Image>().sprite = this.closedChest;
      }
    }
    else
    {
      if (isUnlocked)
      {
        this.lockIcon.gameObject.SetActive(false);
        this.floorLevel.text = !this.displayRoomSize ? roomNumber.ToString() : floorSize[0].ToString();
        this.floorLevel.gameObject.SetActive(true);
      }
      else
        this.lockIcon.gameObject.SetActive(true);
      this.keyIcon.gameObject.SetActive(true);
      this.GetComponent<Image>().sprite = this.normalFloor;
    }
    this.displayRoomSize = false;
  }

  private void EnableThreeKeys(Sprite key)
  {
    this.threeKeys.SetActive(true);
    foreach (Component component in this.threeKeys.transform)
      component.GetComponent<Image>().sprite = key;
  }

  public void Initialize(bool isUnlocked, int roomNumber)
  {
    this.keyIcon.enabled = false;
    this.floorLevel.text = "T" + (roomNumber / 10).ToString();
    if (!isUnlocked)
      this.GetComponent<Image>().sprite = this.closedChest;
    else
      this.GetComponent<Image>().sprite = this.openChest;
  }
}
