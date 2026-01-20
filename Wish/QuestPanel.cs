// Decompiled with JetBrains decompiler
// Type: Wish.QuestPanel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class QuestPanel : MonoBehaviour
{
  public TextMeshProUGUI questDescription;
  public TextMeshProUGUI questProgress;
  public TextMeshProUGUI questCompleteTMP;
  public TextMeshProUGUI questNameTMP;
  public TextMeshProUGUI npcName;
  public Image npcImage;
  public GameObject npcPortrait;
  public Image trackingImage;
  public UnityEngine.UI.Button abandonButton;
  public UnityEngine.UI.Button trackingButton;
  public Sprite checkBoxOn;
  public Sprite checkBoxOff;
  public Image highlightImage;
  public Image questImage;
  public RectTransform descriptionRect;
  public RectTransform toDoRect;
  [SerializeField]
  private Sprite npcBackground;
  [SerializeField]
  private Sprite noNPCBackground;
  [SerializeField]
  private Image backgroundImage;

  private void OnEnable()
  {
    this.questImage.SetNativeSize();
    this.npcImage.SetNativeSize();
  }

  public void SetNPCType(bool hasNPC)
  {
    this.backgroundImage.sprite = hasNPC ? this.npcBackground : this.noNPCBackground;
    this.npcPortrait.SetActive(hasNPC);
    this.descriptionRect.sizeDelta = new Vector2(hasNPC ? 128f : 180f, this.descriptionRect.sizeDelta.y);
    this.toDoRect.anchoredPosition = new Vector2(hasNPC ? 52f : 104f, this.toDoRect.anchoredPosition.y);
  }

  public void SetTracking(bool tracking)
  {
    this.trackingImage.sprite = tracking ? this.checkBoxOn : this.checkBoxOff;
  }

  public void Highlight()
  {
    DOTweenModuleUI.DOColor(this.highlightImage, new Color(this.highlightImage.color.r, this.highlightImage.color.g, this.highlightImage.color.b, 0.3f), 0.12f).From<Color, Color, ColorOptions>(new Color(this.highlightImage.color.r, this.highlightImage.color.g, this.highlightImage.color.b, 0.0f)).SetLoops<TweenerCore<Color, Color, ColorOptions>>(2, LoopType.Yoyo).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true);
    this.transform.DOScale(new Vector3(1.06f, 1.06f, 1.06f), 0.12f).From<Vector3, Vector3, VectorOptions>(Vector3.one).SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(2, LoopType.Yoyo).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
  }
}
