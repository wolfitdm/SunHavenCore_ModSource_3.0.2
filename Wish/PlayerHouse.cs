// Decompiled with JetBrains decompiler
// Type: Wish.PlayerHouse
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class PlayerHouse : Building
{
  public static HouseData currentHouseData;
  [SerializeField]
  private ScenePortalSpot _portal;
  [SerializeField]
  private GameObject[] _builtHouseGraphics;
  public bool canCustomize;
  [Header("Customization Graphics")]
  [SerializeField]
  private MeshGenerator _patio;
  [SerializeField]
  private Entity _patioEntity;
  [SerializeField]
  private MeshGenerator[] _roofs;
  [SerializeField]
  private MeshGenerator[] _door;
  [SerializeField]
  private MeshGenerator[] _window;
  [SerializeField]
  private MeshGenerator[] _wall;
  private HouseData data;

  public int Tier => this.data.tier;

  public override int PlayerNumber => this.data.playerNumber;

  public override int MaxNumber => 8;

  public override string BuildingName => "House";

  public override string BuildingProgress => this.BuildingName + this.data.playerNumber.ToString();

  public override string DemolitionText
  {
    get
    {
      return "Are you sure you want to demolish this house? All contents inside will be lost and your house will lose all upgrades.";
    }
  }

  public string MarriedNPC => this.data.marriedNPC;

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<HouseData>(decorationData.meta, ref this.data))
    {
      this.data.playerNumber = 0;
      this.data.tier = 1;
    }
    this.data.playerNumber = Mathf.Min(this.data.playerNumber, 7);
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.HousePortalSpots[Mathf.Min(this.data.playerNumber, 7)] = new SerializedVector2(this._portal.transform.position.x, this._portal.transform.position.y);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.BuildingProgress, true);
    this.Build();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<HouseData>(this.data);
  }

  public void Build()
  {
    this.data.tier = Mathf.Clamp(this.data.tier, 1, 3);
    this.data.roof = 0;
    for (int index = 0; index < this._builtHouseGraphics.Length; ++index)
      this._builtHouseGraphics[index].SetActive(index == this.data.tier);
    this._portal.SetScene(this.SceneToLoad(this.data.tier, this.data.playerNumber));
    this._portal.SetPlayerHouseNumber(Mathf.Min(this.data.playerNumber, 7));
    this._portal.onChangeScene = new UnityAction(this.OnChangeScene);
    Vector2 destination = new Vector2(48f, 64.5f);
    switch (this.data.tier)
    {
      case 2:
        destination = new Vector2(97f, 31.2f);
        break;
      case 3:
        destination = new Vector2(110f, 60f);
        break;
    }
    this._portal.SetTeleportDestination(destination);
    if (this.canCustomize)
    {
      this.SetRoofSprite(this.data.roofColor, false);
      this.SetDoorSprite(this.data.doorColor, false);
      this.SetWindowSprite(this.data.windowsColor, false);
      this.SetPatioSprite(this.data.trimColor, false);
      this.SetWallSprite(this.data.wallColor, false);
    }
    PlayerFarmQuestManager.UpdateHouseProgress();
  }

  private void OnChangeScene()
  {
    this.SetSpouse();
    if (this.HasMarriedNPC)
    {
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }
    PlayerHouse.currentHouseData = this.data;
  }

  public void SetSpouse()
  {
    if (!this.HasMarriedNPC)
      return;
    this.data.marriedNPC = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith");
  }

  private bool HasMarriedNPC
  {
    get
    {
      return ((long) this.data.playerID == (long) LobbySettings.MyID || !GameManager.Multiplayer) && this.data.tier >= 2;
    }
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    Decoration.DeserializeMeta<HouseData>(newMeta, ref this.data);
    this.Build();
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override string SceneToLoad(int tier, int houseNumber)
  {
    return $"Tier{tier.ToString()}House{Mathf.Min(houseNumber, 7).ToString()}";
  }

  public bool Upgrade(int tier)
  {
    if (tier <= this.data.tier)
    {
      Player.Instance.PausePlayerWithDialogue("houseupgrade", "Your house has already been upgraded to this tier!");
      return false;
    }
    if (tier > this.data.tier + 1)
    {
      Player.Instance.PausePlayerWithDialogue("houseupgrade", "You must upgrade to a tier 2 house first!");
      return false;
    }
    int num1;
    int key = SceneSettingsManager.Instance.sceneIndexDictionary.TryGetValue(this.SceneToLoad(1, this.data.playerNumber), out num1) ? num1 : 1;
    int num2;
    int num3 = SceneSettingsManager.Instance.sceneIndexDictionary.TryGetValue(this.SceneToLoad(2, this.data.playerNumber), out num2) ? num2 : 1;
    int num4;
    int scene = SceneSettingsManager.Instance.sceneIndexDictionary.TryGetValue(this.SceneToLoad(3, this.data.playerNumber), out num4) ? num4 : 1;
    int num5 = tier == 2 ? key : num3;
    foreach (KeyValuePair<AnimalPositionData, Animal> animal in SingletonBehaviour<NPCManager>.Instance.animals)
    {
      if ((int) animal.Key.scene == num5)
      {
        Player.Instance.PausePlayerWithDialogue("houseupgrade", "You can't upgrade a house with animals inside!");
        return false;
      }
    }
    foreach (KeyValuePair<PetPositionData, Pet> pet in SingletonBehaviour<NPCManager>.Instance.pets)
    {
      if ((int) pet.Key.scene == num5)
      {
        Player.Instance.PausePlayerWithDialogue("houseupgrade", "You can't upgrade a house with animals inside!");
        return false;
      }
    }
    this.data.tier = tier;
    if (this.data.tier == 2 && this.data.playerNumber == 0)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Tier2House", true);
    if (this.data.tier == 3 && this.data.playerNumber == 0)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Tier3House", true);
    if (this.data.tier == 2)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("WallPaper" + num3.ToString(), SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("WallPaper" + key.ToString()));
      foreach (KeyValuePair<DecorationKey, DecorationPositionData> keyValuePair in SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[(short) key].ToList<KeyValuePair<DecorationKey, DecorationPositionData>>())
      {
        DecorationPositionData decorationPositionData = keyValuePair.Value;
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int((int) decorationPositionData.x + 282, (int) decorationPositionData.y - 132, (int) decorationPositionData.z), decorationPositionData.id, num3, decorationPositionData.meta, true, true, ignoreDataLayerPlacement: true);
      }
    }
    if (this.data.tier == 3)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld($"WallPaper{scene.ToString()}a", SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("WallPaper" + num3.ToString()));
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld($"WallPaper{scene.ToString()}a2", SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld($"WallPaper{num3.ToString()}a1"));
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld($"WallPaper{scene.ToString()}a3", SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld($"WallPaper{num3.ToString()}a2"));
      foreach (KeyValuePair<DecorationKey, DecorationPositionData> keyValuePair in SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[(short) num3].ToList<KeyValuePair<DecorationKey, DecorationPositionData>>())
      {
        DecorationPositionData decorationPositionData = keyValuePair.Value;
        Vector2Int vector2Int = new Vector2Int(0, 0);
        if (decorationPositionData.x >= (ushort) 534 && decorationPositionData.x < (ushort) 558)
          vector2Int = new Vector2Int(-72, 84);
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int((int) decorationPositionData.x + 78 + vector2Int.x, (int) decorationPositionData.y + 120 + vector2Int.y, (int) decorationPositionData.z), decorationPositionData.id, scene, decorationPositionData.meta, true, true, ignoreDataLayerPlacement: true);
      }
    }
    this.Build();
    this.SaveMeta();
    this.SendNewMeta(this.meta);
    return true;
  }

  public void SetPatioSprite(int itemID, bool fromLocal = true)
  {
    Database.GetData<PlayerHouseStructureData>(itemID, (Action<PlayerHouseStructureData>) (spriteData =>
    {
      if (!(bool) (UnityEngine.Object) spriteData)
        return;
      this.data.trimColor = spriteData.id;
      this._patio.sprite = spriteData.tier1Sprite;
      this._patio.SetDefault();
      this._patio.GenerateMesh();
      this._patioEntity.Flat();
      if (!fromLocal)
        return;
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }));
  }

  public void SetDoorSprite(int itemID, bool fromLocal = true)
  {
    Database.GetData<PlayerHouseStructureData>(itemID, (Action<PlayerHouseStructureData>) (spriteData =>
    {
      if (!(bool) (UnityEngine.Object) spriteData)
        return;
      this.data.doorColor = spriteData.id;
      for (int index = 0; index < this._door.Length; ++index)
      {
        MeshGenerator meshGenerator = this._door[index];
        switch (this.data.tier)
        {
          case 1:
            meshGenerator.sprite = spriteData.tier1Sprite;
            break;
          case 2:
            meshGenerator.sprite = spriteData.tier2Sprite;
            break;
          case 3:
            meshGenerator.sprite = spriteData.tier3Sprite;
            break;
        }
        meshGenerator.SetDefault();
        meshGenerator.GenerateMesh();
      }
      if (!fromLocal)
        return;
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }));
  }

  public void SetWallSprite(int itemID, bool fromLocal = true)
  {
    Database.GetData<PlayerHouseStructureData>(itemID, (Action<PlayerHouseStructureData>) (spriteData =>
    {
      this.data.wallColor = spriteData.id;
      for (int index = 0; index < this._wall.Length; ++index)
      {
        MeshGenerator meshGenerator = this._wall[index];
        switch (this.data.tier)
        {
          case 2:
            meshGenerator.sprite = spriteData.tier2Sprite;
            break;
          case 3:
            meshGenerator.sprite = spriteData.tier3Sprite;
            break;
          default:
            meshGenerator.sprite = spriteData.tier1Sprite;
            break;
        }
        meshGenerator.SetDefault();
        meshGenerator.GenerateMesh();
      }
      if (!fromLocal)
        return;
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }));
  }

  public void SetWindowSprite(int itemID, bool fromLocal = true)
  {
    Database.GetData<PlayerHouseStructureData>(itemID, (Action<PlayerHouseStructureData>) (spriteData =>
    {
      this.data.windowsColor = spriteData.id;
      for (int index = 0; index < this._window.Length; ++index)
      {
        MeshGenerator meshGenerator = this._window[index];
        switch (this.data.tier)
        {
          case 2:
            meshGenerator.sprite = spriteData.tier2Sprite;
            break;
          case 3:
            meshGenerator.sprite = spriteData.tier3Sprite;
            break;
          default:
            meshGenerator.sprite = spriteData.tier1Sprite;
            break;
        }
        meshGenerator.SetDefault();
        meshGenerator.GenerateMesh();
      }
      if (!fromLocal)
        return;
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }));
  }

  public void SetRoofSprite(int itemID, bool fromLocal = true)
  {
    Database.GetData<PlayerHouseStructureData>(itemID, (Action<PlayerHouseStructureData>) (spriteData =>
    {
      this.data.roofColor = spriteData.id;
      for (int index = 0; index < this._roofs.Length; ++index)
      {
        MeshGenerator roof = this._roofs[index];
        switch (this.data.tier)
        {
          case 2:
            roof.sprite = spriteData.tier2Sprite;
            break;
          case 3:
            roof.sprite = spriteData.tier3Sprite;
            break;
          default:
            roof.sprite = spriteData.tier1Sprite;
            break;
        }
        roof.SetDefault();
        roof.GenerateMesh();
      }
      if (!fromLocal)
        return;
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }));
  }
}
