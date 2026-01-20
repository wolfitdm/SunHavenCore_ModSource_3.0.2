// Decompiled with JetBrains decompiler
// Type: Wish.NivaraQuestCrop
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class NivaraQuestCrop : QuestCrop, IInteractable
{
  [SerializeField]
  protected GameObject wateredObjects;
  [SerializeField]
  protected GameObject plantedObjects;
  [SerializeField]
  protected GameObject infusedObjects;
  [SerializeField]
  protected List<Sprite> plantStages;
  [SerializeField]
  protected MeshGenerator plantMeshGen;
  protected Wish.Quest questLoaded;

  public override bool DeactivateOnComplete => true;

  public override void LoadQuest(Wish.Quest questToLoad)
  {
    this.questLoaded = questToLoad;
    this.UpdateVisuals();
    this.UpdatePosition();
  }

  private bool IsPlanted
  {
    get => this.questLoaded != null && (double) this.questLoaded.GetProgress("planted") >= 1.0;
  }

  private bool IsWatered
  {
    get => this.questLoaded != null && (double) this.questLoaded.GetProgress("watered") >= 1.0;
  }

  private bool IsInfused
  {
    get => this.questLoaded != null && (double) this.questLoaded.GetProgress("infused") >= 1.0;
  }

  private void Watered() => this.wateredObjects.SetActive(true);

  private void Planted() => this.plantedObjects.SetActive(true);

  private void Infused() => this.infusedObjects.SetActive(true);

  public void Plant()
  {
    Player.Instance.Inventory.RemoveItem(12033, 1);
    Player.Instance.QuestList.GetQuest(this.quest.name).progress["planted"] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name]["planted"] = BitConverter.GetBytes(1f);
    this.Planted();
    if (!this.IsWatered || !this.IsPlanted || !this.IsInfused)
      return;
    Player.Instance.QuestList.CompleteQuest("NivarasLessonGrowth2Quest");
  }

  public override bool Water()
  {
    Player.Instance.QuestList.GetQuest(this.quest.name).progress["watered"] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name]["watered"] = BitConverter.GetBytes(1f);
    this.Watered();
    if (this.IsPlanted)
      DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
      {
        this.plantMeshGen.sprite = this.plantStages[1];
        this.plantMeshGen.SetDefault();
        this.plantedObjects.transform.DOScale(new Vector3(1f, 1.15f, 1f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
      }));
    if (this.IsWatered && this.IsPlanted && this.IsInfused)
      Player.Instance.QuestList.CompleteQuest("NivarasLessonGrowth2Quest");
    return true;
  }

  public void Infuse()
  {
    Player.Instance.QuestList.GetQuest(this.quest.name).progress["infused"] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name]["infused"] = BitConverter.GetBytes(1f);
    this.Infused();
    if (!this.IsWatered || !this.IsPlanted || !this.IsInfused)
      return;
    Player.Instance.QuestList.CompleteQuest("NivarasLessonGrowth2Quest");
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (!this.IsPlanted)
    {
      this.Plant();
      if (!this.IsWatered)
        return;
      DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
      {
        this.plantMeshGen.sprite = this.plantStages[1];
        this.plantMeshGen.SetDefault();
        this.plantedObjects.transform.DOScale(new Vector3(1f, 1.15f, 1f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
      }));
    }
    else
      this.Infuse();
  }

  private void UpdateVisuals()
  {
    this.wateredObjects.SetActive(false);
    this.plantedObjects.SetActive(false);
    this.infusedObjects.SetActive(false);
    if (this.IsWatered)
    {
      this.Watered();
      this.plantMeshGen.sprite = this.plantStages[1];
    }
    else
      this.plantMeshGen.sprite = this.plantStages[0];
    if (this.IsInfused)
      this.Infused();
    if (this.IsPlanted)
      this.Planted();
    this.plantMeshGen.SetDefault();
    this.StartCoroutine(this.DelaySetInfusionGraphics());
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public override InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.IsPlanted ? "Infuse" : "Plant"
        },
        canInteract = !this.IsPlanted || !this.IsInfused
      };
    }
  }

  private IEnumerator DelaySetInfusionGraphics()
  {
    yield return (object) null;
    this.plantMeshGen.GetComponent<Renderer>().material.SetFloat("_Saturation", 0.5f);
  }
}
