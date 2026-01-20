// Decompiled with JetBrains decompiler
// Type: Wish.DragonsMeetQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DragonsMeetQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  private NPCAI lucia;
  public NPCAI roza;

  private void OnDisable()
  {
    if ((bool) (Object) this.lucia)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    if (!(bool) (Object) this.roza)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
  }

  public void Initialize() => this.SpawnLucia();

  public int Order => 1000;

  private void SpawnLucia()
  {
    if (!Player.Instance.QuestList.HasQuest("TheSunDragonsProtection2Quest"))
      return;
    this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(421.2083f, 314.0143f, 0.0f));
    this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(116f, 87.85802f, 0.0f));
    this.lucia.FacingDirection = Direction.West;
    this.lucia.Scene = "DragonsMeet";
    this.lucia.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Quest_DragonsMeet_QM_D
      }
    });
  }

  public void StopPlayer()
  {
    if (!((Object) this.lucia != (Object) null) && !((Object) this.roza != (Object) null))
      return;
    Player.Instance.AddPauseObject("town");
    DialogueController.Instance.CancelDialogue();
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() =>
    {
      DialogueController.Instance.SetDefaultBox((string) null);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Quest_DragonsMeet_QM_Warning
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("town")), ignoreDialogueOnGoing: true);
    }));
  }
}
