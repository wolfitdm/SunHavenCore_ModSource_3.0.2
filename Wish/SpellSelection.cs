// Decompiled with JetBrains decompiler
// Type: Wish.SpellSelection
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SpellSelection : 
  MonoBehaviour,
  IPointerExitHandler,
  IEventSystemHandler,
  IPointerEnterHandler
{
  [SerializeField]
  private int spellSlot = 1;
  [SerializeField]
  private ItemImage spellImage;
  [SerializeField]
  private ItemImage spellSelectionPrefab;
  [SerializeField]
  private List<SpellSelection> otherSpellSelection;
  [SerializeField]
  private UnityEngine.UI.Button exitButton;
  private Tween hideTween;
  [SerializeField]
  private List<Selectable> selectables = new List<Selectable>();

  private void Start()
  {
    this.spellImage.onPointerDown = new UnityAction(this.ToggleSpellSelection);
    this.gameObject.SetActive(false);
    UIHandler.OnInventoryClosed += new UnityAction(this.HideSpellSelection);
  }

  private void OnDestroy()
  {
    UIHandler.OnInventoryClosed -= new UnityAction(this.HideSpellSelection);
  }

  public void OnPointerEnter(PointerEventData eventData) => this.StopHideSpellSelection();

  public void OnPointerExit(PointerEventData eventData) => this.DelayHideSpellSelection();

  public void ToggleSpellSelection()
  {
    if (!this.gameObject.activeInHierarchy)
    {
      SingletonBehaviour<HelpTooltips>.Instance.ResetArrows();
      this.ShowSpellSelection();
    }
    else
      this.HideSpellSelection();
  }

  public void ShowSpellSelection()
  {
    foreach (SpellSelection spellSelection in this.otherSpellSelection)
      spellSelection?.gameObject.SetActive(false);
    this.GetSpellSelectionDropDown();
    if (!this.gameObject.activeInHierarchy)
      this.transform.DOScale(1f, 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutSine).From(0.65f).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    this.gameObject.SetActive(true);
  }

  public void HideSpellSelection()
  {
    this.gameObject.SetActive(false);
    if (!MouseVisualManager.UsingController)
      return;
    EventSystem.current.SetSelectedGameObject(this.spellImage.gameObject);
  }

  public void DelayHideSpellSelection()
  {
    Tween hideTween = this.hideTween;
    if (hideTween != null)
      hideTween.Kill();
    this.hideTween = DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.gameObject.SetActive(false)));
  }

  public void StopHideSpellSelection()
  {
    Tween hideTween = this.hideTween;
    if (hideTween == null)
      return;
    hideTween.Kill();
  }

  private void GetSpellSelectionDropDown()
  {
    foreach (Component selectable in this.selectables)
      DestroyUtilities.DestroyDebug((Object) selectable.gameObject);
    this.selectables = new List<Selectable>();
    if (PlaySettingsManager.PlaySettings.unlockAllSpells)
    {
      this.SetupSpellSelection(305);
      this.SetupSpellSelection(304);
      this.SetupSpellSelection(301);
      this.SetupSpellSelection(303);
      this.SetupSpellSelection(306);
      this.SetupSpellSelection(302);
      this.SetupSpellSelection(307);
      this.SetupSpellSelection(308);
      this.SetupSpellSelection(309);
      this.SetupSpellSelection(310);
      this.SetupSpellSelection(357);
      this.SetupSpellSelection(350);
    }
    else
    {
      this.SetupSpellSelection(309, GameSave.Fishing.GetNode("Fishing7a"));
      this.SetupSpellSelection(308, GameSave.Exploration.GetNode("Exploration5b"));
      this.SetupSpellSelection(303, GameSave.Farming.GetNode("Farming7a"));
      this.SetupSpellSelection(306, GameSave.Farming.GetNode("Farming5a"));
      this.SetupSpellSelection(302, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Mining].GetNode("Mining4a"));
      this.SetupSpellSelection(307, GameSave.Combat.GetNode("Combat10d"));
      this.SetupSpellSelection(310, GameSave.Combat.GetNode("Combat10a"));
      this.SetupSpellSelection(301, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Combat].GetNode("Combat7a"));
      this.SetupSpellSelection(304, GameSave.Combat.GetNode("Combat5a"));
      this.SetupSpellSelection(305, GameSave.Combat.GetNode("Combat1a"));
      this.SetupSpellSelection(357, SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedTeleport"));
      this.SetupSpellSelection(350, GameSave.CurrentCharacter.race == (byte) 6, false);
      this.SetupSpellSelection(351, GameSave.CurrentCharacter.race == (byte) 5, false);
      this.SetupSpellSelection(352, GameSave.CurrentCharacter.race == (byte) 4, false);
    }
    for (int index = 0; index < this.selectables.Count; ++index)
    {
      Selectable selectable = this.selectables[index];
      Navigation navigation1 = new Navigation();
      navigation1.mode = Navigation.Mode.Explicit;
      Navigation navigation2 = navigation1;
      if (index >= 2)
        navigation2.selectOnUp = this.selectables[index - 2];
      if (index < this.selectables.Count - 2)
        navigation2.selectOnDown = this.selectables[index + 2];
      if (index % 2 == 0 && index < this.selectables.Count - 1)
        navigation2.selectOnRight = this.selectables[index + 1];
      if (index % 2 == 1)
        navigation2.selectOnLeft = this.selectables[index - 1];
      if (index == 1)
      {
        navigation2.selectOnUp = (Selectable) this.exitButton;
        UnityEngine.UI.Button exitButton = this.exitButton;
        navigation1 = new Navigation();
        navigation1.mode = Navigation.Mode.Explicit;
        navigation1.selectOnDown = selectable;
        Navigation navigation3 = navigation1;
        exitButton.navigation = navigation3;
      }
      selectable.navigation = navigation2;
    }
  }

  private void SetupSpellSelection(int item, bool active = true, bool showIfNotActive = true)
  {
    if (!showIfNotActive && !active)
      return;
    ItemImage itemImage = Object.Instantiate<ItemImage>(this.spellSelectionPrefab, this.transform);
    itemImage.Initialize(item);
    if (active)
    {
      itemImage.onPointerDown += (UnityAction) (() => Player.Instance.SetSpell((ushort) item, this.spellSlot));
      itemImage.GetComponent<CanvasGroup>().alpha = 1f;
    }
    else
      itemImage.GetComponent<CanvasGroup>().alpha = 0.4f;
    itemImage.GetComponent<EventTrigger>().triggers[0].callback.AddListener((UnityAction<BaseEventData>) (eventData => this.HideSpellSelection()));
    this.selectables.Add(itemImage.GetComponent<Selectable>());
  }
}
