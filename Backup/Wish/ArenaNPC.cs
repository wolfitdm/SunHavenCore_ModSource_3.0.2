// Decompiled with JetBrains decompiler
// Type: Wish.ArenaNPC
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.Utilities;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ArenaNPC : NPCInteractable
{
  public ArenaBossStartCutscene bossStartCutscene;
  public static string currentBoss;
  private bool leave;
  private string bossName;

  private void Start()
  {
    if ((bool) (Object) Player.Instance)
      this.GetBoss();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.GetBoss);
  }

  private void OnDestroy() => ArenaNPC.currentBoss = "";

  public static void GetNewArenaBoss()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressStringWorld("ArenaBoss", Wish.Utilities.Chance(0.333333343f) ? "SnakeBoss" : (Wish.Utilities.Chance(0.5f) ? "CandyBoss" : "TreeBoss"));
  }

  private void GetBoss()
  {
    this.bossName = SingletonBehaviour<GameSave>.Instance.GetProgressStringWorld("ArenaBoss");
    if (this.bossName.IsNullOrWhitespace() || !this.bossName.Contains("Boss"))
    {
      ArenaNPC.GetNewArenaBoss();
      this.bossName = SingletonBehaviour<GameSave>.Instance.GetProgressStringWorld("ArenaBoss");
    }
    this.SetBoss(this.bossName);
  }

  public void SetBoss(string bossName)
  {
    this.bossStartCutscene.bossToSpawn = bossName;
    ArenaNPC.currentBoss = bossName;
    this.bossName = bossName;
    SingletonBehaviour<GameSave>.Instance.SetProgressStringWorld("ArenaBoss", bossName);
  }

  public void SetLeaveDialogue() => this.leave = true;

  protected override DialogueNode GetDialogue()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("BossInProgress2"))
      return new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Arena_Raimi_BattleStarted
        }
      };
    if (this.leave)
      return new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Arena_Raimi_ReadyToLeave
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Yes_),
              action = (UnityAction) (() =>
              {
                DialogueController.Instance.CancelDialogue(false);
                SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(149.375f, 248.3713f), "Arena", onFade: (UnityAction) (() =>
                {
                  this.leave = false;
                  this.transform.position = new Vector3(149.375f, 252.3782f);
                }), fadeType: SceneFadeType.Fade);
              })
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.NotYet)
            }
          }
        }
      };
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Arena_Raimi_LookingForFight
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Arena_Raimi_HereForAFight),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              if (DayCycle.Weekday != 2 && DayCycle.Weekday != 6)
                DialogueController.Instance.PushDialogue(this.GetNotCorrectDayDialogue());
              else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("CompleteArenaBoss"))
                DialogueController.Instance.PushDialogue(this.GetAlreadyBeatBossDialogue());
              else
                DialogueController.Instance.PushDialogue(this.GetFightDialogue());
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Arena_Raimi_GetRules),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetRulesDialogue());
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Arena_Raimi_GetArenaInfo),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetAboutDialogue());
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Arena_Raimi_OhNothing)
          }
        }
      }
    };
  }

  protected DialogueNode GetFightDialogue()
  {
    string str = Regex.Replace(ScriptLocalization.Arena_Raimi_Challenger, "1111", this.GetBossName()) ?? "";
    return new DialogueNode()
    {
      dialogueText = new List<string>() { str },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Arena_Raimi_Easy),
            action = (UnityAction) (() =>
            {
              this.SetBoss(ArenaNPC.ReplaceNumberInString(this.bossName, 0));
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetConfirmFightDialogue());
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Arena_Raimi_Medium),
            action = (UnityAction) (() =>
            {
              this.SetBoss(ArenaNPC.ReplaceNumberInString(this.bossName, 1));
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetConfirmFightDialogue());
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Arena_Raimi_Hard),
            action = (UnityAction) (() =>
            {
              this.SetBoss(ArenaNPC.ReplaceNumberInString(this.bossName, 2));
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetConfirmFightDialogue());
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Arena_Raimi_Champion),
            action = (UnityAction) (() =>
            {
              this.SetBoss(ArenaNPC.ReplaceNumberInString(this.bossName, 3));
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetConfirmFightDialogue());
            })
          }
        }
      }
    };
  }

  public static string ReplaceNumberInString(string input, int numberToReplaceWith)
  {
    return Regex.Replace(input, "\\d", "") + numberToReplaceWith.ToString();
  }

  private string GetBossName()
  {
    if (this.bossName.Contains("SnakeBoss"))
      return ScriptLocalization.Enemy_Tyrantviper;
    if (this.bossName.Contains("CandyBoss"))
      return ScriptLocalization.Enemy_CandySlime;
    return this.bossName.Contains("TreeBoss") ? ScriptLocalization.Enemy_OakGuardian : this.bossName;
  }

  protected DialogueNode GetFightMonsterDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.ArenaBossStart_D1
      }
    };
  }

  protected DialogueNode GetFightEachOtherDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Arena_Raimi_LetBattleBegin
      }
    };
  }

  protected DialogueNode GetAlreadyBeatBossDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Arena_Raimi_Completed
      }
    };
  }

  protected DialogueNode GetNotCorrectDayDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Arena_Raimi_NoBattle
      }
    };
  }

  protected DialogueNode GetConfirmFightDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Arena_Raimi_ReadyToStart
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.FriendsToNelvari4_O02),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              this.bossStartCutscene.start = true;
              this.bossStartCutscene.Begin();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_ConfrontingDynus_Option_04),
            action = (UnityAction) (() => this.bossStartCutscene.start = false)
          }
        }
      }
    };
  }

  protected DialogueNode GetRulesDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Arena_Raimi_Rules
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ISee),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetDialogue());
            })
          }
        }
      }
    };
  }

  protected DialogueNode GetAboutDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Arena_Raimi_ArenaInfo
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ISee),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetDialogue());
            })
          }
        }
      }
    };
  }
}
