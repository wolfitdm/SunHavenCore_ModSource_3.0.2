// Decompiled with JetBrains decompiler
// Type: UnderwaterTavernQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class UnderwaterTavernQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  private NPCAI zaria;

  public int Order => 100;

  public void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneDeepsSaved"))
      return;
    this.InitializeZaria();
  }

  private void InitializeZaria()
  {
    this.zaria = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Zaria");
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneDeepsGNQSlug"))
      this.zaria.SetAnimationStatePermanent(8, Direction.East);
    else
      this.zaria.FacingDirection = Direction.East;
    this.zaria.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        "What do you want, dry-lander? Can't you see I'm busy?"
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.zaria.EndInteract(0))
          }
        }
      }
    });
  }
}
