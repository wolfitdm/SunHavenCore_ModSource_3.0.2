// Decompiled with JetBrains decompiler
// Type: Wish.MineGenerator2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MineGenerator2 : MonoBehaviour, IInitializeOnSceneLoad
{
  public static MineGenerator2 Instance;
  public int tier;
  public string room;
  public int xOffset;
  public int yOffset;
  public bool canDropRustyKey = true;
  public float rustyKeyDropRateMultiplier = 1f;
  public bool canDropBook;
  [SerializeField]
  protected List<ItemData> _bookDrop;
  private const int mineSize = 256 /*0x0100*/;
  private readonly float oreSpawnMultiplier = (float) (0.8399999737739563 * (GameManager.Multiplayer ? (double) Mathf.Lerp(1f, 1.4f, (float) NetworkLobbyManager.Instance.GamePlayers.Count / 8f) : 1.0));
  private NetworkWorld networkWorld;
  private float rustykeyAttempts;

  public string Tier => this.tier.ToString() + this.room;

  public void Initialize()
  {
    MineGenerator2.Instance = this;
    Cart.currentRoom = this.tier;
    Cart.rewardRoom = this.room;
    if ((bool) (Object) NetworkLobbyManager.Instance)
      this.networkWorld = NetworkLobbyManager.Instance.NetworkWorld;
    if (this.tier >= 60 && this.tier < 85)
      this.ResetMines((ushort) 1);
    else if (GameManager.Multiplayer && (bool) (Object) this.networkWorld)
    {
      this.networkWorld.CmdRequestFunction((ushort) 1, "generatedmines" + this.tier.ToString());
      this.networkWorld.onAcceptFunctionRequest += new UnityAction<ushort>(this.ResetMines);
    }
    else if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("generatedmines" + this.tier.ToString()))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("generatedmines" + this.tier.ToString(), true);
      this.ResetMines((ushort) 1);
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("droppedRustyKey" + this.tier.ToString(), false);
  }

  private void ClearMine()
  {
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects.ToList<KeyValuePair<Vector3Int, Decoration>>())
    {
      if (keyValuePair.Value is Rock || keyValuePair.Value is Forageable)
        SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(keyValuePair.Key, keyValuePair.Value.Size, (int) keyValuePair.Value.sceneID);
    }
  }

  private void GenerateRocks()
  {
    Debug.Log((object) "Generate Rocks");
    switch (this.tier)
    {
      case 6:
      case 7:
      case 8:
        this.GenerateRock(16100, 0.24f * this.oreSpawnMultiplier, 0.27f * this.oreSpawnMultiplier, 14f, 1f);
        this.GenerateGem(16125, 0.00175f, Vector2Int.one);
        break;
      case 9:
      case 10:
      case 11:
      case 12:
      case 13:
        this.GenerateRock(16100, 0.2f * this.oreSpawnMultiplier, 0.21f * this.oreSpawnMultiplier, 14f, 1f);
        this.GenerateRock(16101, 0.22f * this.oreSpawnMultiplier, 0.24f * this.oreSpawnMultiplier, 13f, 0.95f);
        this.GenerateGem(16126, 0.00075f, Vector2Int.one);
        this.GenerateGem(16125, 1f / 800f, Vector2Int.one);
        break;
      case 14:
      case 15:
      case 16 /*0x10*/:
      case 17:
      case 18:
        this.GenerateRock(16100, 0.18f * this.oreSpawnMultiplier, 0.2f * this.oreSpawnMultiplier, 14f, 1f);
        this.GenerateRock(16101, 0.23f * this.oreSpawnMultiplier, 0.25f * this.oreSpawnMultiplier, 13f, 0.95f);
        this.GenerateGem(16126, 1f / 800f, Vector2Int.one);
        this.GenerateGem(16125, 0.00075f, Vector2Int.one);
        this.GenerateGem(16105, 0.0008f, Vector2Int.one);
        break;
      case 19:
      case 20:
      case 21:
      case 22:
      case 23:
        this.GenerateRock(16100, 0.15f * this.oreSpawnMultiplier, 0.2f * this.oreSpawnMultiplier, 14f, 1f);
        this.GenerateRock(16101, 0.17f * this.oreSpawnMultiplier, 0.2f * this.oreSpawnMultiplier, 13f, 0.95f);
        this.GenerateRock(16102, 0.2f * this.oreSpawnMultiplier, 0.22f * this.oreSpawnMultiplier, 12f, 0.9f);
        this.GenerateGem(16126, 1f / 800f, Vector2Int.one);
        this.GenerateGem(16127, 0.00075f, Vector2Int.one);
        this.GenerateGem(16105, 1f / 1000f, Vector2Int.one);
        break;
      case 24:
      case 25:
      case 26:
      case 27:
      case 28:
        this.GenerateRock(16100, 0.05f * this.oreSpawnMultiplier, 0.15f * this.oreSpawnMultiplier, 14f, 1f);
        this.GenerateRock(16101, 0.18f * this.oreSpawnMultiplier, 0.21f * this.oreSpawnMultiplier, 13f, 0.95f);
        this.GenerateRock(16102, 0.22f * this.oreSpawnMultiplier, 0.25f * this.oreSpawnMultiplier, 12f, 0.9f);
        this.GenerateGem(16126, 0.00075f, Vector2Int.one);
        this.GenerateGem(16127, 1f / 800f, Vector2Int.one);
        this.GenerateGem(16105, 0.0012f, Vector2Int.one);
        break;
      case 29:
      case 30:
      case 31 /*0x1F*/:
      case 32 /*0x20*/:
      case 33:
        this.GenerateRock(16100, 1f / 1000f * this.oreSpawnMultiplier, 0.14f * this.oreSpawnMultiplier, 14f, 1f);
        this.GenerateRock(16101, 0.1f * this.oreSpawnMultiplier, 0.17f * this.oreSpawnMultiplier, 13f, 0.95f);
        this.GenerateRock(16102, 0.16f * this.oreSpawnMultiplier, 0.19f * this.oreSpawnMultiplier, 12f, 0.9f);
        this.GenerateRock(16103, 0.18f * this.oreSpawnMultiplier, 0.21f * this.oreSpawnMultiplier, 12f, 0.85f);
        this.GenerateGem(16127, 0.0015f, Vector2Int.one);
        this.GenerateGem(16128, 0.00075f, Vector2Int.one);
        this.GenerateGem(16105, 0.0013f, Vector2Int.one);
        break;
      case 34:
      case 35:
      case 36:
      case 37:
      case 38:
        this.GenerateRock(16100, 1f / 1000f * this.oreSpawnMultiplier, 0.13f * this.oreSpawnMultiplier, 14f, 1f);
        this.GenerateRock(16101, 0.1f * this.oreSpawnMultiplier, 0.16f, 13f * this.oreSpawnMultiplier, 0.95f);
        this.GenerateRock(16102, 0.13f * this.oreSpawnMultiplier, 0.17f * this.oreSpawnMultiplier, 12f, 0.9f);
        this.GenerateRock(16103, 0.21f * this.oreSpawnMultiplier, 0.23f * this.oreSpawnMultiplier, 12f, 0.85f);
        this.GenerateGem(16127, 0.00075f, Vector2Int.one);
        this.GenerateGem(16128, 0.0015f, Vector2Int.one);
        this.GenerateGem(16105, 0.0014f, Vector2Int.one);
        break;
      case 39:
      case 40:
      case 41:
      case 42:
      case 43:
        this.GenerateRock(16101, 0.01f * this.oreSpawnMultiplier, 0.13f * this.oreSpawnMultiplier, 13f, 0.95f);
        this.GenerateRock(16102, 0.12f * this.oreSpawnMultiplier, 0.15f * this.oreSpawnMultiplier, 12f, 0.9f);
        this.GenerateRock(16103, 0.2f * this.oreSpawnMultiplier, 0.23f * this.oreSpawnMultiplier, 12f, 0.85f);
        this.GenerateRock(16104, 0.14f * this.oreSpawnMultiplier, 0.17f * this.oreSpawnMultiplier, 12f, 0.85f);
        this.GenerateGem(16128, 0.0015f, Vector2Int.one);
        this.GenerateGem(16129, 0.0008f, Vector2Int.one);
        this.GenerateGem(16105, 0.0015f, Vector2Int.one);
        break;
      case 44:
      case 45:
      case 46:
      case 47:
      case 48 /*0x30*/:
      case 49:
      case 50:
        this.GenerateRock(16102, 0.02f * this.oreSpawnMultiplier, 0.12f * this.oreSpawnMultiplier, 12f, 0.9f);
        this.GenerateRock(16103, 0.14f * this.oreSpawnMultiplier, 0.2f * this.oreSpawnMultiplier, 12f, 0.85f);
        this.GenerateRock(16104, 0.2f * this.oreSpawnMultiplier, 0.22f * this.oreSpawnMultiplier, 12f, 0.85f);
        this.GenerateGem(16128, 0.0008f, Vector2Int.one);
        this.GenerateGem(16129, 0.00175f, Vector2Int.one);
        this.GenerateGem(16105, 1f / 625f, Vector2Int.one);
        break;
      case 51:
      case 52:
      case 53:
      case 54:
      case 55:
        this.GenerateGem(16107, 0.017f, Vector2Int.one);
        this.GenerateGem(16128, 1f / 1000f, Vector2Int.one);
        this.GenerateGem(16105, 1f / 500f, Vector2Int.one);
        break;
      case 56:
      case 57:
        this.GenerateGem(16183, 0.1f, Vector2Int.one);
        break;
      case 60:
      case 61:
      case 62:
        this.GenerateGem(10633, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10632, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10634, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10635, 0.09f, Vector2Int.one);
        this.GenerateGem(10636, 0.04f, Vector2Int.one);
        this.GenerateGem(10637, 0.02f, Vector2Int.one);
        break;
      case 63 /*0x3F*/:
      case 64 /*0x40*/:
      case 65:
        this.GenerateGem(10633, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10632, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10634, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10635, 0.09f, Vector2Int.one);
        this.GenerateGem(10636, 0.04f, Vector2Int.one);
        this.GenerateGem(10637, 0.02f, Vector2Int.one);
        break;
      case 66:
      case 67:
      case 68:
        this.GenerateGem(10633, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10632, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10634, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10635, 0.09f, Vector2Int.one);
        this.GenerateGem(10636, 0.04f, Vector2Int.one);
        this.GenerateGem(10637, 0.02f, Vector2Int.one);
        break;
      case 69:
      case 70:
      case 71:
        this.GenerateGem(10633, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10632, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10634, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10635, 0.09f, Vector2Int.one);
        this.GenerateGem(10636, 0.04f, Vector2Int.one);
        this.GenerateGem(10637, 0.02f, Vector2Int.one);
        break;
      case 72:
      case 73:
      case 74:
        this.GenerateGem(10676, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10675, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10677, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10680, 0.07f, Vector2Int.one);
        this.GenerateGem(10681, 0.04f, Vector2Int.one);
        this.GenerateGem(10682, 0.02f, Vector2Int.one);
        break;
      case 75:
      case 76:
      case 77:
        this.GenerateGem(10676, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10675, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10677, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10680, 0.07f, Vector2Int.one);
        this.GenerateGem(10681, 0.04f, Vector2Int.one);
        this.GenerateGem(10682, 0.02f, Vector2Int.one);
        break;
      case 78:
      case 79:
      case 80 /*0x50*/:
        this.GenerateGem(10676, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10675, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10677, 1f / 500f, Vector2Int.one);
        this.GenerateGem(10680, 0.07f, Vector2Int.one);
        this.GenerateGem(10681, 0.04f, Vector2Int.one);
        this.GenerateGem(10682, 0.02f, Vector2Int.one);
        break;
      case 85:
      case 86:
      case 87:
      case 88:
      case 89:
      case 90:
        Debug.Log((object) "Underwater Mines");
        this.GenerateGem(10927, 0.07f, Vector2Int.one);
        this.GenerateGem(10928, 0.05f, Vector2Int.one);
        this.GenerateGem(10929, 0.07f, Vector2Int.one);
        this.GenerateGem(10930, 0.05f, Vector2Int.one);
        this.GenerateGem(10932, 0.07f, Vector2Int.one);
        this.GenerateGem(10931, 0.05f, Vector2Int.one);
        break;
      case 120:
      case 121:
      case 122:
        this.GenerateGem(16106, 0.00085f, Vector2Int.one);
        break;
      default:
        this.GenerateRock(16100, 0.23f * this.oreSpawnMultiplier, 0.25f * this.oreSpawnMultiplier, 14f, 1f);
        this.GenerateGem(16125, 1f / 800f, Vector2Int.one);
        break;
    }
    if (this.tier < 56)
      this.GenerateGem(16106, 0.0013f, Vector2Int.one);
    this.GenerateRockFromList(this.GetRockListByTier(this.tier), 0.625f, 0.825f, 8f, 0.5f);
  }

  private void GenerateRock(
    int id,
    float randomRangeMin,
    float randomRangeMax,
    float perlinSmoothness,
    float randomMax)
  {
    float num1 = Random.Range(randomRangeMin, randomRangeMax);
    float num2 = Random.value * 10000f;
    for (int xOffset = this.xOffset; xOffset < 256 /*0x0100*/ + this.xOffset; ++xOffset)
    {
      for (int yOffset = this.yOffset; yOffset < 256 /*0x0100*/ + this.yOffset; ++yOffset)
      {
        Vector2Int position = new Vector2Int(xOffset, yOffset);
        float num3 = Mathf.PerlinNoise((float) xOffset / perlinSmoothness + num2, (float) yOffset / perlinSmoothness);
        if ((double) Mathf.Lerp(0.05f, randomMax, Random.value) / (double) num1 < 0.05000000074505806 + (double) num3 * (double) num3 * (double) num3 && SingletonBehaviour<GameManager>.Instance.CanSpawnOre(position))
          SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(position.x * 6, position.y * 6, 0), id, new byte[0], true, true, false, true);
      }
    }
  }

  private void GenerateRockFromList(
    List<int> ids,
    float randomRangeMin,
    float randomRangeMax,
    float perlinSmoothness,
    float randomMax)
  {
    float num1 = Random.Range(randomRangeMin, randomRangeMax);
    float num2 = Random.value * 10000f;
    for (int xOffset = this.xOffset; xOffset < 256 /*0x0100*/ + this.xOffset; ++xOffset)
    {
      for (int yOffset = this.yOffset; yOffset < 256 /*0x0100*/ + this.yOffset; ++yOffset)
      {
        Vector2Int position = new Vector2Int(xOffset, yOffset);
        float num3 = Mathf.PerlinNoise((float) xOffset / perlinSmoothness + num2, (float) yOffset / perlinSmoothness);
        if ((double) Mathf.Lerp(0.05f, randomMax, Random.value) / (double) num1 < 0.05000000074505806 + (double) num3 * (double) num3 * (double) num3 && SingletonBehaviour<GameManager>.Instance.CanSpawnOre(position))
          SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(position.x * 6, position.y * 6, 0), ids[Random.Range(0, ids.Count)], new byte[0], true, true, false, true);
      }
    }
  }

  private void GenerateGem(int id, float chance, Vector2Int size)
  {
    for (int xOffset = this.xOffset; xOffset < 256 /*0x0100*/ + this.xOffset; ++xOffset)
    {
      for (int yOffset = this.yOffset; yOffset < 256 /*0x0100*/ + this.yOffset; ++yOffset)
      {
        Vector2Int position = new Vector2Int(xOffset, yOffset);
        if (Utilities.Chance(chance) && SingletonBehaviour<GameManager>.Instance.CanSpawnOre(position, size))
          SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(position.x * 6, position.y * 6, 0), id, new byte[0], true, true, false, true);
      }
    }
  }

  private void Awake() => MineGenerator2.Instance = this;

  private List<int> GetRockListByTier(int tier)
  {
    switch (tier)
    {
      case 21:
      case 22:
      case 23:
      case 24:
      case 25:
      case 26:
      case 27:
      case 28:
      case 29:
      case 30:
        this.GenerateGem(16176, 0.0275f, Vector2Int.one * 2);
        return new List<int>()
        {
          10471,
          10472,
          10473,
          10474,
          10475,
          10476,
          10477
        };
      case 31 /*0x1F*/:
      case 32 /*0x20*/:
      case 33:
      case 34:
      case 35:
      case 36:
      case 37:
      case 38:
      case 39:
      case 40:
        this.GenerateGem(16177, 0.0275f, Vector2Int.one * 2);
        return new List<int>()
        {
          10478,
          10479,
          10480,
          10481,
          10482,
          10483,
          10484
        };
      case 41:
      case 42:
      case 43:
      case 44:
      case 45:
      case 46:
      case 47:
      case 48 /*0x30*/:
      case 49:
      case 50:
        this.GenerateGem(16178, 0.0275f, Vector2Int.one * 2);
        return new List<int>()
        {
          10485,
          10486,
          10487,
          10488,
          10489,
          10490,
          10491
        };
      case 56:
      case 57:
        this.GenerateGem(16184, 0.0275f, Vector2Int.one * 2);
        return new List<int>() { 16183 };
      case 60:
      case 61:
      case 62:
        this.GenerateGem(10627, 0.0275f, Vector2Int.one * 2);
        return new List<int>() { 10626 };
      case 63 /*0x3F*/:
      case 64 /*0x40*/:
      case 65:
        this.GenerateGem(10625, 0.0275f, Vector2Int.one * 2);
        return new List<int>() { 10624 };
      case 66:
      case 67:
      case 68:
        this.GenerateGem(10629, 0.0275f, Vector2Int.one * 2);
        return new List<int>() { 10628 };
      case 69:
      case 70:
      case 71:
        this.GenerateGem(10631, 0.0275f, Vector2Int.one * 2);
        return new List<int>() { 10630 };
      case 72:
      case 73:
      case 74:
        this.GenerateGem(10670, 0.0275f, Vector2Int.one * 2);
        return new List<int>() { 10669 };
      case 75:
      case 76:
      case 77:
        this.GenerateGem(10674, 0.0275f, Vector2Int.one * 2);
        return new List<int>() { 10673 };
      case 78:
      case 79:
      case 80 /*0x50*/:
        this.GenerateGem(10672, 0.0275f, Vector2Int.one * 2);
        return new List<int>() { 10671 };
      case 85:
      case 86:
      case 87:
      case 88:
      case 89:
      case 90:
        this.GenerateGem(10931, 0.0275f, Vector2Int.one * 2);
        return new List<int>() { 10932 };
      case 120:
        this.GenerateGem(10850, 0.04f, Vector2Int.one * 2);
        return new List<int>()
        {
          16150,
          16154,
          16155,
          16155
        };
      case 121:
        this.GenerateGem(10871, 0.04f, Vector2Int.one * 2);
        return new List<int>()
        {
          16150,
          16154,
          16155,
          16155
        };
      case 122:
        this.GenerateGem(10869, 0.04f, Vector2Int.one * 2);
        return new List<int>()
        {
          16150,
          16154,
          16155,
          16155
        };
      default:
        this.GenerateGem(16175, 0.0275f, Vector2Int.one * 2);
        return new List<int>()
        {
          16150,
          16154,
          16155,
          16155
        };
    }
  }

  private void ResetMines(ushort id)
  {
    this.ClearMine();
    this.GenerateRocks();
    if (this.tier < 56)
      this.GeneratePots();
    this.rustykeyAttempts = 0.0f;
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.networkWorld)
      return;
    this.networkWorld.onAcceptFunctionRequest -= new UnityAction<ushort>(this.ResetMines);
  }

  private void GeneratePots()
  {
    foreach (DecorationSpot placedDecoration in SceneSettingsManager.Instance.sceneDictionary[(int) ScenePortalManager.ActiveSceneIndex].prePlacedDecorations)
      SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(placedDecoration.position.x, placedDecoration.position.y, 0), placedDecoration.id, (int) ScenePortalManager.ActiveSceneIndex, (byte[]) null, true, true, false, true);
  }

  public void AttemptToDropRustyKey(Vector3 position, float multiplier = 1f)
  {
    if (!this.canDropRustyKey)
      return;
    if (SceneSettingsManager.Instance.sceneDictionary[(int) ScenePortalManager.ActiveSceneIndex].mapType == MapType.Mine && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + this.tier.ToString()) && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("droppedRustyKey" + this.tier.ToString()) && Utilities.Chance((float) (0.039999999105930328 + 0.012999999336898327 * (double) this.rustykeyAttempts) * multiplier * this.rustyKeyDropRateMultiplier * Mathf.Lerp(0.85f, 0.4f, (float) this.tier / 50f)) && (double) this.rustykeyAttempts >= 10.0)
      this.SpawnRustyKey(position);
    this.rustykeyAttempts += multiplier;
  }

  public void SpawnRustyKey(Vector3 position)
  {
    if (this.tier < 60)
      Pickup.Spawn(position.x, position.y, position.z, 1250, homeInDelay: 1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("droppedRustyKey" + this.tier.ToString(), true);
  }

  public void QuickEscapeSpawnRustyKey(Vector3 position)
  {
    if (!this.canDropRustyKey || SceneSettingsManager.Instance.sceneDictionary[(int) ScenePortalManager.ActiveSceneIndex].mapType != MapType.Mine || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + this.tier.ToString()) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("droppedRustyKey" + this.tier.ToString()))
      return;
    this.SpawnRustyKey(position);
  }

  public void AttemptToDropBook(Vector3 position)
  {
    if (!this.canDropBook || SceneSettingsManager.Instance.sceneDictionary[(int) ScenePortalManager.ActiveSceneIndex].mapType != MapType.Mine || !Utilities.Chance(1f / 400f))
      return;
    this.SpawnBook(position);
  }

  public void SpawnBook(Vector3 position)
  {
    int num = Random.Range(0, this._bookDrop.Count);
    if (GameSave.CurrentCharacter.Encylopdeia.ContainsKey((short) num) && Utilities.Chance(0.6666f))
      return;
    Pickup.Spawn(position.x, position.y, position.z, this._bookDrop[num].id, homeInDelay: 1f);
  }

  private void SimulateRustyKeyExpectedValue()
  {
    float num1 = 0.0f;
    List<float> floatList = new List<float>(1000);
    for (int index = 0; index < 1000; ++index)
    {
      float num2 = 0.0f;
      bool flag = false;
      while (!flag)
      {
        if (Utilities.Chance((float) (0.039999999105930328 + 0.012999999336898327 * (double) num2) * this.rustyKeyDropRateMultiplier) && (double) num2 >= 10.0)
          flag = true;
        ++num2;
      }
      num1 += num2;
      floatList.Add(num2);
    }
    float num3 = num1 / 1000f;
    float num4 = 0.0f;
    for (int index = 0; index < 1000; ++index)
      num4 += (float) (((double) floatList[index] - (double) num3) * ((double) floatList[index] - (double) num3));
    float num5 = Mathf.Sqrt(num4 / 999f);
    Debug.Log((object) $"Average Attempt: {num3.ToString()} Standard Deviation: {num5.ToString()}");
  }

  public int Order => 1000;

  public static void RemoveTempUnlocks()
  {
    for (int index = 1; index <= 122; ++index)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("minesUnlockTemp" + index.ToString(), false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("generatedmines" + index.ToString(), false);
    }
  }
}
