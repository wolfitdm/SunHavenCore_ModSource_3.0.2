// Decompiled with JetBrains decompiler
// Type: Wish.WinterFestivalController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WinterFestivalController : MonoBehaviour
{
  public static WinterFestivalController Instance;
  [SerializeField]
  private SecretSantaEndEventCutscene santaEndEventCutscene;

  private void Awake() => WinterFestivalController.Instance = this;

  public void SecretSantaResponseDialogue(NPCAI npc, string response, bool isCorrect)
  {
    npc.localizedDialogueTree.ResetTree();
    npc.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => "See ya."),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
    if (!isCorrect)
      return;
    this.santaEndEventCutscene.Begin();
  }

  public void ReturnToPlayerFarm()
  {
    this.ResetWinterFest();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("WinterFestival3Quest")), (UnityAction) (() =>
    {
      DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
      DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
      int year = time.Year;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int month = time.Month;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int day = time.Day;
      int hour = Mathf.Clamp(23, 6, 23);
      DateTime dateTime = new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Utc);
      instance.Time = dateTime;
      Player.Instance.facingDirection = Direction.South;
    }));
  }

  public void ResetWinterFest()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SoupBundle", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SoupCompleteCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BernardSecretSantaIntroCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BernardWinterFestIntroCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WinterFestFeastCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SecretSantaGaveGift", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SecretSantaGaveGoodGift", false);
  }
}
