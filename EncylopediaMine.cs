// Decompiled with JetBrains decompiler
// Type: EncylopediaMine
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;
using Wish;

#nullable disable
public class EncylopediaMine : MonoBehaviour
{
  public MineLevelUI[] sunhavenMineUIs;
  public MineLevelUI[] gloriteMineUIs;
  public MineLevelUI[] nelvariMineUIs;
  public MineLevelUI[] withergateMineUIs;
  public Sprite[] keyIcons;
  public Sprite[] ticketIcons;
  private Sprite selectedSprite;
  [SerializeField]
  private TMP_Text gloriteMineText;
  public MineLevelUI awardMineUI;

  public int LatestUnlockedMine { get; private set; }

  public int LatestUnlockedFloor { get; private set; }

  public bool HasGloriteMineUnlocked
  {
    get => SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DynusAltarMining");
  }

  private void OnEnable() => this.Initalize();

  public void Initalize()
  {
    Debug.Log((object) "initializing mine");
    this.DetectLatestUnlockedMine();
    Debug.Log((object) ("Latest Unlocked Mine: " + this.LatestUnlockedMine.ToString()));
    Debug.Log((object) ("Latest Unlocked Floor: " + this.LatestUnlockedFloor.ToString()));
    this.SetupSunHavenMineUI();
    this.SetupGloriteMineUI();
    this.SetupNelVariMineUI();
    this.SetupWithergateMineUI();
    if (this.HasGloriteMineUnlocked)
      this.gloriteMineText.text = "Glorite Mine";
    else
      this.gloriteMineText.text = "???";
  }

  private void DetectLatestUnlockedMine()
  {
    for (int index = 0; index < 50; ++index)
    {
      bool flag = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + index.ToString()) || index == 0;
      if ((index + 1) % 10 == 0)
      {
        SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld($"minesUnlock{(index + 1).ToString()}A");
        if (flag && SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld($"minesUnlock{(index + 1).ToString()}A"))
          this.LatestUnlockedMine = index;
        else
          break;
      }
      else if (flag)
        this.LatestUnlockedMine = index;
      else
        break;
    }
    this.LatestUnlockedFloor = this.LatestUnlockedMine / 10 + 1;
  }

  private void SetupSunHavenMineUI()
  {
    int latestUnlockedMine = this.LatestUnlockedMine;
    int num1 = latestUnlockedMine + 11;
    bool flag = false;
    int num2 = latestUnlockedMine + 1;
    int index = 0;
    while (num2 < num1 && index < this.sunhavenMineUIs.Length)
    {
      if (num2 > 50)
        this.sunhavenMineUIs[index].gameObject.SetActive(false);
      if (num2 % 10 == 0 && !flag)
      {
        bool isUnlocked = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + (num2 - 1).ToString()) || num2 == 0;
        this.DetermineKeyType(num2);
        this.sunhavenMineUIs[index].Initialize(isUnlocked, num2, this.selectedSprite);
        flag = true;
        ++index;
      }
      else
      {
        if (flag)
        {
          bool progressBoolWorld = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld($"minesUnlock{(num2 - 1).ToString()}A");
          this.DetermineKeyType(num2);
          this.sunhavenMineUIs[index].Initialize(progressBoolWorld, num2, this.selectedSprite, true);
          flag = false;
        }
        else
        {
          bool isUnlocked = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + (num2 - 1).ToString()) || num2 == 0;
          this.DetermineKeyType(num2);
          this.sunhavenMineUIs[index].Initialize(isUnlocked, num2, this.selectedSprite);
        }
        ++num2;
        ++index;
      }
    }
  }

  private void SetupGloriteMineUI()
  {
    int index1 = 0;
    for (int index2 = 0; index2 < 5; ++index2)
    {
      bool progressBoolCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("minesUnlock" + (index2 + 50).ToString());
      this.DetermineKeyType(index2 + 51);
      this.gloriteMineUIs[index1].Initialize(progressBoolCharacter, index2 + 50, this.selectedSprite);
      ++index1;
    }
  }

  private void SetupNelVariMineUI()
  {
    for (int index = 0; index < 3; ++index)
    {
      string str = this.DetermingFloorSize(index);
      this.DetermineKeyType(str);
      this.nelvariMineUIs[index].Initialize(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BeeUnlock" + str), index, this.selectedSprite, floorSize: str);
      this.nelvariMineUIs[index + 3].Initialize(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FlowerUnlock" + str), index, this.selectedSprite, floorSize: str);
      this.nelvariMineUIs[index + 6].Initialize(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TempleUnlock" + str), index, this.selectedSprite, floorSize: str);
      this.nelvariMineUIs[index + 9].Initialize(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MushroomUnlock" + str), index, this.selectedSprite, floorSize: str);
    }
  }

  private void SetupWithergateMineUI()
  {
    for (int index = 0; index < 3; ++index)
    {
      string str = this.DetermingFloorSize(index);
      this.DetermineTicketType(str);
      this.withergateMineUIs[index].Initialize(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PumpkinUnlock" + str), index, this.selectedSprite, floorSize: str);
      this.withergateMineUIs[index + 3].Initialize(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WitchUnlock" + str), index, this.selectedSprite, floorSize: str);
      this.withergateMineUIs[index + 6].Initialize(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CandyUnlock" + str), index, this.selectedSprite, floorSize: str);
    }
  }

  private string DetermingFloorSize(int floor)
  {
    string str = "";
    switch (floor)
    {
      case 0:
        str = "Small";
        break;
      case 1:
        str = "Medium";
        break;
      case 2:
        str = "Large";
        break;
    }
    return str;
  }

  private void DetermineTicketType(string roomSize)
  {
    switch (roomSize)
    {
      case "Small":
        this.selectedSprite = this.ticketIcons[0];
        break;
      case "Medium":
        this.selectedSprite = this.ticketIcons[1];
        break;
      case "Large":
        this.selectedSprite = this.ticketIcons[2];
        break;
    }
  }

  private void DetermineKeyType(int room)
  {
    switch ((room - 1) / 10 + 1)
    {
      case 1:
        this.selectedSprite = this.keyIcons[0];
        break;
      case 2:
        this.selectedSprite = this.keyIcons[1];
        break;
      case 3:
        this.selectedSprite = this.keyIcons[2];
        break;
      case 4:
        this.selectedSprite = this.keyIcons[3];
        break;
      case 5:
        this.selectedSprite = this.keyIcons[4];
        break;
      case 6:
        this.selectedSprite = this.keyIcons[5];
        break;
    }
  }

  private void DetermineKeyType(string roomSize)
  {
    switch (roomSize)
    {
      case "Small":
        this.selectedSprite = this.keyIcons[2];
        break;
      case "Medium":
        this.selectedSprite = this.keyIcons[3];
        break;
      case "Large":
        this.selectedSprite = this.keyIcons[4];
        break;
    }
  }
}
