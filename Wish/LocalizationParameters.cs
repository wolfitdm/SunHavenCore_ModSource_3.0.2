// Decompiled with JetBrains decompiler
// Type: Wish.LocalizationParameters
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using UnityEngine;

#nullable disable
namespace Wish;

public class LocalizationParameters : RegisterGlobalParameters
{
  public static LocalizationParameters instance;

  private void Awake()
  {
    if (!((Object) LocalizationParameters.instance == (Object) null))
      return;
    LocalizationParameters.instance = this;
  }

  public void SetCharacterName()
  {
    if (GameSave.CurrentCharacter == null)
      return;
    string ParamName = "◀";
    string characterName = GameSave.CurrentCharacter.characterName;
    this.GetComponent<LocalizationParamsManager>().SetParameterValue(ParamName, characterName);
  }
}
