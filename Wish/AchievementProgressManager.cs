// Decompiled with JetBrains decompiler
// Type: Wish.AchievementProgressManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class AchievementProgressManager : MonoBehaviour
{
  private int achievementChecked;

  private void Update()
  {
    if (!(bool) (UnityEngine.Object) Player.Instance)
      return;
    this.achievementChecked = 0;
    this.CheckToUnlockAchievement(42, (Func<bool>) (() => (double) Player.Instance.MaxHealth >= 100.0));
    this.CheckToUnlockAchievement(43, (Func<bool>) (() => (double) Player.Instance.MaxHealth >= 200.0));
    this.CheckToUnlockAchievement(71, (Func<bool>) (() => (double) Player.Instance.MaxMana >= 100.0));
    this.CheckToUnlockAchievement(72, (Func<bool>) (() => (double) Player.Instance.MaxMana >= 300.0));
    this.CheckToUnlockAchievement(45, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("TimesJumped") >= 100));
    this.CheckToUnlockAchievement(46, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("TimesJumped") >= 1000));
    this.CheckToUnlockAchievement(133, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("TimesAirSkipped") >= 100));
    this.CheckToUnlockAchievement(134, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("TimesAirSkipped") >= 1000));
    this.CheckToUnlockAchievement(47, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Mining].level >= 5));
    this.CheckToUnlockAchievement(48 /*0x30*/, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Exploration].level >= 5));
    this.CheckToUnlockAchievement(49, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Combat].level >= 5));
    this.CheckToUnlockAchievement(50, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Farming].level >= 5));
    this.CheckToUnlockAchievement(51, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Fishing].level >= 5));
    this.CheckToUnlockAchievement(52, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Farming].level >= 15));
    this.CheckToUnlockAchievement(53, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Combat].level >= 15));
    this.CheckToUnlockAchievement(54, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Exploration].level >= 15));
    this.CheckToUnlockAchievement(55, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Mining].level >= 15));
    this.CheckToUnlockAchievement(138, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Fishing].level >= 15));
    this.CheckToUnlockAchievement(56, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Mining].level >= 30));
    this.CheckToUnlockAchievement(57, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Exploration].level >= 30));
    this.CheckToUnlockAchievement(58, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Combat].level >= 30));
    this.CheckToUnlockAchievement(59, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Farming].level >= 30));
    this.CheckToUnlockAchievement(60, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Fishing].level >= 30));
    this.CheckToUnlockAchievement(61, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Mining].level >= 50));
    this.CheckToUnlockAchievement(62, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Exploration].level >= 50));
    this.CheckToUnlockAchievement(63 /*0x3F*/, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Combat].level >= 50));
    this.CheckToUnlockAchievement(64 /*0x40*/, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Farming].level >= 50));
    this.CheckToUnlockAchievement(65, (Func<bool>) (() => GameSave.CurrentCharacter.Professions[ProfessionType.Fishing].level >= 50));
    this.CheckToUnlockAchievement(66, (Func<bool>) (() => Skills.UnlockedAllSkills(ProfessionType.Farming)));
    this.CheckToUnlockAchievement(67, (Func<bool>) (() => Skills.UnlockedAllSkills(ProfessionType.Exploration)));
    this.CheckToUnlockAchievement(68, (Func<bool>) (() => Skills.UnlockedAllSkills(ProfessionType.Mining)));
    this.CheckToUnlockAchievement(69, (Func<bool>) (() => Skills.UnlockedAllSkills(ProfessionType.Combat)));
    this.CheckToUnlockAchievement(70, (Func<bool>) (() => Skills.UnlockedAllSkills(ProfessionType.Fishing)));
    this.CheckToUnlockAchievement(78, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Mines10AOneTimeChest")));
    this.CheckToUnlockAchievement(79, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Mines20AOneTimeChest")));
    this.CheckToUnlockAchievement(80 /*0x50*/, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Mines30AOneTimeChest")));
    this.CheckToUnlockAchievement(81, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Mines40AOneTimeChest")));
    this.CheckToUnlockAchievement(84, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.coins >= 10000));
    this.CheckToUnlockAchievement(85, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.coins >= 50000));
    this.CheckToUnlockAchievement(86, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.coins >= 100000));
    this.CheckToUnlockAchievement(87, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.coins >= 500000));
    this.CheckToUnlockAchievement(88, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.coins >= 1000000));
    this.CheckToUnlockAchievement(89, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.tickets >= 1000));
    this.CheckToUnlockAchievement(90, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.tickets >= 10000));
    this.CheckToUnlockAchievement(91, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.orbs >= 1000));
    this.CheckToUnlockAchievement(92, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.orbs >= 10000));
    this.CheckToUnlockAchievement(94, (Func<bool>) (() => GameManager.Multiplayer && NetworkLobbyManager.Instance.GamePlayers.Count >= 2));
    this.CheckToUnlockAchievement(95, (Func<bool>) (() => GameManager.Multiplayer && NetworkLobbyManager.Instance.GamePlayers.Count >= 3));
    this.CheckToUnlockAchievement(96 /*0x60*/, (Func<bool>) (() => GameManager.Multiplayer && NetworkLobbyManager.Instance.GamePlayers.Count >= 4));
    this.CheckToUnlockAchievement(97, (Func<bool>) (() => GameManager.Multiplayer && NetworkLobbyManager.Instance.GamePlayers.Count >= 5));
    float num1;
    this.CheckToUnlockAchievement(101, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Anne", out num1) && (double) num1 >= 50.0));
    float num2;
    this.CheckToUnlockAchievement(102, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Lucia", out num2) && (double) num2 >= 50.0));
    float num3;
    this.CheckToUnlockAchievement(103, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Lynn", out num3) && (double) num3 >= 50.0));
    float num4;
    this.CheckToUnlockAchievement(104, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Donovan", out num4) && (double) num4 >= 50.0));
    float num5;
    this.CheckToUnlockAchievement(105, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Darius", out num5) && (double) num5 >= 50.0));
    float num6;
    this.CheckToUnlockAchievement(106, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Xyla", out num6) && (double) num6 >= 50.0));
    float num7;
    this.CheckToUnlockAchievement(107, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Wornhardt", out num7) && (double) num7 >= 50.0));
    float num8;
    this.CheckToUnlockAchievement(108, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Catherine", out num8) && (double) num8 >= 50.0));
    float num9;
    this.CheckToUnlockAchievement(109, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Liam", out num9) && (double) num9 >= 50.0));
    float num10;
    this.CheckToUnlockAchievement(110, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Jun", out num10) && (double) num10 >= 50.0));
    float num11;
    this.CheckToUnlockAchievement(111, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Kitty", out num11) && (double) num11 >= 50.0));
    float num12;
    this.CheckToUnlockAchievement(112 /*0x70*/, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Iris", out num12) && (double) num12 >= 50.0));
    float num13;
    this.CheckToUnlockAchievement(113, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Vaan", out num13) && (double) num13 >= 50.0));
    float num14;
    this.CheckToUnlockAchievement(114, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Nathaniel", out num14) && (double) num14 >= 50.0));
    float num15;
    this.CheckToUnlockAchievement(115, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Claude", out num15) && (double) num15 >= 50.0));
    float num16;
    this.CheckToUnlockAchievement(145, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Vivi", out num16) && (double) num16 >= 50.0));
    float num17;
    this.CheckToUnlockAchievement(146, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Kai", out num17) && (double) num17 >= 50.0));
    float num18;
    this.CheckToUnlockAchievement(147, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Wesley", out num18) && (double) num18 >= 50.0));
    float num19;
    this.CheckToUnlockAchievement(151, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Miyeon", out num19) && (double) num19 >= 50.0));
    float num20;
    this.CheckToUnlockAchievement(152, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Shang", out num20) && (double) num20 >= 50.0));
    float num21;
    this.CheckToUnlockAchievement(153, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Lucius", out num21) && (double) num21 >= 50.0));
    float num22;
    this.CheckToUnlockAchievement(173, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Karish", out num22) && (double) num22 >= 50.0));
    float num23;
    this.CheckToUnlockAchievement(175, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Zaria", out num23) && (double) num23 >= 50.0));
    float num24;
    this.CheckToUnlockAchievement(185, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Elyssia", out num24) && (double) num24 >= 50.0));
    float num25;
    this.CheckToUnlockAchievement(187, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Thorian", out num25) && (double) num25 >= 50.0));
    float num26;
    this.CheckToUnlockAchievement(116, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Anne", out num26) && (double) num26 >= 100.0));
    float num27;
    this.CheckToUnlockAchievement(117, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Lucia", out num27) && (double) num27 >= 100.0));
    float num28;
    this.CheckToUnlockAchievement(118, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Lynn", out num28) && (double) num28 >= 100.0));
    float num29;
    this.CheckToUnlockAchievement(119, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Donovan", out num29) && (double) num29 >= 100.0));
    float num30;
    this.CheckToUnlockAchievement(120, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Darius", out num30) && (double) num30 >= 100.0));
    float num31;
    this.CheckToUnlockAchievement(121, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Xyla", out num31) && (double) num31 >= 100.0));
    float num32;
    this.CheckToUnlockAchievement(122, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Wornhardt", out num32) && (double) num32 >= 100.0));
    float num33;
    this.CheckToUnlockAchievement(123, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Catherine", out num33) && (double) num33 >= 100.0));
    float num34;
    this.CheckToUnlockAchievement(124, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Liam", out num34) && (double) num34 >= 100.0));
    float num35;
    this.CheckToUnlockAchievement(125, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Jun", out num35) && (double) num35 >= 100.0));
    float num36;
    this.CheckToUnlockAchievement(126, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Kitty", out num36) && (double) num36 >= 100.0));
    float num37;
    this.CheckToUnlockAchievement((int) sbyte.MaxValue, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Iris", out num37) && (double) num37 >= 100.0));
    float num38;
    this.CheckToUnlockAchievement(128 /*0x80*/, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Vaan", out num38) && (double) num38 >= 100.0));
    float num39;
    this.CheckToUnlockAchievement(129, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Nathaniel", out num39) && (double) num39 >= 100.0));
    float num40;
    this.CheckToUnlockAchievement(130, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Claude", out num40) && (double) num40 >= 100.0));
    float num41;
    this.CheckToUnlockAchievement(148, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Vivi", out num41) && (double) num41 >= 100.0));
    float num42;
    this.CheckToUnlockAchievement(149, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Kai", out num42) && (double) num42 >= 100.0));
    float num43;
    this.CheckToUnlockAchievement(150, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Wesley", out num43) && (double) num43 >= 100.0));
    float num44;
    this.CheckToUnlockAchievement(154, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Miyeon", out num44) && (double) num44 >= 100.0));
    float num45;
    this.CheckToUnlockAchievement(155, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Shang", out num45) && (double) num45 >= 100.0));
    float num46;
    this.CheckToUnlockAchievement(156, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Lucius", out num46) && (double) num46 >= 100.0));
    float num47;
    this.CheckToUnlockAchievement(174, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Karish", out num47) && (double) num47 >= 100.0));
    float num48;
    this.CheckToUnlockAchievement(176 /*0xB0*/, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Zaria", out num48) && (double) num48 >= 100.0));
    float num49;
    this.CheckToUnlockAchievement(186, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Elyssia", out num49) && (double) num49 >= 100.0));
    float num50;
    this.CheckToUnlockAchievement(188, (Func<bool>) (() => GameSave.CurrentCharacter.Relationships.TryGetValue("Thorian", out num50) && (double) num50 >= 100.0));
    this.CheckToUnlockAchievement(136, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedNelvari")));
    this.CheckToUnlockAchievement(137, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWithergate")));
    this.CheckToUnlockAchievement(41, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NivarasLessonCommonality8Quest")));
    this.CheckToUnlockAchievement(135, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("FarmSnaccoon")));
    this.CheckToUnlockAchievement(19, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor5")));
    this.CheckToUnlockAchievement(20, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor15")));
    this.CheckToUnlockAchievement(21, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor30")));
    this.CheckToUnlockAchievement(36, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeDefeated")));
    this.CheckToUnlockAchievement(8, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SlimeBossDefeated")));
    this.CheckToUnlockAchievement(73, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredDogHouse")));
    this.CheckToUnlockAchievement(74, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredClothingStore")));
    this.CheckToUnlockAchievement(76, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredSalon")));
    this.CheckToUnlockAchievement(77, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredCafe")));
    this.CheckToUnlockAchievement(100, (Func<bool>) (() => !SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith").IsNullOrWhitespace()));
    this.CheckToUnlockAchievement(98, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("MuseumComplete")));
    this.CheckToUnlockAchievement(157, (Func<bool>) (() => DayCycle.Year >= 2 || SingletonBehaviour<DayCycle>.Instance.Season == Season.Summer || SingletonBehaviour<DayCycle>.Instance.Season == Season.Fall || SingletonBehaviour<DayCycle>.Instance.Season == Season.Winter));
    this.CheckToUnlockAchievement(158, (Func<bool>) (() => DayCycle.Year >= 2 || SingletonBehaviour<DayCycle>.Instance.Season == Season.Fall || SingletonBehaviour<DayCycle>.Instance.Season == Season.Winter));
    this.CheckToUnlockAchievement(159, (Func<bool>) (() => DayCycle.Year >= 2 || SingletonBehaviour<DayCycle>.Instance.Season == Season.Winter));
    this.CheckToUnlockAchievement(160 /*0xA0*/, (Func<bool>) (() => DayCycle.Year >= 2));
    this.CheckToUnlockAchievement(161, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CandyBoss0Defeated")));
    this.CheckToUnlockAchievement(162, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CandyBoss1Defeated")));
    this.CheckToUnlockAchievement(163, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CandyBoss2Defeated")));
    this.CheckToUnlockAchievement(164, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CandyBoss3Defeated")));
    this.CheckToUnlockAchievement(165, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TreeBoss0Defeated")));
    this.CheckToUnlockAchievement(166, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TreeBoss1Defeated")));
    this.CheckToUnlockAchievement(167, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TreeBoss2Defeated")));
    this.CheckToUnlockAchievement(168, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TreeBoss3Defeated")));
    this.CheckToUnlockAchievement(169, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeBoss0Defeated")));
    this.CheckToUnlockAchievement(170, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeBoss1Defeated")));
    this.CheckToUnlockAchievement(171, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeBoss2Defeated")));
    this.CheckToUnlockAchievement(172, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeBoss3Defeated")));
    this.CheckToUnlockAchievement(177, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedBrinestone")));
    this.CheckToUnlockAchievement(178, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnderwaterBossDefeated")));
    this.CheckToUnlockAchievement(179, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnderwaterBossDefeated")));
    this.CheckToUnlockAchievement(180, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BoughtStaff")));
    this.CheckToUnlockAchievement(181, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedSHTeleport")));
    this.CheckToUnlockAchievement(182, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedNVTeleport")));
    this.CheckToUnlockAchievement(183, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWGTeleport")));
    this.CheckToUnlockAchievement(184, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedBSDTeleport")));
    this.CheckToUnlockAchievement(192 /*0xC0*/, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGCTeleport")));
    this.CheckToUnlockAchievement(191, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGreatCity")));
    this.CheckToUnlockAchievement(193, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedElyssia")));
    this.CheckToUnlockAchievement(190, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BoughtLegendarySword")));
    this.CheckToUnlockAchievement(189, (Func<bool>) (() => SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BoughtLegendaryHammer")));
  }

  private void CheckToUnlockAchievement(int achievement, Func<bool> unlockCheck)
  {
    int num = Time.frameCount % 450 == this.achievementChecked * 2 ? 1 : 0;
    bool flag1 = unlockCheck();
    bool flag2 = false;
    if ((num & (flag1 ? 1 : 0)) != 0)
      flag2 = !Wish.Utilities.HasAcheivement(achievement);
    if ((num & (flag1 ? 1 : 0) & (flag2 ? 1 : 0)) != 0)
      Wish.Utilities.UnlockAcheivement(achievement);
    ++this.achievementChecked;
  }
}
