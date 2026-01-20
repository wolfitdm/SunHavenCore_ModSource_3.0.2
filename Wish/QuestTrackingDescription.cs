// Decompiled with JetBrains decompiler
// Type: Wish.QuestTrackingDescription
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class QuestTrackingDescription : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  IPointerClickHandler
{
  public TextMeshProUGUI questName;
  public TextMeshProUGUI questDescription;
  public Image questImage;
  [SerializeField]
  private Image image;
  [SerializeField]
  private QuestText questTextPrefab;
  [SerializeField]
  private Transform questTextParent;
  private QuestAsset quest;

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!(bool) (Object) this.image)
      return;
    this.image.color = new Color(1f, 1f, 1f, 0.1f);
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!(bool) (Object) this.image)
      return;
    this.image.color = new Color(1f, 1f, 1f, 0.0f);
  }

  public void OnPointerClick(PointerEventData eventData) => this.OpenQuest();

  public void SetQuest(QuestAsset quest) => this.quest = quest;

  public void SetQuestText(List<string> questTexts, List<string> questCounts)
  {
    this.questTextParent.DestroyChildren();
    for (int index = 0; index < questTexts.Count; ++index)
    {
      string questText1 = questTexts[index];
      string questCount = questCounts[index];
      QuestText questText2 = Object.Instantiate<QuestText>(this.questTextPrefab, this.questTextParent);
      questText2.questTextTMP.text = questText1;
      questText2.questCountTMP.text = questCount;
    }
  }

  private void Update()
  {
    RectTransform transform = (RectTransform) this.transform;
  }

  private void OpenQuest() => Player.Instance.QuestList.OpenToQuest(this.quest);
}
