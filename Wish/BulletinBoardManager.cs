// Decompiled with JetBrains decompiler
// Type: Wish.BulletinBoardManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BulletinBoardManager : SingletonBehaviour<BulletinBoardManager>
{
  [SerializeField]
  private List<QuestAsset> sunHavenBulletinBoardQuests;
  [SerializeField]
  private List<QuestAsset> withergateBulletinBoardQuests;
  [SerializeField]
  private List<QuestAsset> nelvariBulletinBoardQuests;
  [SerializeField]
  private List<QuestAsset> brinestoneBulletinBoardQuests;
  [SerializeField]
  private List<QuestAsset> greatCityBulletinBoardQuests;
  [SerializeField]
  private List<QuestAsset> barracksCommissionQuests;
  private List<QuestAsset> currentSunHavenTasks;
  private Dictionary<BulletinBoardType, List<QuestAsset>> currentTasks = new Dictionary<BulletinBoardType, List<QuestAsset>>();
  private List<QuestAsset> currentBarracksTasks;

  private void Start()
  {
    if ((bool) (Object) Player.Instance)
    {
      this.GenerateDailyTasks(BulletinBoardType.SunHaven);
      this.GenerateDailyTasks(BulletinBoardType.Nelvari);
      this.GenerateDailyTasks(BulletinBoardType.Withergate);
      this.GenerateDailyTasks(BulletinBoardType.Brinestone);
      this.GenerateDailyTasks(BulletinBoardType.GreatCity);
    }
    else
      Player.OnPlayerInitializedAsOwner += (UnityAction) (() =>
      {
        this.GenerateDailyTasks(BulletinBoardType.SunHaven);
        this.GenerateDailyTasks(BulletinBoardType.Nelvari);
        this.GenerateDailyTasks(BulletinBoardType.Withergate);
        this.GenerateDailyTasks(BulletinBoardType.Brinestone);
        this.GenerateDailyTasks(BulletinBoardType.GreatCity);
      });
  }

  public void GenerateTravelingMerchants()
  {
    int num1 = -1;
    for (int index = 0; index < 2; ++index)
    {
      int num2;
      do
      {
        num2 = Random.Range(1, 4);
      }
      while (num2 == num1);
      if (index == 0)
        num1 = num2;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("travelingmerchant" + index.ToString(), num2);
    }
  }

  public void GenerateDailyTasks(BulletinBoardType boardType)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter($"Accepted{boardType.ToString()}Task{0.ToString()}", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter($"Accepted{boardType.ToString()}Task{1.ToString()}", false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BulletinBoardOpened") && boardType == BulletinBoardType.SunHaven)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter(boardType.ToString() + "Task0", "TopisBridgeQuest");
      SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter(boardType.ToString() + "Task1", "PracticeApplesQuest");
    }
    else
    {
      List<QuestAsset> bulletinBoardQuests;
      switch (boardType)
      {
        case BulletinBoardType.Withergate:
          bulletinBoardQuests = this.withergateBulletinBoardQuests;
          break;
        case BulletinBoardType.Nelvari:
          bulletinBoardQuests = this.nelvariBulletinBoardQuests;
          break;
        case BulletinBoardType.Brinestone:
          bulletinBoardQuests = this.brinestoneBulletinBoardQuests;
          break;
        case BulletinBoardType.GreatCity:
          bulletinBoardQuests = this.greatCityBulletinBoardQuests;
          break;
        default:
          bulletinBoardQuests = this.sunHavenBulletinBoardQuests;
          break;
      }
      List<QuestAsset> currentQuests = this.currentTasks[boardType] = new List<QuestAsset>();
      QuestAsset viableTask1 = this.GenerateViableTask(ref bulletinBoardQuests, ref currentQuests);
      currentQuests.Add(viableTask1);
      SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter(boardType.ToString() + "Task0", viableTask1.name);
      QuestAsset viableTask2 = this.GenerateViableTask(ref bulletinBoardQuests, ref currentQuests);
      currentQuests.Add(viableTask2);
      SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter(boardType.ToString() + "Task1", viableTask2.name);
    }
  }

  public void GenerateSetDailyTasks(
    BulletinBoardType boardType,
    string questName1,
    string questName2)
  {
    QuestAsset quest1 = SingletonBehaviour<QuestManager>.Instance.GetQuest(questName1);
    QuestAsset quest2 = SingletonBehaviour<QuestManager>.Instance.GetQuest(questName2);
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter(boardType.ToString() + "Task0", quest1.name);
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter(boardType.ToString() + "Task1", quest2.name);
    Object.FindObjectOfType<BulletinBoard>().Initialize();
  }

  private QuestAsset GenerateViableTask(
    ref List<QuestAsset> possibleQuestList,
    ref List<QuestAsset> currentQuests)
  {
    List<QuestAsset> list1 = possibleQuestList.ToList<QuestAsset>();
    List<int> list2 = Enumerable.Range(0, list1.Count).ToList<int>();
    list2.Shuffle<int>();
    QuestAsset viableTask = (QuestAsset) null;
    using (List<int>.Enumerator enumerator1 = list2.GetEnumerator())
    {
label_13:
      while (enumerator1.MoveNext())
      {
        int current = enumerator1.Current;
        viableTask = list1[current];
        if (!currentQuests.Contains(viableTask) && !Player.Instance.QuestList.HasQuest(viableTask.name))
        {
          foreach (Progress progressRequirement in viableTask.characterProgressRequirements)
          {
            if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(progressRequirement.progressID))
              goto label_13;
          }
          using (List<Progress>.Enumerator enumerator2 = viableTask.worldProgressRequirements.GetEnumerator())
          {
            while (enumerator2.MoveNext())
            {
              if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(enumerator2.Current.progressID))
                goto label_13;
            }
            break;
          }
        }
      }
    }
    return viableTask;
  }

  public void GenerateWeeklyBarracksTasks()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("barrackstask", false);
    this.currentBarracksTasks = new List<QuestAsset>();
    QuestAsset viableTask = this.GenerateViableTask(ref this.barracksCommissionQuests, ref this.currentBarracksTasks);
    this.currentBarracksTasks.Add(viableTask);
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("barrackstask", viableTask.name);
  }

  public QuestAsset GetTask(int taskNum, BulletinBoardType boardType)
  {
    string progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter($"{boardType.ToString()}Task{taskNum.ToString()}");
    if (progressStringCharacter.IsNullOrWhitespace())
    {
      this.GenerateDailyTasks(boardType);
      progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter($"{boardType.ToString()}Task{taskNum.ToString()}");
    }
    return SingletonBehaviour<QuestManager>.Instance.GetQuest(progressStringCharacter);
  }

  public QuestAsset GetBarracksTask()
  {
    string progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("barrackstask");
    if (progressStringCharacter.IsNullOrWhitespace())
    {
      this.GenerateWeeklyBarracksTasks();
      progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("barrackstask");
    }
    return SingletonBehaviour<QuestManager>.Instance.GetQuest(progressStringCharacter);
  }
}
