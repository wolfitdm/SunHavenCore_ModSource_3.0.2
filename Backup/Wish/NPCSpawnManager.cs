// Decompiled with JetBrains decompiler
// Type: Wish.NPCSpawnManager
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

public class NPCSpawnManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private List<NPCSpawnInfo> npcSpawnInfos = new List<NPCSpawnInfo>();
  private Dictionary<NPCSpawnInfo, NPCAI> npcs = new Dictionary<NPCSpawnInfo, NPCAI>();

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnNPC);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnNPC);
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnNPC);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnNPC);
    Player.Instance?.RemovePauseObject("town");
    foreach (NPCSpawnInfo npcSpawnInfo in this.npcSpawnInfos)
    {
      NPCAI npcai;
      NPCAI npc = this.npcs.TryGetValue(npcSpawnInfo, out npcai) ? npcai : (NPCAI) null;
      if ((bool) (Object) npc)
        SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(npc);
    }
  }

  public void Initialize() => this.SpawnNPC(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);

  public int Order => 80 /*0x50*/;

  private void SpawnNPC(int hour, int minute)
  {
    foreach (NPCSpawnInfo npcSpawnInfo1 in this.npcSpawnInfos)
    {
      NPCSpawnInfo npcSpawnInfo = npcSpawnInfo1;
      NPCAI npcai;
      NPCAI npc = this.npcs.TryGetValue(npcSpawnInfo, out npcai) ? npcai : (NPCAI) null;
      if (!(bool) (Object) npc && hour >= npcSpawnInfo.spawnTime.x && hour <= npcSpawnInfo.spawnTime.y && Player.Instance.QuestList.HasQuest(npcSpawnInfo.quest.name) && (double) DayCycle.Day >= (double) Player.Instance.QuestList.GetQuest(npcSpawnInfo.quest.name).GetProgress("start") + 1.0)
      {
        npc = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC(npcSpawnInfo.npcName, (Vector3) npcSpawnInfo.npcLocation.location);
        this.npcs[npcSpawnInfo] = npc;
        npc.FacingDirection = npcSpawnInfo.npcDirection;
        npc.QuestReadyToTurnIn(npcSpawnInfo.quest.name);
        string str = LocalizeText.TranslateText(npcSpawnInfo.keyNpcDialogueText, npcSpawnInfo.npcDialogueText);
        npc.OverrideDialogue(new DialogueNode()
        {
          dialogueText = new List<string>() { str },
          responses = new Dictionary<int, Response>()
          {
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => "<sprite=\"quest_assets\" index=0> " + ScriptLocalization.ImReady),
                action = (UnityAction) (() =>
                {
                  Player.Instance.QuestList.CompleteQuest(npcSpawnInfo.quest.name);
                  npcSpawnInfo.cutscene?.Begin();
                  if (!npcSpawnInfo.removeNPC)
                    return;
                  DOVirtual.DelayedCall(0.2f, (TweenCallback) (() => SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(npc)));
                })
              }
            },
            {
              2,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
                action = (UnityAction) (() => DialogueController.Instance.CancelDialogue())
              }
            }
          }
        });
      }
    }
  }

  private void DespawnNPC(int hour, int minute)
  {
    if (Cutscene.Active || Cutscene.WithinMultipartCutscene)
      return;
    foreach (NPCSpawnInfo npcSpawnInfo in this.npcSpawnInfos)
    {
      NPCAI npcai;
      NPCAI npc = this.npcs.TryGetValue(npcSpawnInfo, out npcai) ? npcai : (NPCAI) null;
      if ((bool) (Object) npc && (hour < npcSpawnInfo.spawnTime.x || hour > npcSpawnInfo.spawnTime.y))
      {
        SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(npc);
        this.npcs.Remove(npcSpawnInfo);
      }
    }
  }
}
