// Decompiled with JetBrains decompiler
// Type: Wish.WithergateOutskirtsQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WithergateOutskirtsQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  private NPCAI lucia;
  [SerializeField]
  private QuestAsset peaceWithWithergate5Quest;
  [SerializeField]
  private QuestAsset peaceWithWithergate7Quest;
  [SerializeField]
  private PeaceWithWithergate7Cutscene peaceWithWithergate7Cutscene;

  public void Initialize() => this.SpawnLucia(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnLucia);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnLucia);
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnLucia);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnLucia);
    if (!(bool) (Object) this.lucia)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
  }

  private void SpawnLucia(int hour, int minute)
  {
    if (!(bool) (Object) this.lucia && Player.Instance.QuestList.HasQuest("PeaceWithWithergate5Quest"))
    {
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(137.8333f, 92.92561f, 0.0f));
      this.lucia.QuestReadyToTurnIn(this.peaceWithWithergate5Quest.name);
      this.lucia.OverrideDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Quest_NoEntry_EndText
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Quest_NoEntry_FarewellText),
              action = (UnityAction) (() =>
              {
                Player.Instance.QuestList.CompleteQuest("PeaceWithWithergate5Quest");
                this.lucia.QuestReadyToTurnIn((string) null);
              })
            }
          }
        }
      });
    }
    if (!(bool) (Object) this.lucia && Player.Instance.QuestList.HasQuest("PeaceWithWithergate6Quest"))
    {
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(137.8333f, 92.92561f, 0.0f));
      this.lucia.OverrideDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.QuestManager_PeaceWithWithergate_D1
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.QuestManager_PeaceWithWithergate_O4),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
    }
    if ((bool) (Object) this.lucia || !Player.Instance.QuestList.HasQuest("PeaceWithWithergate7Quest"))
      return;
    this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(137.8333f, 92.92561f, 0.0f));
    this.lucia.QuestReadyToTurnIn(this.peaceWithWithergate7Quest.name);
    this.lucia.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.QuestManager_PeaceWithWithergate_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.QuestManager_PeaceWithWithergate_O1),
            action = (UnityAction) (() =>
            {
              this.lucia.QuestReadyToTurnIn((string) null);
              this.peaceWithWithergate7Cutscene.lucia = this.lucia;
              this.peaceWithWithergate7Cutscene.Begin();
            })
          }
        }
      }
    });
  }

  private void DespawnLucia(int hour, int minute)
  {
    if (!(bool) (Object) this.lucia || hour >= 6 && hour <= 24)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
  }

  public int Order => 80 /*0x50*/;
}
