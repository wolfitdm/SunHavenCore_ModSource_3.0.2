// Decompiled with JetBrains decompiler
// Type: Wish.QuestNavigation
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class QuestNavigation : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  IPointerClickHandler
{
  public Image questImage;
  public TextMeshProUGUI questName;
  public TextMeshProUGUI questCompletionCount;
  private QuestAsset quest;
  public AudioClip hoverAudio;
  [SerializeField]
  private Image highlight;

  public void SetQuest(QuestAsset quest) => this.quest = quest;

  private void OnEnable() => this.questImage.SetNativeSize();

  public void OnPointerClick(PointerEventData eventData) => this.OpenQuest();

  public void OnPointerEnter(PointerEventData eventData)
  {
    this.Highlight(true);
    AudioManager.Instance.PlayAudio(this.hoverAudio, 0.5f);
  }

  public void OnPointerExit(PointerEventData eventData) => this.Highlight(false);

  public void Highlight(bool active) => this.highlight.enabled = active;

  private void OpenQuest() => Player.Instance.QuestList.OpenToQuest(this.quest);
}
