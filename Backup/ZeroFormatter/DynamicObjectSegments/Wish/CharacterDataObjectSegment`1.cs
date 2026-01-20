// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.CharacterDataObjectSegment`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using Wish;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;
using ZeroFormatter.Segments;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class CharacterDataObjectSegment<TTypeResolver> : CharacterData, IZeroFormatterSegment where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[28]
  {
    0,
    0,
    0,
    1,
    0,
    4,
    0,
    0,
    1,
    0,
    0,
    0,
    0,
    0,
    0,
    1,
    4,
    4,
    4,
    0,
    4,
    0,
    0,
    0,
    0,
    4,
    0,
    4
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private CacheSegment<TTypeResolver, string> _characterName;
  private CacheSegment<TTypeResolver, Dictionary<byte, string>> _styleData;
  private CacheSegment<TTypeResolver, Dictionary<short, InventoryItemData>> _items;
  private CacheSegment<TTypeResolver, SerializedVector2> _position;
  private CacheSegment<TTypeResolver, Dictionary<int, int>> _foodStats;
  private CacheSegment<TTypeResolver, Dictionary<int, byte[]>> _progress;
  private CacheSegment<TTypeResolver, Dictionary<string, float>> _relationships;
  private CacheSegment<TTypeResolver, Dictionary<ProfessionType, Profession>> _professions;
  private CacheSegment<TTypeResolver, Dictionary<string, Dictionary<string, byte[]>>> _questData;
  private CacheSegment<TTypeResolver, Dictionary<StatType, float>> _statBonuses;
  private CacheSegment<TTypeResolver, Dictionary<string, MailData>> _mail;
  private PetItem _pet;
  private CacheSegment<TTypeResolver, Dictionary<short, InventoryItemData>> _bank;
  private IList<XPSource> _xpSources;
  private CacheSegment<TTypeResolver, Dictionary<short, EncylopediaData>> _encylopdieda;
  private CacheSegment<TTypeResolver, Dictionary<short, EncylopediaData>> _monsterEncylopedia;
  private CacheSegment<TTypeResolver, string> _birthdaySeason;
  private IList<KidClothingData> _kidClothingDatas;

  public override string characterName
  {
    get => this._characterName.Value;
    set => this._characterName.Value = value;
  }

  public override Dictionary<byte, string> styleData
  {
    get => this._styleData.Value;
    set => this._styleData.Value = value;
  }

  public override Dictionary<short, InventoryItemData> items
  {
    get => this._items.Value;
    set => this._items.Value = value;
  }

  public override bool male
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override SerializedVector2 position
  {
    get => this._position.Value;
    set => this._position.Value = value;
  }

  public override int sceneID
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 5, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 5, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override Dictionary<int, int> foodStats
  {
    get => this._foodStats.Value;
    set => this._foodStats.Value = value;
  }

  public override Dictionary<int, byte[]> progress
  {
    get => this._progress.Value;
    set => this._progress.Value = value;
  }

  public override byte race
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 8, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 8, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override Dictionary<string, float> relationships
  {
    get => this._relationships.Value;
    set => this._relationships.Value = value;
  }

  public override Dictionary<ProfessionType, Profession> professions
  {
    get => this._professions.Value;
    set => this._professions.Value = value;
  }

  public override Dictionary<string, Dictionary<string, byte[]>> questData
  {
    get => this._questData.Value;
    set => this._questData.Value = value;
  }

  public override Dictionary<StatType, float> statBonuses
  {
    get => this._statBonuses.Value;
    set => this._statBonuses.Value = value;
  }

  public override Dictionary<string, MailData> mail
  {
    get => this._mail.Value;
    set => this._mail.Value = value;
  }

  public override PetItem pet
  {
    get => this._pet;
    set
    {
      this.__tracker.Dirty();
      this._pet = value;
    }
  }

  public override byte characterIndex
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 15, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 15, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override float health
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 16 /*0x10*/, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 16 /*0x10*/, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override float mana
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 17, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 17, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int map
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 18, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 18, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override Dictionary<short, InventoryItemData> bank
  {
    get => this._bank.Value;
    set => this._bank.Value = value;
  }

  public override int profession
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 20, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 20, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override IList<XPSource> xpSources
  {
    get => this._xpSources;
    set
    {
      this.__tracker.Dirty();
      this._xpSources = value;
    }
  }

  public override Dictionary<short, EncylopediaData> encylopdieda
  {
    get => this._encylopdieda.Value;
    set => this._encylopdieda.Value = value;
  }

  public override Dictionary<short, EncylopediaData> monsterEncylopedia
  {
    get => this._monsterEncylopedia.Value;
    set => this._monsterEncylopedia.Value = value;
  }

  public override string birthdaySeason
  {
    get => this._birthdaySeason.Value;
    set => this._birthdaySeason.Value = value;
  }

  public override int birthdayDay
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 25, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 25, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override IList<KidClothingData> kidClothingDatas
  {
    get => this._kidClothingDatas;
    set
    {
      this.__tracker.Dirty();
      this._kidClothingDatas = value;
    }
  }

  public override Race ChildRace
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, Race>((ArraySegment<byte>) this.__originalBytes, 27, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, Race>((ArraySegment<byte>) this.__originalBytes, 27, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public CharacterDataObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 27, CharacterDataObjectSegment<TTypeResolver>.__elementSizes);
    this._characterName = new CacheSegment<TTypeResolver, string>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 0, this.__binaryLastIndex, this.__tracker));
    this._styleData = new CacheSegment<TTypeResolver, Dictionary<byte, string>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 1, this.__binaryLastIndex, this.__tracker));
    this._items = new CacheSegment<TTypeResolver, Dictionary<short, InventoryItemData>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 2, this.__binaryLastIndex, this.__tracker));
    this._position = new CacheSegment<TTypeResolver, SerializedVector2>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 4, this.__binaryLastIndex, this.__tracker));
    this._foodStats = new CacheSegment<TTypeResolver, Dictionary<int, int>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 6, this.__binaryLastIndex, this.__tracker));
    this._progress = new CacheSegment<TTypeResolver, Dictionary<int, byte[]>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 7, this.__binaryLastIndex, this.__tracker));
    this._relationships = new CacheSegment<TTypeResolver, Dictionary<string, float>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 9, this.__binaryLastIndex, this.__tracker));
    this._professions = new CacheSegment<TTypeResolver, Dictionary<ProfessionType, Profession>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 10, this.__binaryLastIndex, this.__tracker));
    this._questData = new CacheSegment<TTypeResolver, Dictionary<string, Dictionary<string, byte[]>>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 11, this.__binaryLastIndex, this.__tracker));
    this._statBonuses = new CacheSegment<TTypeResolver, Dictionary<StatType, float>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 12, this.__binaryLastIndex, this.__tracker));
    this._mail = new CacheSegment<TTypeResolver, Dictionary<string, MailData>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 13, this.__binaryLastIndex, this.__tracker));
    this._pet = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, PetItem>((ArraySegment<byte>) originalBytes, 14, this.__binaryLastIndex, this.__tracker);
    this._bank = new CacheSegment<TTypeResolver, Dictionary<short, InventoryItemData>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 19, this.__binaryLastIndex, this.__tracker));
    this._xpSources = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, IList<XPSource>>((ArraySegment<byte>) originalBytes, 21, this.__binaryLastIndex, this.__tracker);
    this._encylopdieda = new CacheSegment<TTypeResolver, Dictionary<short, EncylopediaData>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 22, this.__binaryLastIndex, this.__tracker));
    this._monsterEncylopedia = new CacheSegment<TTypeResolver, Dictionary<short, EncylopediaData>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 23, this.__binaryLastIndex, this.__tracker));
    this._birthdaySeason = new CacheSegment<TTypeResolver, string>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 24, this.__binaryLastIndex, this.__tracker));
    this._kidClothingDatas = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, IList<KidClothingData>>((ArraySegment<byte>) originalBytes, 26, this.__binaryLastIndex, this.__tracker);
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 120;
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, string>(ref targetBytes, startOffset, offset, 0, ref this._characterName);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<byte, string>>(ref targetBytes, startOffset, offset, 1, ref this._styleData);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<short, InventoryItemData>>(ref targetBytes, startOffset, offset, 2, ref this._items);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 3, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, SerializedVector2>(ref targetBytes, startOffset, offset, 4, ref this._position);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 5, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, int>>(ref targetBytes, startOffset, offset, 6, ref this._foodStats);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, byte[]>>(ref targetBytes, startOffset, offset, 7, ref this._progress);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, byte>(ref targetBytes, startOffset, offset, 8, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<string, float>>(ref targetBytes, startOffset, offset, 9, ref this._relationships);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<ProfessionType, Profession>>(ref targetBytes, startOffset, offset, 10, ref this._professions);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<string, Dictionary<string, byte[]>>>(ref targetBytes, startOffset, offset, 11, ref this._questData);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<StatType, float>>(ref targetBytes, startOffset, offset, 12, ref this._statBonuses);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<string, MailData>>(ref targetBytes, startOffset, offset, 13, ref this._mail);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, PetItem>(ref targetBytes, startOffset, offset, 14, this._pet);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, byte>(ref targetBytes, startOffset, offset, 15, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, float>(ref targetBytes, startOffset, offset, 16 /*0x10*/, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, float>(ref targetBytes, startOffset, offset, 17, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 18, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<short, InventoryItemData>>(ref targetBytes, startOffset, offset, 19, ref this._bank);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 20, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, IList<XPSource>>(ref targetBytes, startOffset, offset, 21, this._xpSources);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<short, EncylopediaData>>(ref targetBytes, startOffset, offset, 22, ref this._encylopdieda);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<short, EncylopediaData>>(ref targetBytes, startOffset, offset, 23, ref this._monsterEncylopedia);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, string>(ref targetBytes, startOffset, offset, 24, ref this._birthdaySeason);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 25, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, IList<KidClothingData>>(ref targetBytes, startOffset, offset, 26, this._kidClothingDatas);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, Race>(ref targetBytes, startOffset, offset, 27, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 27);
  }
}
