// Decompiled with JetBrains decompiler
// Type: Wish.SceneSettings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using UnityEngine.Tilemaps;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "SceneSettings", menuName = "SceneSettings", order = 11)]
[Serializable]
public class SceneSettings : SerializedScriptableObject
{
  public string sceneName;
  public string formalSceneName;
  public MapType mapType;
  public TownType townType;
  public float globalLightMultiplier = 1f;
  public bool hasDayCycle = true;
  public bool hasSnow;
  public bool interior;
  public bool playerMap;
  public bool hasOceanForageables;
  public float treeInitialSpawnRate = 1f;
  public float treeRespawnRate = 0.1f;
  public int version;
  public int extraVersion;
  public List<DecorationSpot> prePlacedDecorations;
  public List<DecorationSpot> prePlacedDecorationsExtra;
  public List<DecorationSpot> prePlacedDecorationsExtra2;
  [SerializeField]
  private byte[] compressedDataTileMap;
  [SerializeField]
  private Dictionary<Vector2Int, SerializedDataTile2> dataTileMap2;
  public List<Vector2Int> allTreeSpots;

  public Dictionary<Vector2Int, SerializedDataTile2> dataTileMapMain
  {
    get
    {
      if (this.dataTileMap2 == null)
        this.DecompressDataTileMap();
      return this.dataTileMap2;
    }
    set => this.dataTileMap2 = value;
  }

  public void GetPreplacedDecorations()
  {
    this.prePlacedDecorations = new List<DecorationSpot>();
    foreach (Decoration componentsInChild in GameObject.Find("Pre-Placed").GetComponentsInChildren<Decoration>())
    {
      if (componentsInChild.placed)
      {
        componentsInChild.GetPosition();
        Vector3Int position = componentsInChild.Position;
        switch (componentsInChild.placeable._itemData.id)
        {
          case 10533:
          case 10534:
            position.z = -1;
            break;
        }
        Vector2Int vector2Int = Vector2Int.one;
        if (componentsInChild.placeable._itemData.useItem is Placeable useItem1)
          vector2Int = useItem1.Decoration.Size;
        if (componentsInChild.placeable._itemData.useItem is Seeds useItem2)
          vector2Int = useItem2.Crop.Size;
        this.prePlacedDecorations.Add(new DecorationSpot()
        {
          position = position,
          id = componentsInChild.placeable._itemData.id,
          size = vector2Int
        });
      }
    }
  }

  public void SerializeDataTileMap()
  {
    this.dataTileMapMain = new Dictionary<Vector2Int, SerializedDataTile2>();
    BoundsInt cellBounds = SingletonBehaviour<GameManager>.Instance.dataLayer.cellBounds;
    TileBase[] tilesBlock = SingletonBehaviour<GameManager>.Instance.dataLayer.GetTilesBlock(cellBounds);
    int x1 = 0;
    while (true)
    {
      int num1 = x1;
      Vector3Int size = cellBounds.size;
      int x2 = size.x;
      if (num1 < x2)
      {
        int y1 = 0;
        while (true)
        {
          int num2 = y1;
          size = cellBounds.size;
          int y2 = size.y;
          if (num2 < y2)
          {
            TileBase[] tileBaseArray = tilesBlock;
            int num3 = x1;
            int num4 = y1;
            size = cellBounds.size;
            int x3 = size.x;
            int num5 = num4 * x3;
            int index = num3 + num5;
            TileBase tileBase = tileBaseArray[index];
            if ((UnityEngine.Object) tileBase != (UnityEngine.Object) null && tileBase is DataTile dataTile)
              this.dataTileMapMain[new Vector2Int(x1, y1)] = new SerializedDataTile2()
              {
                farmable = dataTile.farmable,
                foliageType = dataTile.foliageType,
                forageType = dataTile.forageType,
                placementType = dataTile.placementType,
                treeType = dataTile.treeType,
                waterType = dataTile.waterType
              };
            ++y1;
          }
          else
            break;
        }
        ++x1;
      }
      else
        break;
    }
    this.CompressDataTileMap();
  }

  public void CompressDataTileMap()
  {
    if (this.dataTileMap2 == null || this.dataTileMap2.Count == 0)
      return;
    using (MemoryStream memoryStream = new MemoryStream())
    {
      using (GZipStream output = new GZipStream((Stream) memoryStream, CompressionMode.Compress, true))
      {
        using (BinaryWriter binaryWriter1 = new BinaryWriter((Stream) output))
        {
          binaryWriter1.Write(this.dataTileMap2.Count);
          foreach (KeyValuePair<Vector2Int, SerializedDataTile2> keyValuePair in this.dataTileMap2)
          {
            BinaryWriter binaryWriter2 = binaryWriter1;
            Vector2Int key = keyValuePair.Key;
            int x = (int) (short) key.x;
            binaryWriter2.Write((short) x);
            BinaryWriter binaryWriter3 = binaryWriter1;
            key = keyValuePair.Key;
            int y = (int) (short) key.y;
            binaryWriter3.Write((short) y);
            binaryWriter1.Write(keyValuePair.Value.GetCombinedData());
          }
        }
      }
      this.compressedDataTileMap = memoryStream.ToArray();
    }
    this.dataTileMap2 = (Dictionary<Vector2Int, SerializedDataTile2>) null;
  }

  public void DecompressDataTileMap()
  {
    if (this.compressedDataTileMap == null || this.compressedDataTileMap.Length == 0)
    {
      this.dataTileMap2 = new Dictionary<Vector2Int, SerializedDataTile2>();
    }
    else
    {
      this.dataTileMap2 = new Dictionary<Vector2Int, SerializedDataTile2>();
      using (MemoryStream memoryStream = new MemoryStream(this.compressedDataTileMap))
      {
        using (GZipStream input = new GZipStream((Stream) memoryStream, CompressionMode.Decompress))
        {
          using (BinaryReader binaryReader = new BinaryReader((Stream) input))
          {
            int num = binaryReader.ReadInt32();
            for (int index = 0; index < num; ++index)
            {
              Vector2Int key = new Vector2Int((int) binaryReader.ReadInt16(), (int) binaryReader.ReadInt16());
              ushort data = binaryReader.ReadUInt16();
              SerializedDataTile2 serializedDataTile2 = new SerializedDataTile2();
              serializedDataTile2.SetCombinedData(data);
              this.dataTileMap2[key] = serializedDataTile2;
            }
          }
        }
      }
    }
  }
}
