// Decompiled with JetBrains decompiler
// Type: Wish.DialogueNode
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Wish;

public class DialogueNode
{
  public List<string> dialogueText;
  public Dictionary<int, Response> responses;

  public void ProcessText()
  {
    List<string> stringList = new List<string>();
    foreach (string[] collection in this.dialogueText.Select<string, string[]>((Func<string, string[]>) (s => s.Split(new string[1]
    {
      "[]"
    }, StringSplitOptions.RemoveEmptyEntries))))
      stringList.AddRange((IEnumerable<string>) collection);
    this.dialogueText = stringList;
  }
}
