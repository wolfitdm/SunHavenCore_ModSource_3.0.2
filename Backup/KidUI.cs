// Decompiled with JetBrains decompiler
// Type: KidUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using UnityEngine;
using Wish;

#nullable disable
public class KidUI : MonoBehaviour
{
  [SerializeField]
  private KidCharacterCrreator characterCreator;
  [SerializeField]
  private KidCloathingButton cloathingButtonPrefab;
  [SerializeField]
  private RectTransform content;
  public UnityEngine.UI.Button headButton;
  public UnityEngine.UI.Button wingsButton;
  public UnityEngine.UI.Button tailButton;
  private KidGraphics kidGraphics;

  public List<KidCloathingButton> SpawnedClothingButtons { get; private set; } = new List<KidCloathingButton>();

  public void PopulateCloathingPanel(ClothingLayer layerToDisplay, bool shouldDestroyChildren = true)
  {
    this.kidGraphics = UnityEngine.Object.FindObjectOfType<KidGraphics>();
    List<int> intList = this.characterCreator.PopulateCloathingPanel(layerToDisplay);
    if (shouldDestroyChildren)
    {
      this.SpawnedClothingButtons.Clear();
      this.content.DestroyChildren();
    }
    foreach (int itemId in intList)
      Database.GetData<KidCloathingData>(itemId, (Action<KidCloathingData>) (cloathingData =>
      {
        if ((UnityEngine.Object) this.kidGraphics == (UnityEngine.Object) null)
          this.kidGraphics = UnityEngine.Object.FindObjectOfType<KidGraphics>();
        KidCloathingButton kidCloathingButton = UnityEngine.Object.Instantiate<KidCloathingButton>(this.cloathingButtonPrefab, (Transform) this.content);
        KidGraphics.KidDataAndColor kidDataAndColor;
        switch (layerToDisplay)
        {
          case ClothingLayer.Back:
            kidDataAndColor = this.kidGraphics.selectedWings;
            break;
          case ClothingLayer.Tail:
            kidDataAndColor = this.kidGraphics.selectedTail;
            break;
          case ClothingLayer.Hair:
            kidDataAndColor = this.kidGraphics.selectedHair;
            break;
          case ClothingLayer.Eyes:
            kidDataAndColor = this.kidGraphics.selectedEyes;
            break;
          case ClothingLayer.Head:
            kidDataAndColor = this.kidGraphics.selectedHead;
            break;
          case ClothingLayer.Chest:
            kidDataAndColor = this.kidGraphics.selectedOutfit;
            break;
          case ClothingLayer.Body:
            kidDataAndColor = this.kidGraphics.selectedBody;
            break;
          case ClothingLayer.Face:
            kidDataAndColor = this.kidGraphics.selectedFace;
            break;
          default:
            kidDataAndColor = this.kidGraphics.selectedBody;
            break;
        }
        kidCloathingButton.Initialize(cloathingData, kidDataAndColor.Color);
        if ((UnityEngine.Object) kidDataAndColor.KidClothingData == (UnityEngine.Object) cloathingData)
          kidCloathingButton.Highlight();
        this.SpawnedClothingButtons.Add(kidCloathingButton);
      }));
  }

  public void DeselectButtons()
  {
    foreach (KidCloathingButton spawnedClothingButton in this.SpawnedClothingButtons)
      spawnedClothingButton.OnDeselected();
  }

  public void SelectBodyPanel() => this.PopulateCloathingPanel(ClothingLayer.Body);

  public void SelectHairPanel() => this.PopulateCloathingPanel(ClothingLayer.Hair);

  public void SelectEyesPanel() => this.PopulateCloathingPanel(ClothingLayer.Eyes);

  public void SelectFacePanel() => this.PopulateCloathingPanel(ClothingLayer.Face);

  public void SelectOutfitPanel() => this.PopulateCloathingPanel(ClothingLayer.Chest);

  public void SelectHeadPanel() => this.PopulateCloathingPanel(ClothingLayer.Head);

  public void SelectWingsPanel() => this.PopulateCloathingPanel(ClothingLayer.Back);

  public void SelectTailPanel() => this.PopulateCloathingPanel(ClothingLayer.Tail);
}
