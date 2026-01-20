// Decompiled with JetBrains decompiler
// Type: Wish.QuestPlaceable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class QuestPlaceable : Entity, IInteractable, IQuestItem
{
  [SerializeField]
  private ItemData itemToPlace;
  [SerializeField]
  private QuestAsset quest;
  [SerializeField]
  private string progressTrigger;
  private bool interacted;
  private Collider2D collider;

  public bool DeactivateOnComplete => true;

  protected virtual void Start() => this.collider = this.GetComponent<Collider2D>();

  protected virtual void Update()
  {
    int num = (bool) (UnityEngine.Object) Player.Instance ? 1 : 0;
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacted || !Player.Instance.Inventory.HasEnough(this.itemToPlace.id, 1))
      return;
    Player.Instance.Inventory.RemoveItem(this.itemToPlace.id, 1);
    Player.Instance.QuestList.GetQuest(this.quest.name).progress[this.progressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.progressTrigger] = BitConverter.GetBytes(1f);
    this.interacted = true;
    this.UpdateVisual();
  }

  private void UpdateVisual()
  {
    MeshGenerator componentInChildren = this.GetComponentInChildren<MeshGenerator>();
    componentInChildren.GenerateMesh();
    componentInChildren.GetComponent<MeshRenderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, this.interacted ? 1f : 0.5f));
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

  public Transform Transform => this.transform;

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          "Place Jun's Flower"
        },
        canInteract = !this.interacted && Player.Instance.Inventory.HasEnough(this.itemToPlace.id, 1)
      };
    }
  }

  public QuestAsset Quest => this.quest;

  public GameObject GameObject => this.gameObject;

  public void LoadQuest(Wish.Quest questToLoad)
  {
    byte[] numArray;
    if (questToLoad.progress.TryGetValue(this.progressTrigger, out numArray) && numArray != null && (double) BitConverter.ToSingle(numArray, 0) >= 1.0)
      this.interacted = true;
    this.UpdateVisual();
  }

  protected virtual void OnMouseOver()
  {
  }

  private void OnMouseExit()
  {
  }
}
