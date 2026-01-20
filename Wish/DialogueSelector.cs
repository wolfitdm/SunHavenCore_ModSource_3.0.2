// Decompiled with JetBrains decompiler
// Type: Wish.DialogueSelector
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using SunHaven.DataSystems;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class DialogueSelector
{
  public static TextAsset GetText(ref List<DialogueSelection> dialogueSelections)
  {
    if (dialogueSelections == null || dialogueSelections.Count <= 0)
      return (TextAsset) null;
    DialogueSelection dialogueSelection = dialogueSelections[0];
    using (List<DialogueSelection>.Enumerator enumerator = dialogueSelections.GetEnumerator())
    {
label_18:
      while (enumerator.MoveNext())
      {
        DialogueSelection current = enumerator.Current;
        if (current.priority > dialogueSelection.priority)
        {
          foreach (Progress characterProgressToken in current.characterProgressTokens)
          {
            if ((bool) (Object) characterProgressToken)
            {
              if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressToken.progressID))
                goto label_18;
            }
          }
          foreach (Progress worldProgressToken in current.worldProgressTokens)
          {
            if ((bool) (Object) worldProgressToken)
            {
              if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressToken.progressID))
                goto label_18;
            }
          }
          dialogueSelection = current;
        }
      }
    }
    return dialogueSelection?.text == null || dialogueSelection.text.Count <= 0 ? (TextAsset) null : dialogueSelection.text[Random.Range(0, dialogueSelection.text.Count)];
  }

  public static DialogueDataType GetDialogueDataTypeOneLiner(
    ref List<DialogueSelection> dialogueSelections)
  {
    if (dialogueSelections == null || dialogueSelections.Count <= 0)
      return (DialogueDataType) null;
    DialogueSelection dialogueSelection = dialogueSelections[0];
    using (List<DialogueSelection>.Enumerator enumerator = dialogueSelections.GetEnumerator())
    {
label_18:
      while (enumerator.MoveNext())
      {
        DialogueSelection current = enumerator.Current;
        if (current.priority > dialogueSelection.priority)
        {
          foreach (Progress characterProgressToken in current.characterProgressTokens)
          {
            if ((bool) (Object) characterProgressToken)
            {
              if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressToken.progressID))
                goto label_18;
            }
          }
          foreach (Progress worldProgressToken in current.worldProgressTokens)
          {
            if ((bool) (Object) worldProgressToken)
            {
              if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressToken.progressID))
                goto label_18;
            }
          }
          dialogueSelection = current;
        }
      }
    }
    if (dialogueSelection?.dialogueDataTypes != null && dialogueSelection.dialogueDataTypes.Count > 0)
      return dialogueSelection.dialogueDataTypes[Random.Range(0, dialogueSelection.dialogueDataTypes.Count)];
    Debug.Log((object) "No DialogueDataTypes found in DialogueSelection");
    return (DialogueDataType) null;
  }

  public static TextAsset GetText(
    ref List<DialogueCycle> dialogueCycles,
    string npcName,
    out DialogueCycle selectedCycle)
  {
    if (dialogueCycles == null || dialogueCycles.Count <= 0)
    {
      selectedCycle = (DialogueCycle) null;
      return (TextAsset) null;
    }
    foreach (DialogueCycle dialogueCycle in dialogueCycles)
    {
      if (dialogueCycle != null && !((Object) dialogueCycle.text == (Object) null))
      {
        foreach (Progress characterProgressToken in dialogueCycle.characterProgressTokens)
        {
          if ((bool) (Object) characterProgressToken && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressToken.progressID))
          {
            selectedCycle = (DialogueCycle) null;
            return (TextAsset) null;
          }
        }
        foreach (Progress worldProgressToken in dialogueCycle.worldProgressTokens)
        {
          if ((bool) (Object) worldProgressToken && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressToken.progressID))
          {
            selectedCycle = (DialogueCycle) null;
            return (TextAsset) null;
          }
        }
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(dialogueCycle.text.name) && (dialogueCycle.relationshipRequirement <= 0 || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(npcName) && (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[npcName] >= (double) dialogueCycle.relationshipRequirement))
        {
          selectedCycle = dialogueCycle;
          return dialogueCycle.text;
        }
      }
    }
    selectedCycle = (DialogueCycle) null;
    return (TextAsset) null;
  }

  public static DialogueDataType GetDialogueDataTypeCycle(
    ref List<DialogueCycle> dialogueCycles,
    string npcName,
    out DialogueCycle selectedCycle)
  {
    if (dialogueCycles == null || dialogueCycles.Count <= 0)
    {
      selectedCycle = (DialogueCycle) null;
      return (DialogueDataType) null;
    }
    foreach (DialogueCycle dialogueCycle in dialogueCycles)
    {
      if (dialogueCycle != null && !((Object) dialogueCycle.dialogueDataType == (Object) null))
      {
        foreach (Progress characterProgressToken in dialogueCycle.characterProgressTokens)
        {
          if ((bool) (Object) characterProgressToken && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressToken.progressID))
          {
            selectedCycle = (DialogueCycle) null;
            return (DialogueDataType) null;
          }
        }
        foreach (Progress worldProgressToken in dialogueCycle.worldProgressTokens)
        {
          if ((bool) (Object) worldProgressToken && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressToken.progressID))
          {
            selectedCycle = (DialogueCycle) null;
            return (DialogueDataType) null;
          }
        }
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(dialogueCycle.dialogueDataType.nameDialogue) && (dialogueCycle.relationshipRequirement <= 0 || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(npcName) && (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[npcName] >= (double) dialogueCycle.relationshipRequirement))
        {
          selectedCycle = dialogueCycle;
          return dialogueCycle.dialogueDataType;
        }
      }
    }
    selectedCycle = (DialogueCycle) null;
    return (DialogueDataType) null;
  }

  public static bool FinishedDialogue(DialogueCycle dialogueCycle)
  {
    if (dialogueCycle == null)
      Debug.Log((object) "Dialogue Cycle is null");
    if ((Object) SingletonBehaviour<GameSave>.Instance == (Object) null)
      Debug.Log((object) "GameSave.Instance is null");
    if ((Object) dialogueCycle.dialogueDataType == (Object) null)
      Debug.Log((object) "DialogueDataType is null");
    if (dialogueCycle.dialogueDataType.nameDialogue == null)
      Debug.Log((object) "DialogueDataType.Name is null");
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(dialogueCycle.dialogueDataType.nameDialogue);
  }
}
