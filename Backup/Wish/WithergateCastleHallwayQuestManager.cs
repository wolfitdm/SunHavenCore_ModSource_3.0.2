// Decompiled with JetBrains decompiler
// Type: Wish.WithergateCastleHallwayQuestManager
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

public class WithergateCastleHallwayQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  private NPCAI lucia;
  [SerializeField]
  private QuestAsset peaceWithWithergate8Quest;
  [SerializeField]
  private PeaceWithWithergate8Cutscene peaceWithWithergate8Cutscene;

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
    if ((bool) (Object) this.lucia || !Player.Instance.QuestList.HasQuest("PeaceWithWithergate8Quest"))
      return;
    this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(50f, 100.42f, 0.0f));
    this.lucia.QuestReadyToTurnIn(this.peaceWithWithergate8Quest.name);
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.lucia.SetLayer(2, true)));
    this.lucia.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.QuestManager_PeaceWithWithergate_D4
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ChildrenWishing_O4B),
            action = (UnityAction) (() =>
            {
              this.lucia.QuestReadyToTurnIn((string) null);
              this.peaceWithWithergate8Cutscene.Begin();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.QuestManager_PeaceWithWithergate_O3),
            action = (UnityAction) (() => DialogueController.Instance.CancelDialogue())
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
