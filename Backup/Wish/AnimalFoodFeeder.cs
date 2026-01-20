// Decompiled with JetBrains decompiler
// Type: Wish.AnimalFoodFeeder
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class AnimalFoodFeeder : Decoration, IInteractable
{
  [SerializeField]
  private GameObject foodGraphic;
  private BoolData data;

  public override int UpdateOrder => 80 /*0x50*/;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (!this.data.active)
    {
      if (AnimalFoodFeeder.PlayerHasFood())
      {
        Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
        this.Activate();
      }
      else
      {
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
        SingletonBehaviour<NotificationStack>.Instance.SendNotification("Requires Animal Food!");
      }
    }
    else
    {
      if (!this.data.active || AnimalFoodFeeder.PlayerHasFood())
        return;
      this.data.active = false;
      Player.Instance.Inventory.AddItem(13201, 1, true);
      this.SetGraphics();
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }
  }

  public void Activate()
  {
    this.data.active = true;
    this.SetGraphics();
    this.Animate();
    this.SaveMeta();
    this.SendNewMeta(this.meta);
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
          !this.data.active ? "Place" : "Take"
        }
      };
    }
  }

  private static bool PlayerHasFood() => Player.Instance.CurrentItem.ID() == 13201;

  public bool CanActivate() => this.data != null && !this.data.active;

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<BoolData>(decorationData.meta, ref this.data))
    {
      this.data.active = false;
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }
    this.SetGraphics();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<BoolData>(this.data);
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    int num = this.data.active ? 1 : 0;
    if (!Decoration.DeserializeMeta<BoolData>(newMeta, ref this.data))
      this.data.active = false;
    if (num == 0 && this.data.active)
      this.Animate();
    this.SetGraphics();
    this.SaveMeta();
  }

  private IEnumerator Feed()
  {
    AnimalFoodFeeder animalFoodFeeder = this;
    yield return (object) new WaitForSeconds(2f);
    while (true)
    {
      if (!animalFoodFeeder.data.active)
      {
        yield return (object) new WaitForSeconds(2f);
      }
      else
      {
        foreach (KeyValuePair<AnimalPositionData, Animal> keyValuePair in (IEnumerable<KeyValuePair<AnimalPositionData, Animal>>) SingletonBehaviour<NPCManager>.Instance.animals.OrderBy<KeyValuePair<AnimalPositionData, Animal>, byte>((Func<KeyValuePair<AnimalPositionData, Animal>, byte>) (pair => pair.Key.hunger)))
        {
          if (animalFoodFeeder.data.active && (int) keyValuePair.Key.scene == (int) animalFoodFeeder.sceneID && keyValuePair.Key.Hungry)
          {
            keyValuePair.Value.AutoFeedAnimal();
            animalFoodFeeder.data.active = false;
            animalFoodFeeder.SetGraphics();
            animalFoodFeeder.SaveMeta();
            animalFoodFeeder.SendNewMeta(animalFoodFeeder.meta);
            yield return (object) new WaitForSeconds(1f);
          }
        }
      }
      yield return (object) new WaitForSeconds(1f);
    }
  }

  private void SetGraphics() => this.foodGraphic.SetActive(this.data.active);

  private void Animate()
  {
    this.foodGraphic.transform.DOScale(Vector3.one, 0.4f).From<Vector3, Vector3, VectorOptions>(new Vector3(0.5f, 0.5f, 0.5f)).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
  }
}
