// Decompiled with JetBrains decompiler
// Type: Wish.LocalizeText
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.Utilities;
using UnityEngine;

#nullable disable
namespace Wish;

public class LocalizeText
{
  public static string TranslateText(string key, string defaultText = "")
  {
    if (!string.IsNullOrEmpty(key))
    {
      bool FixForRTL = true;
      int maxLineLengthForRTL = 0;
      bool ignoreRTLnumbers = true;
      bool applyParameters = true;
      GameObject gameObject = LocalizationParameters.instance.gameObject;
      string overrideLanguage = (string) null;
      bool allowLocalizedParameters = true;
      string termTranslation = LocalizationManager.GetTermTranslation(key, FixForRTL, maxLineLengthForRTL, ignoreRTLnumbers, applyParameters, gameObject, overrideLanguage, allowLocalizedParameters);
      if (termTranslation != null && !termTranslation.Equals(string.Empty))
        return termTranslation;
      return !defaultText.IsNullOrWhitespace() ? defaultText : key;
    }
    return !defaultText.IsNullOrWhitespace() ? defaultText : key;
  }
}
