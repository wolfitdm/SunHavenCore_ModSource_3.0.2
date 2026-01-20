// Decompiled with JetBrains decompiler
// Type: Wish.CharacterData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using System.Buffers;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
public class CharacterData : IMemoryPackable<CharacterData>, IMemoryPackFormatterRegister
{
  public static 
  #nullable disable
  UnityAction<ProfessionType, float> onAddEXP;
  public static UnityAction<ProfessionType, int> onLevelUp;

  [Index(0)]
  public virtual string characterName { get; set; }

  [Index(1)]
  public virtual Dictionary<byte, string> styleData { get; set; } = new Dictionary<byte, string>();

  [IgnoreFormat]
  public Dictionary<byte, string> StyleData
  {
    get => this.styleData ?? (this.styleData = new Dictionary<byte, string>());
  }

  [Index(2)]
  public virtual Dictionary<short, InventoryItemData> items { get; set; }

  [IgnoreFormat]
  public Dictionary<short, InventoryItemData> Items
  {
    get => this.items ?? (this.items = new Dictionary<short, InventoryItemData>());
  }

  [Index(3)]
  public virtual bool male { get; set; } = true;

  [Index(4)]
  public virtual SerializedVector2 position { get; set; }

  [Index(5)]
  public virtual int sceneID { get; set; }

  [Index(6)]
  public virtual Dictionary<int, int> foodStats { get; set; } = new Dictionary<int, int>();

  [IgnoreFormat]
  public Dictionary<int, int> FoodStats
  {
    get => this.foodStats ?? (this.foodStats = new Dictionary<int, int>());
  }

  [Index(7)]
  public virtual Dictionary<int, byte[]> progress { get; set; } = new Dictionary<int, byte[]>();

  [Index(8)]
  public virtual byte race { get; set; }

  [Index(9)]
  public virtual Dictionary<string, float> relationships { get; set; } = new Dictionary<string, float>();

  [IgnoreFormat]
  public Dictionary<int, byte[]> Progress
  {
    get => this.progress ?? (this.progress = new Dictionary<int, byte[]>());
  }

  [IgnoreFormat]
  public Dictionary<string, float> Relationships
  {
    get => this.relationships ?? (this.relationships = new Dictionary<string, float>());
  }

  [Index(10)]
  public virtual Dictionary<ProfessionType, Profession> professions { get; set; } = new Dictionary<ProfessionType, Profession>();

  [IgnoreFormat]
  public Dictionary<ProfessionType, Profession> Professions
  {
    get => this.professions ?? (this.professions = new Dictionary<ProfessionType, Profession>());
  }

  public void AddExp(ProfessionType professionType, float amount)
  {
    this.Professions[professionType].experience += amount;
    int level = this.Professions[professionType].level;
    int levelFromExp = Profession.GetLevelFromExp(this.Professions[professionType].experience);
    this.Professions[professionType].level = levelFromExp;
    if (level != levelFromExp && levelFromExp > level)
    {
      UnityAction<ProfessionType, int> onLevelUp = CharacterData.onLevelUp;
      if (onLevelUp != null)
        onLevelUp(professionType, levelFromExp);
    }
    UnityAction<ProfessionType, float> onAddExp = CharacterData.onAddEXP;
    if (onAddExp == null)
      return;
    onAddExp(professionType, amount);
  }

  public string StyleDataAsString()
  {
    string str1 = "";
    for (byte key = 0; (int) key < this.StyleData.Count; ++key)
    {
      string str2 = this.StyleData[key];
      str1 = !(str2 == "") ? $"{str1}{str2}+" : str1 + "null ";
    }
    return str1;
  }

  [Index(11)]
  public virtual Dictionary<string, Dictionary<string, byte[]>> questData { get; set; }

  [IgnoreFormat]
  public Dictionary<string, Dictionary<string, byte[]>> QuestData
  {
    get
    {
      return this.questData ?? (this.questData = new Dictionary<string, Dictionary<string, byte[]>>());
    }
  }

  [Index(12)]
  public virtual Dictionary<StatType, float> statBonuses { get; set; } = new Dictionary<StatType, float>();

  [IgnoreFormat]
  public Dictionary<StatType, float> StatBonuses
  {
    get => this.statBonuses ?? (this.statBonuses = new Dictionary<StatType, float>());
  }

  public void AddStatBonus(StatType stat, float statIncrease)
  {
    this.StatBonuses[stat] = !this.StatBonuses.ContainsKey(stat) ? statIncrease : SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.StatBonuses[stat] + statIncrease;
    if (!(bool) (Object) Player.Instance)
      return;
    if ((double) statIncrease > 0.0)
      SingletonBehaviour<NotificationStack>.Instance.SendStatNotification(statIncrease, stat, 0);
    else
      SingletonBehaviour<NotificationStack>.Instance.SendStatNotification(statIncrease, stat, 0, true);
    if (stat != StatType.Mana)
      return;
    ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.manaGainParticles, Player.Instance.Graphics.position, 3f, Player.Instance.Graphics);
  }

  [Index(13)]
  public virtual Dictionary<string, MailData> mail { get; set; } = new Dictionary<string, MailData>();

  [IgnoreFormat]
  public Dictionary<string, MailData> Mail
  {
    get => this.mail ?? (this.mail = new Dictionary<string, MailData>());
  }

  [Index(14)]
  public virtual PetItem pet { get; set; }

  [Index(15)]
  public virtual byte characterIndex { get; set; }

  [Index(16 /*0x10*/)]
  public virtual float health { get; set; }

  [Index(17)]
  public virtual float mana { get; set; }

  [Index(18)]
  public virtual int map { get; set; }

  [Index(19)]
  public virtual Dictionary<short, InventoryItemData> bank { get; set; }

  [IgnoreFormat]
  public Dictionary<short, InventoryItemData> Bank
  {
    get => this.bank ?? (this.bank = new Dictionary<short, InventoryItemData>());
  }

  [Index(20)]
  public virtual int profession { get; set; }

  [Index(21)]
  public virtual IList<XPSource> xpSources { get; set; }

  [IgnoreFormat]
  public IList<XPSource> XpSources
  {
    get => this.xpSources ?? (this.xpSources = (IList<XPSource>) new List<XPSource>());
  }

  [Index(22)]
  public virtual Dictionary<short, EncylopediaData> encylopdieda { get; set; }

  [IgnoreFormat]
  public Dictionary<short, EncylopediaData> Encylopdeia
  {
    get => this.encylopdieda ?? (this.encylopdieda = new Dictionary<short, EncylopediaData>());
  }

  [Index(23)]
  public virtual Dictionary<short, EncylopediaData> monsterEncylopedia { get; set; }

  [IgnoreFormat]
  public Dictionary<short, EncylopediaData> MonsterEncylopedia
  {
    get
    {
      return this.monsterEncylopedia ?? (this.monsterEncylopedia = new Dictionary<short, EncylopediaData>());
    }
  }

  [Index(24)]
  public virtual string birthdaySeason { get; set; }

  [Index(25)]
  public virtual int birthdayDay { get; set; } = -1;

  [IgnoreFormat]
  public string BirthdaySeason
  {
    get
    {
      string birthdaySeason = this.birthdaySeason;
      if (birthdaySeason != null)
        return birthdaySeason;
      return this.birthdaySeason = ((IList<string>) new string[4]
      {
        "Spring",
        "Summer",
        "Fall",
        "Winter"
      }).RandomItem<string>();
    }
    set => this.birthdaySeason = value;
  }

  [IgnoreFormat]
  public int BirthdayDay
  {
    get
    {
      if (this.birthdayDay <= 0)
        this.birthdayDay = ((IList<int>) new int[26]
        {
          1,
          2,
          3,
          4,
          5,
          6,
          7,
          8,
          9,
          10,
          11,
          12,
          13,
          15,
          16 /*0x10*/,
          17,
          18,
          19,
          20,
          21,
          22,
          23,
          24,
          25,
          26,
          27
        }).RandomItem<int>();
      return this.birthdayDay;
    }
    set => this.birthdayDay = value;
  }

  [Index(26)]
  public virtual IList<KidClothingData> kidClothingDatas { get; set; }

  [IgnoreFormat]
  public IList<KidClothingData> KidClothingDatas
  {
    get
    {
      return this.kidClothingDatas ?? (this.kidClothingDatas = (IList<KidClothingData>) new List<KidClothingData>());
    }
  }

  [Index(27)]
  public virtual Race ChildRace { get; set; }

  static CharacterData() => CharacterData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<CharacterData>())
      MemoryPackFormatterProvider.Register<CharacterData>((MemoryPackFormatter<CharacterData>) new CharacterData.CharacterDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<CharacterData[]>())
      MemoryPackFormatterProvider.Register<CharacterData[]>((MemoryPackFormatter<CharacterData[]>) new ArrayFormatter<CharacterData>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<byte, string>>())
      MemoryPackFormatterProvider.Register<Dictionary<byte, string>>((MemoryPackFormatter<Dictionary<byte, string>>) new DictionaryFormatter<byte, string>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<short, InventoryItemData>>())
      MemoryPackFormatterProvider.Register<Dictionary<short, InventoryItemData>>((MemoryPackFormatter<Dictionary<short, InventoryItemData>>) new DictionaryFormatter<short, InventoryItemData>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, int>>())
      MemoryPackFormatterProvider.Register<Dictionary<int, int>>((MemoryPackFormatter<Dictionary<int, int>>) new DictionaryFormatter<int, int>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, byte[]>>())
      MemoryPackFormatterProvider.Register<Dictionary<int, byte[]>>((MemoryPackFormatter<Dictionary<int, byte[]>>) new DictionaryFormatter<int, byte[]>());
    if (!MemoryPackFormatterProvider.IsRegistered<byte[]>())
      MemoryPackFormatterProvider.Register<byte[]>((MemoryPackFormatter<byte[]>) new ArrayFormatter<byte>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, float>>())
      MemoryPackFormatterProvider.Register<Dictionary<string, float>>((MemoryPackFormatter<Dictionary<string, float>>) new DictionaryFormatter<string, float>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<ProfessionType, Profession>>())
      MemoryPackFormatterProvider.Register<Dictionary<ProfessionType, Profession>>((MemoryPackFormatter<Dictionary<ProfessionType, Profession>>) new DictionaryFormatter<ProfessionType, Profession>());
    if (!MemoryPackFormatterProvider.IsRegistered<ProfessionType>())
      MemoryPackFormatterProvider.Register<ProfessionType>((MemoryPackFormatter<ProfessionType>) new UnmanagedFormatter<ProfessionType>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, Dictionary<string, byte[]>>>())
      MemoryPackFormatterProvider.Register<Dictionary<string, Dictionary<string, byte[]>>>((MemoryPackFormatter<Dictionary<string, Dictionary<string, byte[]>>>) new DictionaryFormatter<string, Dictionary<string, byte[]>>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, byte[]>>())
      MemoryPackFormatterProvider.Register<Dictionary<string, byte[]>>((MemoryPackFormatter<Dictionary<string, byte[]>>) new DictionaryFormatter<string, byte[]>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<StatType, float>>())
      MemoryPackFormatterProvider.Register<Dictionary<StatType, float>>((MemoryPackFormatter<Dictionary<StatType, float>>) new DictionaryFormatter<StatType, float>());
    if (!MemoryPackFormatterProvider.IsRegistered<StatType>())
      MemoryPackFormatterProvider.Register<StatType>((MemoryPackFormatter<StatType>) new UnmanagedFormatter<StatType>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, MailData>>())
      MemoryPackFormatterProvider.Register<Dictionary<string, MailData>>((MemoryPackFormatter<Dictionary<string, MailData>>) new DictionaryFormatter<string, MailData>());
    if (!MemoryPackFormatterProvider.IsRegistered<IList<XPSource>>())
      MemoryPackFormatterProvider.Register<IList<XPSource>>((MemoryPackFormatter<IList<XPSource>>) new InterfaceListFormatter<XPSource>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<short, EncylopediaData>>())
      MemoryPackFormatterProvider.Register<Dictionary<short, EncylopediaData>>((MemoryPackFormatter<Dictionary<short, EncylopediaData>>) new DictionaryFormatter<short, EncylopediaData>());
    if (!MemoryPackFormatterProvider.IsRegistered<IList<KidClothingData>>())
      MemoryPackFormatterProvider.Register<IList<KidClothingData>>((MemoryPackFormatter<IList<KidClothingData>>) new InterfaceListFormatter<KidClothingData>());
    if (MemoryPackFormatterProvider.IsRegistered<Race>())
      return;
    MemoryPackFormatterProvider.Register<Race>((MemoryPackFormatter<Race>) new UnmanagedFormatter<Race>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref CharacterData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 44);
      writer.WriteString(value.characterName);
      ref MemoryPackWriter<TBufferWriter> local1 = ref writer;
      Dictionary<byte, string> styleData = value.styleData;
      ref Dictionary<byte, string> local2 = ref styleData;
      local1.WriteValue<Dictionary<byte, string>>(in local2);
      ref MemoryPackWriter<TBufferWriter> local3 = ref writer;
      styleData = value.StyleData;
      ref Dictionary<byte, string> local4 = ref styleData;
      local3.WriteValue<Dictionary<byte, string>>(in local4);
      ref MemoryPackWriter<TBufferWriter> local5 = ref writer;
      Dictionary<short, InventoryItemData> dictionary1 = value.items;
      ref Dictionary<short, InventoryItemData> local6 = ref dictionary1;
      local5.WriteValue<Dictionary<short, InventoryItemData>>(in local6);
      ref MemoryPackWriter<TBufferWriter> local7 = ref writer;
      dictionary1 = value.Items;
      ref Dictionary<short, InventoryItemData> local8 = ref dictionary1;
      local7.WriteValue<Dictionary<short, InventoryItemData>>(in local8);
      writer.WriteUnmanaged<bool, SerializedVector2, int>(value.male, value.position, value.sceneID);
      ref MemoryPackWriter<TBufferWriter> local9 = ref writer;
      Dictionary<int, int> foodStats = value.foodStats;
      ref Dictionary<int, int> local10 = ref foodStats;
      local9.WriteValue<Dictionary<int, int>>(in local10);
      ref MemoryPackWriter<TBufferWriter> local11 = ref writer;
      foodStats = value.FoodStats;
      ref Dictionary<int, int> local12 = ref foodStats;
      local11.WriteValue<Dictionary<int, int>>(in local12);
      ref MemoryPackWriter<TBufferWriter> local13 = ref writer;
      Dictionary<int, byte[]> progress = value.progress;
      ref Dictionary<int, byte[]> local14 = ref progress;
      local13.WriteValue<Dictionary<int, byte[]>>(in local14);
      ref MemoryPackWriter<TBufferWriter> local15 = ref writer;
      byte num1 = value.race;
      ref byte local16 = ref num1;
      local15.WriteUnmanaged<byte>(in local16);
      ref MemoryPackWriter<TBufferWriter> local17 = ref writer;
      Dictionary<string, float> relationships = value.relationships;
      ref Dictionary<string, float> local18 = ref relationships;
      local17.WriteValue<Dictionary<string, float>>(in local18);
      ref MemoryPackWriter<TBufferWriter> local19 = ref writer;
      progress = value.Progress;
      ref Dictionary<int, byte[]> local20 = ref progress;
      local19.WriteValue<Dictionary<int, byte[]>>(in local20);
      ref MemoryPackWriter<TBufferWriter> local21 = ref writer;
      relationships = value.Relationships;
      ref Dictionary<string, float> local22 = ref relationships;
      local21.WriteValue<Dictionary<string, float>>(in local22);
      ref MemoryPackWriter<TBufferWriter> local23 = ref writer;
      Dictionary<ProfessionType, Profession> professions = value.professions;
      ref Dictionary<ProfessionType, Profession> local24 = ref professions;
      local23.WriteValue<Dictionary<ProfessionType, Profession>>(in local24);
      ref MemoryPackWriter<TBufferWriter> local25 = ref writer;
      professions = value.Professions;
      ref Dictionary<ProfessionType, Profession> local26 = ref professions;
      local25.WriteValue<Dictionary<ProfessionType, Profession>>(in local26);
      ref MemoryPackWriter<TBufferWriter> local27 = ref writer;
      Dictionary<string, Dictionary<string, byte[]>> questData = value.questData;
      ref Dictionary<string, Dictionary<string, byte[]>> local28 = ref questData;
      local27.WriteValue<Dictionary<string, Dictionary<string, byte[]>>>(in local28);
      ref MemoryPackWriter<TBufferWriter> local29 = ref writer;
      questData = value.QuestData;
      ref Dictionary<string, Dictionary<string, byte[]>> local30 = ref questData;
      local29.WriteValue<Dictionary<string, Dictionary<string, byte[]>>>(in local30);
      ref MemoryPackWriter<TBufferWriter> local31 = ref writer;
      Dictionary<StatType, float> statBonuses = value.statBonuses;
      ref Dictionary<StatType, float> local32 = ref statBonuses;
      local31.WriteValue<Dictionary<StatType, float>>(in local32);
      ref MemoryPackWriter<TBufferWriter> local33 = ref writer;
      statBonuses = value.StatBonuses;
      ref Dictionary<StatType, float> local34 = ref statBonuses;
      local33.WriteValue<Dictionary<StatType, float>>(in local34);
      ref MemoryPackWriter<TBufferWriter> local35 = ref writer;
      Dictionary<string, MailData> mail = value.mail;
      ref Dictionary<string, MailData> local36 = ref mail;
      local35.WriteValue<Dictionary<string, MailData>>(in local36);
      ref MemoryPackWriter<TBufferWriter> local37 = ref writer;
      mail = value.Mail;
      ref Dictionary<string, MailData> local38 = ref mail;
      local37.WriteValue<Dictionary<string, MailData>>(in local38);
      writer.WritePackable<PetItem>(value.pet);
      ref MemoryPackWriter<TBufferWriter> local39 = ref writer;
      num1 = value.characterIndex;
      ref byte local40 = ref num1;
      // ISSUE: explicit reference operation
      ref float local41 = @value.health;
      // ISSUE: explicit reference operation
      ref float local42 = @value.mana;
      // ISSUE: explicit reference operation
      ref int local43 = @value.map;
      local39.WriteUnmanaged<byte, float, float, int>(in local40, in local41, in local42, in local43);
      ref MemoryPackWriter<TBufferWriter> local44 = ref writer;
      dictionary1 = value.bank;
      ref Dictionary<short, InventoryItemData> local45 = ref dictionary1;
      local44.WriteValue<Dictionary<short, InventoryItemData>>(in local45);
      ref MemoryPackWriter<TBufferWriter> local46 = ref writer;
      dictionary1 = value.Bank;
      ref Dictionary<short, InventoryItemData> local47 = ref dictionary1;
      local46.WriteValue<Dictionary<short, InventoryItemData>>(in local47);
      ref MemoryPackWriter<TBufferWriter> local48 = ref writer;
      int num2 = value.profession;
      ref int local49 = ref num2;
      local48.WriteUnmanaged<int>(in local49);
      ref MemoryPackWriter<TBufferWriter> local50 = ref writer;
      IList<XPSource> xpSources = value.xpSources;
      ref IList<XPSource> local51 = ref xpSources;
      local50.WriteValue<IList<XPSource>>(in local51);
      ref MemoryPackWriter<TBufferWriter> local52 = ref writer;
      xpSources = value.XpSources;
      ref IList<XPSource> local53 = ref xpSources;
      local52.WriteValue<IList<XPSource>>(in local53);
      ref MemoryPackWriter<TBufferWriter> local54 = ref writer;
      Dictionary<short, EncylopediaData> dictionary2 = value.encylopdieda;
      ref Dictionary<short, EncylopediaData> local55 = ref dictionary2;
      local54.WriteValue<Dictionary<short, EncylopediaData>>(in local55);
      ref MemoryPackWriter<TBufferWriter> local56 = ref writer;
      dictionary2 = value.Encylopdeia;
      ref Dictionary<short, EncylopediaData> local57 = ref dictionary2;
      local56.WriteValue<Dictionary<short, EncylopediaData>>(in local57);
      ref MemoryPackWriter<TBufferWriter> local58 = ref writer;
      dictionary2 = value.monsterEncylopedia;
      ref Dictionary<short, EncylopediaData> local59 = ref dictionary2;
      local58.WriteValue<Dictionary<short, EncylopediaData>>(in local59);
      ref MemoryPackWriter<TBufferWriter> local60 = ref writer;
      dictionary2 = value.MonsterEncylopedia;
      ref Dictionary<short, EncylopediaData> local61 = ref dictionary2;
      local60.WriteValue<Dictionary<short, EncylopediaData>>(in local61);
      writer.WriteString(value.birthdaySeason);
      ref MemoryPackWriter<TBufferWriter> local62 = ref writer;
      num2 = value.birthdayDay;
      ref int local63 = ref num2;
      local62.WriteUnmanaged<int>(in local63);
      writer.WriteString(value.BirthdaySeason);
      ref MemoryPackWriter<TBufferWriter> local64 = ref writer;
      num2 = value.BirthdayDay;
      ref int local65 = ref num2;
      local64.WriteUnmanaged<int>(in local65);
      ref MemoryPackWriter<TBufferWriter> local66 = ref writer;
      IList<KidClothingData> kidClothingDatas = value.kidClothingDatas;
      ref IList<KidClothingData> local67 = ref kidClothingDatas;
      local66.WriteValue<IList<KidClothingData>>(in local67);
      ref MemoryPackWriter<TBufferWriter> local68 = ref writer;
      kidClothingDatas = value.KidClothingDatas;
      ref IList<KidClothingData> local69 = ref kidClothingDatas;
      local68.WriteValue<IList<KidClothingData>>(in local69);
      writer.WriteUnmanaged<Race>(value.ChildRace);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref CharacterData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (CharacterData) null;
    }
    else
    {
      string str1;
      Dictionary<byte, string> dictionary1;
      Dictionary<short, InventoryItemData> dictionary2;
      bool flag;
      SerializedVector2 serializedVector2;
      int num1;
      Dictionary<int, int> dictionary3;
      Dictionary<int, byte[]> dictionary4;
      byte num2;
      Dictionary<string, float> dictionary5;
      Dictionary<ProfessionType, Profession> dictionary6;
      Dictionary<string, Dictionary<string, byte[]>> dictionary7;
      Dictionary<StatType, float> dictionary8;
      Dictionary<string, MailData> dictionary9;
      PetItem petItem;
      byte num3;
      float num4;
      float num5;
      int num6;
      Dictionary<short, InventoryItemData> dictionary10;
      int num7;
      IList<XPSource> xpSourceList1;
      Dictionary<short, EncylopediaData> dictionary11;
      Dictionary<short, EncylopediaData> dictionary12;
      string str2;
      int num8;
      string str3;
      int num9;
      IList<KidClothingData> kidClothingDataList1;
      Race race;
      if (memberCount == (byte) 44)
      {
        if (value == null)
        {
          str1 = reader.ReadString();
          dictionary1 = reader.ReadValue<Dictionary<byte, string>>();
          reader.ReadValue<Dictionary<byte, string>>();
          dictionary2 = reader.ReadValue<Dictionary<short, InventoryItemData>>();
          reader.ReadValue<Dictionary<short, InventoryItemData>>();
          reader.ReadUnmanaged<bool, SerializedVector2, int>(out flag, out serializedVector2, out num1);
          dictionary3 = reader.ReadValue<Dictionary<int, int>>();
          reader.ReadValue<Dictionary<int, int>>();
          dictionary4 = reader.ReadValue<Dictionary<int, byte[]>>();
          reader.ReadUnmanaged<byte>(out num2);
          dictionary5 = reader.ReadValue<Dictionary<string, float>>();
          reader.ReadValue<Dictionary<int, byte[]>>();
          reader.ReadValue<Dictionary<string, float>>();
          dictionary6 = reader.ReadValue<Dictionary<ProfessionType, Profession>>();
          reader.ReadValue<Dictionary<ProfessionType, Profession>>();
          dictionary7 = reader.ReadValue<Dictionary<string, Dictionary<string, byte[]>>>();
          reader.ReadValue<Dictionary<string, Dictionary<string, byte[]>>>();
          dictionary8 = reader.ReadValue<Dictionary<StatType, float>>();
          reader.ReadValue<Dictionary<StatType, float>>();
          dictionary9 = reader.ReadValue<Dictionary<string, MailData>>();
          reader.ReadValue<Dictionary<string, MailData>>();
          petItem = reader.ReadPackable<PetItem>();
          reader.ReadUnmanaged<byte, float, float, int>(out num3, out num4, out num5, out num6);
          dictionary10 = reader.ReadValue<Dictionary<short, InventoryItemData>>();
          reader.ReadValue<Dictionary<short, InventoryItemData>>();
          reader.ReadUnmanaged<int>(out num7);
          xpSourceList1 = reader.ReadValue<IList<XPSource>>();
          reader.ReadValue<IList<XPSource>>();
          dictionary11 = reader.ReadValue<Dictionary<short, EncylopediaData>>();
          reader.ReadValue<Dictionary<short, EncylopediaData>>();
          dictionary12 = reader.ReadValue<Dictionary<short, EncylopediaData>>();
          reader.ReadValue<Dictionary<short, EncylopediaData>>();
          str2 = reader.ReadString();
          reader.ReadUnmanaged<int>(out num8);
          str3 = reader.ReadString();
          reader.ReadUnmanaged<int>(out num9);
          kidClothingDataList1 = reader.ReadValue<IList<KidClothingData>>();
          reader.ReadValue<IList<KidClothingData>>();
          reader.ReadUnmanaged<Race>(out race);
          goto label_58;
        }
        string characterName = value.characterName;
        dictionary1 = value.styleData;
        Dictionary<byte, string> styleData = value.StyleData;
        dictionary2 = value.items;
        Dictionary<short, InventoryItemData> items = value.Items;
        flag = value.male;
        serializedVector2 = value.position;
        num1 = value.sceneID;
        dictionary3 = value.foodStats;
        Dictionary<int, int> foodStats = value.FoodStats;
        dictionary4 = value.progress;
        num2 = value.race;
        dictionary5 = value.relationships;
        Dictionary<int, byte[]> progress = value.Progress;
        Dictionary<string, float> relationships = value.Relationships;
        dictionary6 = value.professions;
        Dictionary<ProfessionType, Profession> professions = value.Professions;
        dictionary7 = value.questData;
        Dictionary<string, Dictionary<string, byte[]>> questData = value.QuestData;
        dictionary8 = value.statBonuses;
        Dictionary<StatType, float> statBonuses = value.StatBonuses;
        dictionary9 = value.mail;
        Dictionary<string, MailData> mail = value.Mail;
        petItem = value.pet;
        num3 = value.characterIndex;
        num4 = value.health;
        num5 = value.mana;
        num6 = value.map;
        dictionary10 = value.bank;
        Dictionary<short, InventoryItemData> bank = value.Bank;
        num7 = value.profession;
        xpSourceList1 = value.xpSources;
        IList<XPSource> xpSources = value.XpSources;
        dictionary11 = value.encylopdieda;
        Dictionary<short, EncylopediaData> encylopdeia = value.Encylopdeia;
        dictionary12 = value.monsterEncylopedia;
        Dictionary<short, EncylopediaData> monsterEncylopedia = value.MonsterEncylopedia;
        string birthdaySeason1 = value.birthdaySeason;
        num8 = value.birthdayDay;
        string birthdaySeason2 = value.BirthdaySeason;
        num9 = value.BirthdayDay;
        kidClothingDataList1 = value.kidClothingDatas;
        IList<KidClothingData> kidClothingDatas = value.KidClothingDatas;
        race = value.ChildRace;
        str1 = reader.ReadString();
        reader.ReadValue<Dictionary<byte, string>>(ref dictionary1);
        reader.ReadValue<Dictionary<byte, string>>(ref styleData);
        reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary2);
        reader.ReadValue<Dictionary<short, InventoryItemData>>(ref items);
        reader.ReadUnmanaged<bool>(out flag);
        reader.ReadUnmanaged<SerializedVector2>(out serializedVector2);
        reader.ReadUnmanaged<int>(out num1);
        reader.ReadValue<Dictionary<int, int>>(ref dictionary3);
        reader.ReadValue<Dictionary<int, int>>(ref foodStats);
        reader.ReadValue<Dictionary<int, byte[]>>(ref dictionary4);
        reader.ReadUnmanaged<byte>(out num2);
        reader.ReadValue<Dictionary<string, float>>(ref dictionary5);
        reader.ReadValue<Dictionary<int, byte[]>>(ref progress);
        reader.ReadValue<Dictionary<string, float>>(ref relationships);
        reader.ReadValue<Dictionary<ProfessionType, Profession>>(ref dictionary6);
        reader.ReadValue<Dictionary<ProfessionType, Profession>>(ref professions);
        reader.ReadValue<Dictionary<string, Dictionary<string, byte[]>>>(ref dictionary7);
        reader.ReadValue<Dictionary<string, Dictionary<string, byte[]>>>(ref questData);
        reader.ReadValue<Dictionary<StatType, float>>(ref dictionary8);
        reader.ReadValue<Dictionary<StatType, float>>(ref statBonuses);
        reader.ReadValue<Dictionary<string, MailData>>(ref dictionary9);
        reader.ReadValue<Dictionary<string, MailData>>(ref mail);
        reader.ReadPackable<PetItem>(ref petItem);
        reader.ReadUnmanaged<byte>(out num3);
        reader.ReadUnmanaged<float>(out num4);
        reader.ReadUnmanaged<float>(out num5);
        reader.ReadUnmanaged<int>(out num6);
        reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary10);
        reader.ReadValue<Dictionary<short, InventoryItemData>>(ref bank);
        reader.ReadUnmanaged<int>(out num7);
        reader.ReadValue<IList<XPSource>>(ref xpSourceList1);
        reader.ReadValue<IList<XPSource>>(ref xpSources);
        reader.ReadValue<Dictionary<short, EncylopediaData>>(ref dictionary11);
        reader.ReadValue<Dictionary<short, EncylopediaData>>(ref encylopdeia);
        reader.ReadValue<Dictionary<short, EncylopediaData>>(ref dictionary12);
        reader.ReadValue<Dictionary<short, EncylopediaData>>(ref monsterEncylopedia);
        str2 = reader.ReadString();
        reader.ReadUnmanaged<int>(out num8);
        str3 = reader.ReadString();
        reader.ReadUnmanaged<int>(out num9);
        reader.ReadValue<IList<KidClothingData>>(ref kidClothingDataList1);
        reader.ReadValue<IList<KidClothingData>>(ref kidClothingDatas);
        reader.ReadUnmanaged<Race>(out race);
      }
      else
      {
        if (memberCount > (byte) 44)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (CharacterData), (byte) 44, memberCount);
          return;
        }
        Dictionary<byte, string> dictionary13;
        Dictionary<short, InventoryItemData> dictionary14;
        Dictionary<int, int> dictionary15;
        Dictionary<int, byte[]> dictionary16;
        Dictionary<string, float> dictionary17;
        Dictionary<ProfessionType, Profession> dictionary18;
        Dictionary<string, Dictionary<string, byte[]>> dictionary19;
        Dictionary<StatType, float> dictionary20;
        Dictionary<string, MailData> dictionary21;
        Dictionary<short, InventoryItemData> dictionary22;
        IList<XPSource> xpSourceList2;
        Dictionary<short, EncylopediaData> dictionary23;
        Dictionary<short, EncylopediaData> dictionary24;
        IList<KidClothingData> kidClothingDataList2;
        if (value == null)
        {
          str1 = (string) null;
          dictionary1 = (Dictionary<byte, string>) null;
          dictionary13 = (Dictionary<byte, string>) null;
          dictionary2 = (Dictionary<short, InventoryItemData>) null;
          dictionary14 = (Dictionary<short, InventoryItemData>) null;
          flag = false;
          serializedVector2 = new SerializedVector2();
          num1 = 0;
          dictionary3 = (Dictionary<int, int>) null;
          dictionary15 = (Dictionary<int, int>) null;
          dictionary4 = (Dictionary<int, byte[]>) null;
          num2 = (byte) 0;
          dictionary5 = (Dictionary<string, float>) null;
          dictionary16 = (Dictionary<int, byte[]>) null;
          dictionary17 = (Dictionary<string, float>) null;
          dictionary6 = (Dictionary<ProfessionType, Profession>) null;
          dictionary18 = (Dictionary<ProfessionType, Profession>) null;
          dictionary7 = (Dictionary<string, Dictionary<string, byte[]>>) null;
          dictionary19 = (Dictionary<string, Dictionary<string, byte[]>>) null;
          dictionary8 = (Dictionary<StatType, float>) null;
          dictionary20 = (Dictionary<StatType, float>) null;
          dictionary9 = (Dictionary<string, MailData>) null;
          dictionary21 = (Dictionary<string, MailData>) null;
          petItem = (PetItem) null;
          num3 = (byte) 0;
          num4 = 0.0f;
          num5 = 0.0f;
          num6 = 0;
          dictionary10 = (Dictionary<short, InventoryItemData>) null;
          dictionary22 = (Dictionary<short, InventoryItemData>) null;
          num7 = 0;
          xpSourceList1 = (IList<XPSource>) null;
          xpSourceList2 = (IList<XPSource>) null;
          dictionary11 = (Dictionary<short, EncylopediaData>) null;
          dictionary23 = (Dictionary<short, EncylopediaData>) null;
          dictionary12 = (Dictionary<short, EncylopediaData>) null;
          dictionary24 = (Dictionary<short, EncylopediaData>) null;
          str2 = (string) null;
          num8 = 0;
          str3 = (string) null;
          num9 = 0;
          kidClothingDataList1 = (IList<KidClothingData>) null;
          kidClothingDataList2 = (IList<KidClothingData>) null;
          race = Race.Human;
        }
        else
        {
          str1 = value.characterName;
          dictionary1 = value.styleData;
          dictionary13 = value.StyleData;
          dictionary2 = value.items;
          dictionary14 = value.Items;
          flag = value.male;
          serializedVector2 = value.position;
          num1 = value.sceneID;
          dictionary3 = value.foodStats;
          dictionary15 = value.FoodStats;
          dictionary4 = value.progress;
          num2 = value.race;
          dictionary5 = value.relationships;
          dictionary16 = value.Progress;
          dictionary17 = value.Relationships;
          dictionary6 = value.professions;
          dictionary18 = value.Professions;
          dictionary7 = value.questData;
          dictionary19 = value.QuestData;
          dictionary8 = value.statBonuses;
          dictionary20 = value.StatBonuses;
          dictionary9 = value.mail;
          dictionary21 = value.Mail;
          petItem = value.pet;
          num3 = value.characterIndex;
          num4 = value.health;
          num5 = value.mana;
          num6 = value.map;
          dictionary10 = value.bank;
          dictionary22 = value.Bank;
          num7 = value.profession;
          xpSourceList1 = value.xpSources;
          xpSourceList2 = value.XpSources;
          dictionary11 = value.encylopdieda;
          dictionary23 = value.Encylopdeia;
          dictionary12 = value.monsterEncylopedia;
          dictionary24 = value.MonsterEncylopedia;
          str2 = value.birthdaySeason;
          num8 = value.birthdayDay;
          str3 = value.BirthdaySeason;
          num9 = value.BirthdayDay;
          kidClothingDataList1 = value.kidClothingDatas;
          kidClothingDataList2 = value.KidClothingDatas;
          race = value.ChildRace;
        }
        if (memberCount != (byte) 0)
        {
          str1 = reader.ReadString();
          if (memberCount != (byte) 1)
          {
            reader.ReadValue<Dictionary<byte, string>>(ref dictionary1);
            if (memberCount != (byte) 2)
            {
              reader.ReadValue<Dictionary<byte, string>>(ref dictionary13);
              if (memberCount != (byte) 3)
              {
                reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary2);
                if (memberCount != (byte) 4)
                {
                  reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary14);
                  if (memberCount != (byte) 5)
                  {
                    reader.ReadUnmanaged<bool>(out flag);
                    if (memberCount != (byte) 6)
                    {
                      reader.ReadUnmanaged<SerializedVector2>(out serializedVector2);
                      if (memberCount != (byte) 7)
                      {
                        reader.ReadUnmanaged<int>(out num1);
                        if (memberCount != (byte) 8)
                        {
                          reader.ReadValue<Dictionary<int, int>>(ref dictionary3);
                          if (memberCount != (byte) 9)
                          {
                            reader.ReadValue<Dictionary<int, int>>(ref dictionary15);
                            if (memberCount != (byte) 10)
                            {
                              reader.ReadValue<Dictionary<int, byte[]>>(ref dictionary4);
                              if (memberCount != (byte) 11)
                              {
                                reader.ReadUnmanaged<byte>(out num2);
                                if (memberCount != (byte) 12)
                                {
                                  reader.ReadValue<Dictionary<string, float>>(ref dictionary5);
                                  if (memberCount != (byte) 13)
                                  {
                                    reader.ReadValue<Dictionary<int, byte[]>>(ref dictionary16);
                                    if (memberCount != (byte) 14)
                                    {
                                      reader.ReadValue<Dictionary<string, float>>(ref dictionary17);
                                      if (memberCount != (byte) 15)
                                      {
                                        reader.ReadValue<Dictionary<ProfessionType, Profession>>(ref dictionary6);
                                        if (memberCount != (byte) 16 /*0x10*/)
                                        {
                                          reader.ReadValue<Dictionary<ProfessionType, Profession>>(ref dictionary18);
                                          if (memberCount != (byte) 17)
                                          {
                                            reader.ReadValue<Dictionary<string, Dictionary<string, byte[]>>>(ref dictionary7);
                                            if (memberCount != (byte) 18)
                                            {
                                              reader.ReadValue<Dictionary<string, Dictionary<string, byte[]>>>(ref dictionary19);
                                              if (memberCount != (byte) 19)
                                              {
                                                reader.ReadValue<Dictionary<StatType, float>>(ref dictionary8);
                                                if (memberCount != (byte) 20)
                                                {
                                                  reader.ReadValue<Dictionary<StatType, float>>(ref dictionary20);
                                                  if (memberCount != (byte) 21)
                                                  {
                                                    reader.ReadValue<Dictionary<string, MailData>>(ref dictionary9);
                                                    if (memberCount != (byte) 22)
                                                    {
                                                      reader.ReadValue<Dictionary<string, MailData>>(ref dictionary21);
                                                      if (memberCount != (byte) 23)
                                                      {
                                                        reader.ReadPackable<PetItem>(ref petItem);
                                                        if (memberCount != (byte) 24)
                                                        {
                                                          reader.ReadUnmanaged<byte>(out num3);
                                                          if (memberCount != (byte) 25)
                                                          {
                                                            reader.ReadUnmanaged<float>(out num4);
                                                            if (memberCount != (byte) 26)
                                                            {
                                                              reader.ReadUnmanaged<float>(out num5);
                                                              if (memberCount != (byte) 27)
                                                              {
                                                                reader.ReadUnmanaged<int>(out num6);
                                                                if (memberCount != (byte) 28)
                                                                {
                                                                  reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary10);
                                                                  if (memberCount != (byte) 29)
                                                                  {
                                                                    reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary22);
                                                                    if (memberCount != (byte) 30)
                                                                    {
                                                                      reader.ReadUnmanaged<int>(out num7);
                                                                      if (memberCount != (byte) 31 /*0x1F*/)
                                                                      {
                                                                        reader.ReadValue<IList<XPSource>>(ref xpSourceList1);
                                                                        if (memberCount != (byte) 32 /*0x20*/)
                                                                        {
                                                                          reader.ReadValue<IList<XPSource>>(ref xpSourceList2);
                                                                          if (memberCount != (byte) 33)
                                                                          {
                                                                            reader.ReadValue<Dictionary<short, EncylopediaData>>(ref dictionary11);
                                                                            if (memberCount != (byte) 34)
                                                                            {
                                                                              reader.ReadValue<Dictionary<short, EncylopediaData>>(ref dictionary23);
                                                                              if (memberCount != (byte) 35)
                                                                              {
                                                                                reader.ReadValue<Dictionary<short, EncylopediaData>>(ref dictionary12);
                                                                                if (memberCount != (byte) 36)
                                                                                {
                                                                                  reader.ReadValue<Dictionary<short, EncylopediaData>>(ref dictionary24);
                                                                                  if (memberCount != (byte) 37)
                                                                                  {
                                                                                    str2 = reader.ReadString();
                                                                                    if (memberCount != (byte) 38)
                                                                                    {
                                                                                      reader.ReadUnmanaged<int>(out num8);
                                                                                      if (memberCount != (byte) 39)
                                                                                      {
                                                                                        str3 = reader.ReadString();
                                                                                        if (memberCount != (byte) 40)
                                                                                        {
                                                                                          reader.ReadUnmanaged<int>(out num9);
                                                                                          if (memberCount != (byte) 41)
                                                                                          {
                                                                                            reader.ReadValue<IList<KidClothingData>>(ref kidClothingDataList1);
                                                                                            if (memberCount != (byte) 42)
                                                                                            {
                                                                                              reader.ReadValue<IList<KidClothingData>>(ref kidClothingDataList2);
                                                                                              if (memberCount != (byte) 43)
                                                                                                reader.ReadUnmanaged<Race>(out race);
                                                                                            }
                                                                                          }
                                                                                        }
                                                                                      }
                                                                                    }
                                                                                  }
                                                                                }
                                                                              }
                                                                            }
                                                                          }
                                                                        }
                                                                      }
                                                                    }
                                                                  }
                                                                }
                                                              }
                                                            }
                                                          }
                                                        }
                                                      }
                                                    }
                                                  }
                                                }
                                              }
                                            }
                                          }
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
        if (value == null)
          goto label_58;
      }
      value.characterName = str1;
      value.styleData = dictionary1;
      value.items = dictionary2;
      value.male = flag;
      value.position = serializedVector2;
      value.sceneID = num1;
      value.foodStats = dictionary3;
      value.progress = dictionary4;
      value.race = num2;
      value.relationships = dictionary5;
      value.professions = dictionary6;
      value.questData = dictionary7;
      value.statBonuses = dictionary8;
      value.mail = dictionary9;
      value.pet = petItem;
      value.characterIndex = num3;
      value.health = num4;
      value.mana = num5;
      value.map = num6;
      value.bank = dictionary10;
      value.profession = num7;
      value.xpSources = xpSourceList1;
      value.encylopdieda = dictionary11;
      value.monsterEncylopedia = dictionary12;
      value.birthdaySeason = str2;
      value.birthdayDay = num8;
      value.BirthdaySeason = str3;
      value.BirthdayDay = num9;
      value.kidClothingDatas = kidClothingDataList1;
      value.ChildRace = race;
      return;
label_58:
      value = new CharacterData()
      {
        characterName = str1,
        styleData = dictionary1,
        items = dictionary2,
        male = flag,
        position = serializedVector2,
        sceneID = num1,
        foodStats = dictionary3,
        progress = dictionary4,
        race = num2,
        relationships = dictionary5,
        professions = dictionary6,
        questData = dictionary7,
        statBonuses = dictionary8,
        mail = dictionary9,
        pet = petItem,
        characterIndex = num3,
        health = num4,
        mana = num5,
        map = num6,
        bank = dictionary10,
        profession = num7,
        xpSources = xpSourceList1,
        encylopdieda = dictionary11,
        monsterEncylopedia = dictionary12,
        birthdaySeason = str2,
        birthdayDay = num8,
        BirthdaySeason = str3,
        BirthdayDay = num9,
        kidClothingDatas = kidClothingDataList1,
        ChildRace = race
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class CharacterDataFormatter : MemoryPackFormatter<CharacterData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref CharacterData value)
    {
      CharacterData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref CharacterData value)
    {
      CharacterData.Deserialize(ref reader, ref value);
    }
  }
}
