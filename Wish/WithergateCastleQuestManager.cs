// Decompiled with JetBrains decompiler
// Type: Wish.WithergateCastleQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WithergateCastleQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private NPCAI aeacusWitherball;
  [SerializeField]
  private Cutscene aeacusWitherballCutscene;
  private bool aeacusWitherballActive;

  public int Order => 80 /*0x50*/;

  public void Initialize()
  {
    this.SpawnAeacusWitherball(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
  }

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnAeacusWitherball);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnAeacusWitherball);
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnAeacusWitherball);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnAeacusWitherball);
  }

  private void SpawnAeacusWitherball(int hour, int minute)
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Fall || DayCycle.MonthDay != 7 || (this.aeacusWitherballActive || hour < 18 || hour > 23 || !Player.Instance.QuestList.HasQuest("Witherball1Quest")) && (this.aeacusWitherballActive || hour < 18 || hour > 23 || !Player.Instance.QuestList.HasQuest("Witherball2Quest")))
      return;
    this.aeacusWitherball.gameObject.SetActive(true);
    this.aeacusWitherballActive = true;
    this.aeacusWitherball.QuestReadyToTurnIn("Witherball1Quest");
    this.aeacusWitherball.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        this.IsMarriedToDarius()
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LeadTheWay),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("Witherball1Quest");
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(18, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              this.aeacusWitherballCutscene.Begin();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnAeacusWitherball(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.aeacusWitherball || hour >= 18 && hour <= 23)
      return;
    this.aeacusWitherball.gameObject.SetActive(false);
    this.aeacusWitherballActive = false;
  }

  private string IsMarriedToDarius()
  {
    string progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith");
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Married") && progressStringCharacter == "Darius" ? ScriptLocalization.Witherball_Attend_D2 : ScriptLocalization.Witherball_Attend_D1;
  }
}
