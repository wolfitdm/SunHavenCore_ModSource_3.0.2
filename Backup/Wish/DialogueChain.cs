// Decompiled with JetBrains decompiler
// Type: Wish.DialogueChain
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class DialogueChain
{
  public DialogueTreeType dialogueType;
  [TextArea]
  public string opener;
  public string keyOpener;
  public EmoteType emote;
  public List<RelationshipResponse> options = new List<RelationshipResponse>()
  {
    new RelationshipResponse(),
    new RelationshipResponse()
  };
  [TextArea]
  public List<string> responses = new List<string>()
  {
    "",
    ""
  };
  public List<HangoutResponse> responsesHangout = new List<HangoutResponse>()
  {
    new HangoutResponse() { response = "", keyResponse = "" },
    new HangoutResponse() { response = "", keyResponse = "" },
    new HangoutResponse() { response = "", keyResponse = "" },
    new HangoutResponse() { response = "", keyResponse = "" }
  };
  public List<RelationshipResponse> finalOptions = new List<RelationshipResponse>()
  {
    new RelationshipResponse(),
    new RelationshipResponse(),
    new RelationshipResponse(),
    new RelationshipResponse()
  };
  [TextArea]
  public List<string> finalResponses = new List<string>()
  {
    "",
    "",
    "",
    ""
  };
  public List<HangoutResponse> finalResponsesHangout = new List<HangoutResponse>()
  {
    new HangoutResponse() { response = "", keyResponse = "" },
    new HangoutResponse() { response = "", keyResponse = "" },
    new HangoutResponse() { response = "", keyResponse = "" },
    new HangoutResponse() { response = "", keyResponse = "" }
  };
}
