// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.CharacterDataFormatter`1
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

public class CharacterDataFormatter<TTypeResolver> : Formatter<TTypeResolver, CharacterData> where TTypeResolver : ITypeResolver, new()
{
  public virtual int? GetLength() => new int?();

  public override int Serialize(ref byte[] bytes, int offset, CharacterData value)
  {
    if (value is IZeroFormatterSegment formatterSegment)
      return formatterSegment.Serialize(ref bytes, offset);
    if (value == null)
    {
      BinaryUtil.WriteInt32(ref bytes, offset, -1);
      return 4;
    }
    int startOffset = offset;
    offset += 120;
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, string>(ref bytes, startOffset, offset, 0, value.characterName);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<byte, string>>(ref bytes, startOffset, offset, 1, value.styleData);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<short, InventoryItemData>>(ref bytes, startOffset, offset, 2, value.items);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 3, value.male);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, SerializedVector2>(ref bytes, startOffset, offset, 4, value.position);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 5, value.sceneID);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, int>>(ref bytes, startOffset, offset, 6, value.foodStats);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, byte[]>>(ref bytes, startOffset, offset, 7, value.progress);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, byte>(ref bytes, startOffset, offset, 8, value.race);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<string, float>>(ref bytes, startOffset, offset, 9, value.relationships);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<ProfessionType, Profession>>(ref bytes, startOffset, offset, 10, value.professions);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<string, Dictionary<string, byte[]>>>(ref bytes, startOffset, offset, 11, value.questData);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<StatType, float>>(ref bytes, startOffset, offset, 12, value.statBonuses);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<string, MailData>>(ref bytes, startOffset, offset, 13, value.mail);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, PetItem>(ref bytes, startOffset, offset, 14, value.pet);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, byte>(ref bytes, startOffset, offset, 15, value.characterIndex);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, float>(ref bytes, startOffset, offset, 16 /*0x10*/, value.health);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, float>(ref bytes, startOffset, offset, 17, value.mana);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 18, value.map);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<short, InventoryItemData>>(ref bytes, startOffset, offset, 19, value.bank);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 20, value.profession);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, IList<XPSource>>(ref bytes, startOffset, offset, 21, value.xpSources);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<short, EncylopediaData>>(ref bytes, startOffset, offset, 22, value.encylopdieda);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<short, EncylopediaData>>(ref bytes, startOffset, offset, 23, value.monsterEncylopedia);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, string>(ref bytes, startOffset, offset, 24, value.birthdaySeason);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 25, value.birthdayDay);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, IList<KidClothingData>>(ref bytes, startOffset, offset, 26, value.kidClothingDatas);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Race>(ref bytes, startOffset, offset, 27, value.ChildRace);
    return ObjectSegmentHelper.WriteSize(ref bytes, startOffset, offset, 27);
  }

  public override CharacterData Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = BinaryUtil.ReadInt32(ref bytes, offset);
    if (byteSize != -1)
      return (CharacterData) new CharacterDataObjectSegment<TTypeResolver>(tracker, new ArraySegment<byte>(bytes, offset, byteSize));
    byteSize = 4;
    return (CharacterData) null;
  }
}
