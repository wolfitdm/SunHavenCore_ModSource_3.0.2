// Decompiled with JetBrains decompiler
// Type: KidCharacterCrreator
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Wish;

#nullable disable
public class KidCharacterCrreator : MonoBehaviour
{
  [SerializeField]
  private List<int> hairCloathing2;
  [SerializeField]
  private List<int> eyesCloathing2;
  [SerializeField]
  private List<int> chestCloathing2;
  [SerializeField]
  private List<int> faceCloathing2;
  [SerializeField]
  private List<int> wingsCloathing2;
  [SerializeField]
  private List<int> headCloathing2;
  [SerializeField]
  private List<int> tailCloathing2;
  [SerializeField]
  private List<int> bodyCloathing2;
  [SerializeField]
  private KidUI kidUI;
  [SerializeField]
  private TMP_Text kidNameText;
  [SerializeField]
  private KidSwatchHandler swatchHandler;
  [SerializeField]
  private UnityEngine.UI.Button startGameButton;
  [SerializeField]
  private TMP_Text detailText;
  public GameObject tooltipStartGame;
  private Dictionary<ClothingLayer, (KidCloathingData, ClothingColor)> selectedClothing = new Dictionary<ClothingLayer, (KidCloathingData, ClothingColor)>();
  private string kidName;
  private KidGraphics kidGraphics;

  public static KidCharacterCrreator Instance { get; private set; }

  private void Awake()
  {
    if ((UnityEngine.Object) KidCharacterCrreator.Instance == (UnityEngine.Object) null)
      KidCharacterCrreator.Instance = this;
    else
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
  }

  private void Start() => this.kidGraphics = UnityEngine.Object.FindObjectOfType<KidGraphics>();

  public List<int> PopulateCloathingPanel(ClothingLayer layer)
  {
    List<int> intList = new List<int>();
    switch (layer)
    {
      case ClothingLayer.Back:
        intList = this.wingsCloathing2;
        this.detailText.text = "Choose Wings";
        break;
      case ClothingLayer.Tail:
        intList = this.tailCloathing2;
        this.detailText.text = "Choose Tail";
        break;
      case ClothingLayer.Hair:
        intList = this.hairCloathing2;
        this.detailText.text = "Choose Hair";
        break;
      case ClothingLayer.Eyes:
        intList = this.eyesCloathing2;
        this.detailText.text = "Choose Eyes";
        break;
      case ClothingLayer.Head:
        intList = this.headCloathing2;
        this.detailText.text = "Choose Head";
        break;
      case ClothingLayer.Chest:
        intList = this.chestCloathing2;
        this.detailText.text = "Choose Outfit";
        break;
      case ClothingLayer.Body:
        intList = this.bodyCloathing2;
        this.detailText.text = "Choose Body";
        break;
      case ClothingLayer.Face:
        intList = this.faceCloathing2;
        this.detailText.text = "Choose Face";
        break;
    }
    return intList;
  }

  public void UpdateSwatches(KidCloathingButton button)
  {
    this.swatchHandler.InitializeCloathing(button, this.kidGraphics);
  }

  public void OnSelectedCloathing(KidCloathingData data, ClothingColor color)
  {
    if (this.selectedClothing.ContainsKey(data.ClothingLayer))
      this.selectedClothing[data.ClothingLayer] = (data, color);
    else
      this.selectedClothing.Add(data.ClothingLayer, (data, color));
    foreach (KidGraphics kidGraphics in UnityEngine.Object.FindObjectsOfType<KidGraphics>())
    {
      this.kidGraphics = kidGraphics;
      kidGraphics.UpdateSingleItem(data, color);
    }
  }

  public void ClearSelectedCloathing() => this.selectedClothing.Clear();

  public void ResetCustomization()
  {
    this.selectedClothing.Clear();
    foreach (KidGraphics kidGraphics in UnityEngine.Object.FindObjectsOfType<KidGraphics>())
    {
      KidGraphics kidG = kidGraphics;
      this.kidGraphics = kidG;
      DOVirtual.DelayedCall(0.02f, (TweenCallback) (() => kidG.Initialize()));
    }
    Debug.Log((object) "Resetting kid customization");
  }

  public void SaveSelectedCloathing()
  {
    Debug.Log((object) ("saving kid clothing data" + this.selectedClothing.Count.ToString()));
    foreach (KeyValuePair<ClothingLayer, (KidCloathingData, ClothingColor)> keyValuePair in this.selectedClothing)
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.KidClothingDatas.Add(new KidClothingData(keyValuePair.Value.Item1.ID, keyValuePair.Value.Item2));
    SingletonBehaviour<GameSave>.Instance.SaveGame();
    SingletonBehaviour<GameSave>.Instance.WriteCharacterToFile();
    foreach (KidGraphics kidGraphics in UnityEngine.Object.FindObjectsOfType<KidGraphics>())
    {
      this.kidGraphics = kidGraphics;
      kidGraphics.Initialize();
    }
  }

  public void SelectColor(ClothingColor color)
  {
    foreach (KidCloathingButton spawnedClothingButton in this.kidUI.SpawnedClothingButtons)
    {
      try
      {
        spawnedClothingButton.SetCothingColor(color);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
  }

  public void DisableAllItems() => this.kidUI.DeselectButtons();

  public void DisplayKidName()
  {
    this.kidNameText.text = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("PlayerKidName");
  }

  public void ResetKidData()
  {
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.kidClothingDatas.Clear();
    SingletonBehaviour<GameSave>.Instance.SaveGame();
  }
}
