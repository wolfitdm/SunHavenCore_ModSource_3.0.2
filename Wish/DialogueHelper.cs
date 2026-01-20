// Decompiled with JetBrains decompiler
// Type: Wish.DialogueHelper
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Text.RegularExpressions;

#nullable disable
namespace Wish;

public static class DialogueHelper
{
  public static string Replace(string text)
  {
    if (text == null)
      text = "";
    return Regex.Replace(text, "XX", GameSave.CurrentCharacter.characterName);
  }

  public static string ReplaceParent(string text)
  {
    if (text == null)
      text = "";
    return Regex.Replace(text, "PPP", SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("ParentName"));
  }
}
