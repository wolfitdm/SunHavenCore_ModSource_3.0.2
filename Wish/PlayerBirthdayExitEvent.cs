// Decompiled with JetBrains decompiler
// Type: Wish.PlayerBirthdayExitEvent
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PlayerBirthdayExitEvent : MonoBehaviour
{
  private void OnTriggerEnter2D(Collider2D collider)
  {
    Player component = collider.GetComponent<Player>();
    if (!(bool) (UnityEngine.Object) component || !component.IsOwner)
      return;
    Player.Instance.AddPauseObject("birthdayEvent");
    DialogueController.Instance.CancelDialogue();
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() =>
    {
      DialogueController.Instance.SetDefaultBox();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Birthday_Exit_Dialogue
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.StayALittleLonger),
              action = (UnityAction) (() => { })
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.ReadyToLeave),
              action = (UnityAction) (() => this.ExitEvent())
            }
          }
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("birthdayEvent")), ignoreDialogueOnGoing: true);
    }));
  }

  private void ExitEvent()
  {
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() =>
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
      Player.Instance.QuestList.CompleteQuest("PlayerBirthdayQuest");
    }), (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
  }
}
