// Decompiled with JetBrains decompiler
// Type: Wish.Floor
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Floor : Entity, IInitializeOnSceneLoad, IInteractable
{
  [SerializeField]
  private string floorIndex;
  [SerializeField]
  private string floorLocation;
  [SerializeField]
  private bool setToPlayerFloorpaper;
  [SerializeField]
  private List<MeshGenerator> meshGenerators;
  [SerializeField]
  private ItemData defaultFloorpaper;
  private BoxCollider2D boxCol2D;

  private bool CanInteract
  {
    get
    {
      return this.setToPlayerFloorpaper && (bool) (UnityEngine.Object) Player.Instance && Player.Instance.ItemData is FloorpaperData;
    }
  }

  private void Start()
  {
    this.boxCol2D = this.GetComponent<BoxCollider2D>();
    if (!((UnityEngine.Object) this.boxCol2D != (UnityEngine.Object) null))
      return;
    this.boxCol2D.enabled = this.CanInteract;
  }

  private void OnEnable()
  {
    if (!this.setToPlayerFloorpaper)
      return;
    GameSave.onSetProgressIntWorld += new UnityAction<string, int>(this.OnSetProgressIntWorld);
    Player.Instance.PlayerInventory.playerUpdatedUseItem += new UnityAction<int>(this.OnPlayerItemChanged);
  }

  private void OnDisable()
  {
    if (!this.setToPlayerFloorpaper)
      return;
    GameSave.onSetProgressIntWorld -= new UnityAction<string, int>(this.OnSetProgressIntWorld);
    if (!((UnityEngine.Object) Player.Instance != (UnityEngine.Object) null) || !((UnityEngine.Object) Player.Instance.PlayerInventory != (UnityEngine.Object) null))
      return;
    Player.Instance.PlayerInventory.playerUpdatedUseItem -= new UnityAction<int>(this.OnPlayerItemChanged);
  }

  private void OnPlayerItemChanged(int itemID)
  {
    if (!((UnityEngine.Object) this.boxCol2D != (UnityEngine.Object) null))
      return;
    this.boxCol2D.enabled = this.CanInteract;
  }

  private void OnSetProgressIntWorld(string progress, int value)
  {
    if (!progress.Equals($"Floorpaper{ScenePortalManager.ActiveSceneIndex.ToString()}{this.floorIndex}"))
      return;
    this.SetFloorpaper(value, false);
  }

  public void Initialize()
  {
    if (!this.setToPlayerFloorpaper)
      return;
    int floorpaperID;
    if (SingletonBehaviour<GameSave>.Instance.TryGetProgressIntWorld($"Floorpaper{ScenePortalManager.ActiveSceneIndex.ToString()}{this.floorIndex}", out floorpaperID))
      this.SetFloorpaper(floorpaperID, false);
    else
      this.SetFloorpaper((UnityEngine.Object) this.defaultFloorpaper != (UnityEngine.Object) null ? this.defaultFloorpaper.id : 9700, false);
  }

  public int Order => 51;

  public void Interact(int interactType)
  {
    if (interactType != 0 || !this.CanInteract)
      return;
    this.SwapFloorpapers();
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = Player.Instance.Graphics.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          "Set Flooring"
        },
        canInteract = this.CanInteract
      };
    }
  }

  private void SwapFloorpapers()
  {
    int floorpaperID = Player.Instance.Item;
    int num1;
    int num2 = SingletonBehaviour<GameSave>.Instance.TryGetProgressIntWorld($"Floorpaper{ScenePortalManager.ActiveSceneIndex.ToString()}{this.floorIndex}", out num1) ? num1 : ((UnityEngine.Object) this.defaultFloorpaper != (UnityEngine.Object) null ? this.defaultFloorpaper.id : 9700);
    Debug.Log((object) $"{floorpaperID.ToString()} {num2.ToString()}");
    if (floorpaperID == num2)
      return;
    this.SetFloorpaper(floorpaperID, true);
  }

  public virtual float Height(Vector3Int pos)
  {
    return (float) (((double) pos.y / 6.0 - (double) this.transform.position.y / 1.4142135381698608) / 1.4142135381698608 - (double) this.transform.position.z / 1.4142135381698608 / 1.4142135381698608);
  }

  public void SetFloorpaper(int floorpaperID, bool setProgress)
  {
    Database.GetData<FloorpaperData>(floorpaperID, (Action<FloorpaperData>) (floorpaperData =>
    {
      if (!(bool) (UnityEngine.Object) floorpaperData)
        return;
      this.SetFloorpaper(floorpaperData);
      if (!setProgress)
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld($"Floorpaper{ScenePortalManager.ActiveSceneIndex.ToString()}{this.floorIndex}", floorpaperID);
    }));
  }

  public void SetFloorpaper(FloorpaperData floorpaperData)
  {
    if (!(bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings)
      return;
    string sceneName = SceneSettingsManager.Instance.GetCurrentSceneSettings.sceneName;
    if (sceneName.Contains("Tier1"))
      this.SetFloorpaper(floorpaperData.floorpaperTier1);
    if (sceneName.Contains("Tier2"))
      this.SetFloorpaper(floorpaperData.floorpaperTier2);
    if (sceneName.Contains("Tier3"))
      this.SetFloorpaper(floorpaperData.floorpaperTier3);
    if (sceneName.Contains("NelvariPlayerHouse"))
      this.SetFloorpaper(floorpaperData.floorpaperNV);
    if (!sceneName.Contains("WithergatePlayerApartment"))
      return;
    this.SetFloorpaper(floorpaperData.floorpaperWG);
  }

  public void SetFloorpaper(Sprite[] floorpaperSpriteArray)
  {
    string floorLocation = this.floorLocation;
    // ISSUE: reference to a compiler-generated method
    switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(floorLocation))
    {
      case 92152687:
        if (!(floorLocation == "Tier2_Center"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[1];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 161182684:
        if (!(floorLocation == "Top"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[0];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 582349642:
        if (!(floorLocation == "Bottom"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[2];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 680803461:
        if (!(floorLocation == "Mid"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[1];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 698188645:
        if (!(floorLocation == "Tier3_Btm_Right"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[2];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 735228144:
        if (!(floorLocation == "Tier3_Btm_Left"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[0];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 2504588663:
        if (!(floorLocation == "Tier2_Left"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[0];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 2653276507:
        if (!(floorLocation == "Tier3_Btm_RNPCHall"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[3];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 3135298820:
        if (!(floorLocation == "Tier3_Btm_Center"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[1];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 3234718568:
        if (!(floorLocation == "Tier2_Right"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[2];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 3425480305:
        if (!(floorLocation == "Tier3_Top_KidsHall"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[6];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 3784128342:
        if (!(floorLocation == "Tier3_Top_Left"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[4];
        this.meshGenerators[0].GenerateMesh();
        break;
      case 4235083275:
        if (!(floorLocation == "Tier3_Top_Right"))
          break;
        this.meshGenerators[0].sprite = floorpaperSpriteArray[5];
        this.meshGenerators[0].GenerateMesh();
        break;
    }
  }

  public void SetFloorpaper(Sprite floorpaperSprite)
  {
    foreach (MeshGenerator meshGenerator in this.meshGenerators)
    {
      meshGenerator.sprite = floorpaperSprite;
      meshGenerator.GenerateMesh();
    }
  }
}
