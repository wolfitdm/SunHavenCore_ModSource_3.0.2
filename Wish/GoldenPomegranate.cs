// Decompiled with JetBrains decompiler
// Type: Wish.GoldenPomegranate
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public class GoldenPomegranate : Food
{
  protected override void OnConsumeFood()
  {
    GameSave.CurrentCharacter.AddStatBonus(StatType.Health, 2f);
    GameSave.CurrentCharacter.AddStatBonus(StatType.Mana, 2f);
    Player.Instance.AddMoneyAndRegisterSource(200, 60101, 1, MoneySource.Exploration, showNotification: true);
  }
}
