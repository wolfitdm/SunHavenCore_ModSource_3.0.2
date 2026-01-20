// Decompiled with JetBrains decompiler
// Type: SunHaven.DataSystems.DialogueDataType
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace SunHaven.DataSystems;

[CreateAssetMenu(fileName = "New Dialogue Data Type", menuName = "DialogueDataType")]
public class DialogueDataType : ScriptableObject
{
  public string nameDialogue;
  private string relationshipEmote;
  [Header("Opening")]
  public string opening;
  public bool IsOneLiner = true;
  [Header("Translation Key")]
  public string keyOpening;
  [Header("Dialogue Blocks")]
  public DialogueBlock block1;
  public DialogueBlock block1a;
  public DialogueBlock block1b;
  public DialogueBlock block2;
  public DialogueBlock block2a;
  public DialogueBlock block2b;
}
