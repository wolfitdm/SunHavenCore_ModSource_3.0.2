// Decompiled with JetBrains decompiler
// Type: Wish.GCInnLobbyQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class GCInnLobbyQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  public NPCAI Thorian;

  public void Initialize() => this.UpdateQuestStates();

  public int Order => 1000;

  private void OnDisable()
  {
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.Thorian);
  }

  public void UpdateQuestStates()
  {
    bool flag = Player.Instance.QuestList.HasQuest("TheCaseContinuesQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheCaseContinuesCutscene") || Player.Instance.QuestList.HasQuest("DrinksRunQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DrinksRunCutscene") || Player.Instance.QuestList.HasQuest("BackToThorianQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BackToThorianCutscene");
    int num = Player.Instance.QuestList.HasQuestAndCompletedQuest("TheCaseContinuesQuest") ? 1 : (Player.Instance.QuestList.HasQuestAndCompletedQuest("BackToThorianQuest") ? 1 : 0);
    if ((Object) this.Thorian == (Object) null & flag)
    {
      this.Thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", new Vector3(406.0833f, 212.0142f, 0.0f));
      this.Thorian.FacingDirection = Direction.West;
    }
    else
      this.Thorian?.gameObject?.SetActive(false);
    if (Player.Instance.QuestList.HasQuest("TheCaseContinuesQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheCaseContinuesCutscene"))
      this.Thorian.QuestReadyToTurnIn("TheCaseContinuesQuest");
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheCaseContinuesCutscene") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DrinksRunCutscene"))
      this.SetThorianDialogue();
    if (Player.Instance.QuestList.HasQuest("BackToThorianQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BackToThorianCutscene"))
      this.Thorian.QuestReadyToTurnIn("BackToThorianQuest");
    if (num != 0 || !((Object) this.Thorian != (Object) null))
      return;
    this.Thorian.QuestNotReadyToTurnIn();
  }

  public void SetThorianDialogue()
  {
    this.Thorian.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.TheCaseContinues_D11
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BossCraftingBundleReward_O08),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }
}
