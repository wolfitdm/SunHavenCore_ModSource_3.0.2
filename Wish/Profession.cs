// Decompiled with JetBrains decompiler
// Type: Wish.Profession
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using System.Buffers;
using System.Collections.Generic;
using UnityEngine;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
public class Profession : IMemoryPackable<Profession>, IMemoryPackFormatterRegister
{
  private static readonly 
  #nullable disable
  int[] expValues = new int[70]
  {
    0,
    100,
    205,
    315,
    430,
    555,
    690,
    835,
    990,
    1155,
    1335,
    1530,
    1740,
    1965,
    2205,
    2465,
    2745,
    3045,
    3365,
    3705,
    4075,
    4475,
    4905,
    5365,
    5855,
    6385,
    6955,
    7565,
    8215,
    8905,
    9650,
    10450,
    11305,
    12215,
    13180,
    14215,
    15320,
    16495,
    17740,
    19055,
    20460,
    21955,
    23540,
    25215,
    26980,
    28835,
    30780,
    32815,
    34940,
    37155,
    39420,
    41735,
    44100,
    46515,
    48980,
    51480,
    53980,
    56480,
    58980,
    61480,
    63980,
    66480,
    68980,
    71480,
    73980,
    76480,
    78980,
    81480,
    83980,
    86480
  };

  [Index(0)]
  public virtual float experience { get; set; }

  [IgnoreFormat]
  public int level { get; set; }

  [Index(1)]
  public virtual Dictionary<int, int> nodes { get; set; } = new Dictionary<int, int>();

  [IgnoreFormat]
  public Dictionary<int, int> Nodes => this.nodes ?? (this.nodes = new Dictionary<int, int>());

  public void SetNode(string node, bool active)
  {
    this.Nodes[node.GetStableHashCode()] = active ? 1 : 0;
  }

  public void SetNode(string node, int value) => this.Nodes[node.GetStableHashCode()] = value;

  public bool GetNode(string node, bool checkMultiplayer = true)
  {
    int stableHashCode = node.GetStableHashCode();
    if (checkMultiplayer && GameManager.Multiplayer)
    {
      foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in NetworkLobbyManager.Instance.GamePlayers)
      {
        int num;
        if (!((Object) gamePlayer.Value.player == (Object) Player.Instance) && gamePlayer.Value.multiplayerNodes.TryGetValue(stableHashCode, out num) && num > 0)
          return true;
      }
    }
    int num1;
    return this.Nodes.TryGetValue(stableHashCode, out num1) && num1 > 0;
  }

  public int GetNodeAmount(string node, int maxNodePoints = 3, bool checkMultiplayer = true)
  {
    int stableHashCode = node.GetStableHashCode();
    int b = 0;
    if (checkMultiplayer && GameManager.Multiplayer)
    {
      foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in NetworkLobbyManager.Instance.GamePlayers)
      {
        int num;
        if (!((Object) gamePlayer.Value.player == (Object) Player.Instance) && gamePlayer.Value.multiplayerNodes.TryGetValue(stableHashCode, out num) && num > 0)
          b += num;
      }
    }
    int num1;
    return Mathf.Min(maxNodePoints, Mathf.Max(this.Nodes.TryGetValue(stableHashCode, out num1) ? num1 : 0, b));
  }

  [Index(2)]
  public virtual int skillPoints { get; set; }

  public static int GetLevelFromExp(float exp)
  {
    for (int levelFromExp = 0; levelFromExp < Profession.expValues.Length; ++levelFromExp)
    {
      if ((double) exp < (double) Profession.expValues[levelFromExp])
        return levelFromExp;
    }
    return Profession.expValues.Length;
  }

  public static float GetExpFromLevel(int level)
  {
    return (float) Profession.expValues[Mathf.Clamp(level - 1, 0, Profession.expValues.Length - 1)];
  }

  public static float GetLevelPercentFromExp(float exp, out string expString)
  {
    int levelFromExp = Profession.GetLevelFromExp(exp);
    double expFromLevel1 = (double) Profession.GetExpFromLevel(levelFromExp + 1);
    float f1 = Mathf.Max(exp - Profession.GetExpFromLevel(levelFromExp), 0.0f);
    double expFromLevel2 = (double) Profession.GetExpFromLevel(levelFromExp);
    float f2 = (float) (expFromLevel1 - expFromLevel2);
    int num = Mathf.RoundToInt(f2);
    expString = num > 0 ? $"{Mathf.RoundToInt(f1).ToString()}/{num.ToString()}" : Mathf.RoundToInt(f1).ToString();
    return f1 / f2;
  }

  public static void AddSkillNodeStat(
    string skillNode,
    StatType statType,
    int baseAmount,
    int amountPerLevel,
    float increment)
  {
    if (!GameSave.Exploration.GetNode(skillNode) || SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(skillNode) >= GameSave.Exploration.GetNodeAmount(skillNode) * amountPerLevel + baseAmount)
      return;
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(statType, increment);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(skillNode, SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(skillNode) + 1);
  }

  static Profession() => Profession.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<Profession>())
      MemoryPackFormatterProvider.Register<Profession>((MemoryPackFormatter<Profession>) new Profession.ProfessionFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<Profession[]>())
      MemoryPackFormatterProvider.Register<Profession[]>((MemoryPackFormatter<Profession[]>) new ArrayFormatter<Profession>());
    if (MemoryPackFormatterProvider.IsRegistered<Dictionary<int, int>>())
      return;
    MemoryPackFormatterProvider.Register<Dictionary<int, int>>((MemoryPackFormatter<Dictionary<int, int>>) new DictionaryFormatter<int, int>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref Profession? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<float, int>((byte) 5, value.experience, value.level);
      ref MemoryPackWriter<TBufferWriter> local1 = ref writer;
      Dictionary<int, int> nodes = value.nodes;
      ref Dictionary<int, int> local2 = ref nodes;
      local1.WriteValue<Dictionary<int, int>>(in local2);
      ref MemoryPackWriter<TBufferWriter> local3 = ref writer;
      nodes = value.Nodes;
      ref Dictionary<int, int> local4 = ref nodes;
      local3.WriteValue<Dictionary<int, int>>(in local4);
      writer.WriteUnmanaged<int>(value.skillPoints);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref Profession? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (Profession) null;
    }
    else
    {
      float num1;
      int num2;
      Dictionary<int, int> dictionary1;
      int num3;
      if (memberCount == (byte) 5)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<float, int>(out num1, out num2);
          dictionary1 = reader.ReadValue<Dictionary<int, int>>();
          reader.ReadValue<Dictionary<int, int>>();
          reader.ReadUnmanaged<int>(out num3);
          goto label_19;
        }
        num1 = value.experience;
        num2 = value.level;
        dictionary1 = value.nodes;
        Dictionary<int, int> nodes = value.Nodes;
        num3 = value.skillPoints;
        reader.ReadUnmanaged<float>(out num1);
        reader.ReadUnmanaged<int>(out num2);
        reader.ReadValue<Dictionary<int, int>>(ref dictionary1);
        reader.ReadValue<Dictionary<int, int>>(ref nodes);
        reader.ReadUnmanaged<int>(out num3);
      }
      else
      {
        if (memberCount > (byte) 5)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (Profession), (byte) 5, memberCount);
          return;
        }
        Dictionary<int, int> dictionary2;
        if (value == null)
        {
          num1 = 0.0f;
          num2 = 0;
          dictionary1 = (Dictionary<int, int>) null;
          dictionary2 = (Dictionary<int, int>) null;
          num3 = 0;
        }
        else
        {
          num1 = value.experience;
          num2 = value.level;
          dictionary1 = value.nodes;
          dictionary2 = value.Nodes;
          num3 = value.skillPoints;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<float>(out num1);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out num2);
            if (memberCount != (byte) 2)
            {
              reader.ReadValue<Dictionary<int, int>>(ref dictionary1);
              if (memberCount != (byte) 3)
              {
                reader.ReadValue<Dictionary<int, int>>(ref dictionary2);
                if (memberCount != (byte) 4)
                  reader.ReadUnmanaged<int>(out num3);
              }
            }
          }
        }
        if (value == null)
          goto label_19;
      }
      value.experience = num1;
      value.level = num2;
      value.nodes = dictionary1;
      value.skillPoints = num3;
      return;
label_19:
      value = new Profession()
      {
        experience = num1,
        level = num2,
        nodes = dictionary1,
        skillPoints = num3
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class ProfessionFormatter : MemoryPackFormatter<Profession>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref Profession value)
    {
      Profession.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref Profession value)
    {
      Profession.Deserialize(ref reader, ref value);
    }
  }
}
