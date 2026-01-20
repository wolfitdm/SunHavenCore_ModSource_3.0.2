// Decompiled with JetBrains decompiler
// Type: Wish.ArenaChest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ArenaChest : Decoration, IInteractable
{
  protected Animator animator;
  [SerializeField]
  protected Collider2D collider;
  [SerializeField]
  protected bool dropOnSpawn;
  private bool opened;

  protected override void Awake()
  {
    base.Awake();
    this.animator = this.GetComponentInChildren<Animator>();
  }

  public void Open() => this.StartCoroutine(this.OpenRoutine());

  public void Close()
  {
    if (!(bool) (Object) this.animator)
      return;
    this.animator.SetBool("Open", false);
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!this.dropOnSpawn)
      return;
    this.Drop();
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
    if ((bool) (Object) this.animator)
      this.animator.SetBool("Open", true);
    this.GiveItems();
  }

  protected IEnumerator OpenRoutine()
  {
    ArenaChest arenaChest = this;
    arenaChest.SendNewMeta(arenaChest.meta);
    arenaChest.GiveItems();
    yield return (object) new WaitForSeconds(1.5f);
    SingletonBehaviour<GameManager>.Instance?.DeleteObjectSubTile(arenaChest.Position, arenaChest.Size, (int) ScenePortalManager.ActiveSceneIndex);
  }

  private void GiveItems()
  {
    if (this.opened)
      return;
    (List<SerializedItemDataAmount>, List<SerializedItemDataAmount>) tuple = ArenaChest.HandleArenaBossDrops();
    SingletonBehaviour<QuestRewards>.Instance.SetRewards(tuple.Item1, tuple.Item2, (UnityAction) null);
    SingletonBehaviour<QuestRewards>.Instance.EnableRewardsPopup();
    this.opened = true;
  }

  private static (List<SerializedItemDataAmount>, List<SerializedItemDataAmount>) HandleArenaBossDrops()
  {
    List<SerializedItemDataAmount> serializedItemDataAmountList1;
    List<SerializedItemDataAmount> serializedItemDataAmountList2;
    switch (SingletonBehaviour<GameSave>.Instance.GetProgressStringWorld("ArenaBoss"))
    {
      case "CandyBoss1":
      case "SnakeBoss1":
      case "TreeBoss1":
        List<SerializedItemDataAmount> serializedItemDataAmountList3 = new List<SerializedItemDataAmount>();
        SerializedItemDataAmount serializedItemDataAmount1 = new SerializedItemDataAmount();
        serializedItemDataAmount1.amount = 1;
        serializedItemDataAmount1.id = 3094;
        serializedItemDataAmountList3.Add(serializedItemDataAmount1);
        SerializedItemDataAmount serializedItemDataAmount2 = new SerializedItemDataAmount();
        serializedItemDataAmount2.amount = 1;
        serializedItemDataAmount2.id = 3093;
        serializedItemDataAmountList3.Add(serializedItemDataAmount2);
        serializedItemDataAmountList1 = serializedItemDataAmountList3;
        List<SerializedItemDataAmount> serializedItemDataAmountList4 = new List<SerializedItemDataAmount>();
        SerializedItemDataAmount serializedItemDataAmount3 = new SerializedItemDataAmount();
        serializedItemDataAmount3.amount = 1000;
        serializedItemDataAmount3.id = 60000;
        serializedItemDataAmountList4.Add(serializedItemDataAmount3);
        SerializedItemDataAmount serializedItemDataAmount4 = new SerializedItemDataAmount();
        serializedItemDataAmount4.amount = 15;
        serializedItemDataAmount4.id = 18013;
        serializedItemDataAmountList4.Add(serializedItemDataAmount4);
        SerializedItemDataAmount serializedItemDataAmount5 = new SerializedItemDataAmount();
        serializedItemDataAmount5.amount = 1;
        serializedItemDataAmount5.id = 3090;
        serializedItemDataAmountList4.Add(serializedItemDataAmount5);
        SerializedItemDataAmount serializedItemDataAmount6 = new SerializedItemDataAmount();
        serializedItemDataAmount6.amount = 1;
        serializedItemDataAmount6.id = 3091;
        serializedItemDataAmountList4.Add(serializedItemDataAmount6);
        serializedItemDataAmountList2 = serializedItemDataAmountList4;
        break;
      case "CandyBoss2":
      case "SnakeBoss2":
      case "TreeBoss2":
        List<SerializedItemDataAmount> serializedItemDataAmountList5 = new List<SerializedItemDataAmount>();
        SerializedItemDataAmount serializedItemDataAmount7 = new SerializedItemDataAmount();
        serializedItemDataAmount7.amount = 1;
        serializedItemDataAmount7.id = 3094;
        serializedItemDataAmountList5.Add(serializedItemDataAmount7);
        SerializedItemDataAmount serializedItemDataAmount8 = new SerializedItemDataAmount();
        serializedItemDataAmount8.amount = 1;
        serializedItemDataAmount8.id = 3093;
        serializedItemDataAmountList5.Add(serializedItemDataAmount8);
        serializedItemDataAmountList1 = serializedItemDataAmountList5;
        List<SerializedItemDataAmount> serializedItemDataAmountList6 = new List<SerializedItemDataAmount>();
        SerializedItemDataAmount serializedItemDataAmount9 = new SerializedItemDataAmount();
        serializedItemDataAmount9.amount = 1500;
        serializedItemDataAmount9.id = 60000;
        serializedItemDataAmountList6.Add(serializedItemDataAmount9);
        SerializedItemDataAmount serializedItemDataAmount10 = new SerializedItemDataAmount();
        serializedItemDataAmount10.amount = 15;
        serializedItemDataAmount10.id = 18013;
        serializedItemDataAmountList6.Add(serializedItemDataAmount10);
        SerializedItemDataAmount serializedItemDataAmount11 = new SerializedItemDataAmount();
        serializedItemDataAmount11.amount = 2;
        serializedItemDataAmount11.id = 3090;
        serializedItemDataAmountList6.Add(serializedItemDataAmount11);
        SerializedItemDataAmount serializedItemDataAmount12 = new SerializedItemDataAmount();
        serializedItemDataAmount12.amount = 2;
        serializedItemDataAmount12.id = 3091;
        serializedItemDataAmountList6.Add(serializedItemDataAmount12);
        serializedItemDataAmountList2 = serializedItemDataAmountList6;
        break;
      case "CandyBoss3":
      case "SnakeBoss3":
      case "TreeBoss3":
        List<SerializedItemDataAmount> serializedItemDataAmountList7 = new List<SerializedItemDataAmount>();
        SerializedItemDataAmount serializedItemDataAmount13 = new SerializedItemDataAmount();
        serializedItemDataAmount13.amount = 2;
        serializedItemDataAmount13.id = 3094;
        serializedItemDataAmountList7.Add(serializedItemDataAmount13);
        SerializedItemDataAmount serializedItemDataAmount14 = new SerializedItemDataAmount();
        serializedItemDataAmount14.amount = 2;
        serializedItemDataAmount14.id = 3093;
        serializedItemDataAmountList7.Add(serializedItemDataAmount14);
        serializedItemDataAmountList1 = serializedItemDataAmountList7;
        List<SerializedItemDataAmount> serializedItemDataAmountList8 = new List<SerializedItemDataAmount>();
        SerializedItemDataAmount serializedItemDataAmount15 = new SerializedItemDataAmount();
        serializedItemDataAmount15.amount = 2000;
        serializedItemDataAmount15.id = 60000;
        serializedItemDataAmountList8.Add(serializedItemDataAmount15);
        SerializedItemDataAmount serializedItemDataAmount16 = new SerializedItemDataAmount();
        serializedItemDataAmount16.amount = 15;
        serializedItemDataAmount16.id = 18013;
        serializedItemDataAmountList8.Add(serializedItemDataAmount16);
        SerializedItemDataAmount serializedItemDataAmount17 = new SerializedItemDataAmount();
        serializedItemDataAmount17.amount = 2;
        serializedItemDataAmount17.id = 3090;
        serializedItemDataAmountList8.Add(serializedItemDataAmount17);
        SerializedItemDataAmount serializedItemDataAmount18 = new SerializedItemDataAmount();
        serializedItemDataAmount18.amount = 2;
        serializedItemDataAmount18.id = 3091;
        serializedItemDataAmountList8.Add(serializedItemDataAmount18);
        serializedItemDataAmountList2 = serializedItemDataAmountList8;
        break;
      default:
        List<SerializedItemDataAmount> serializedItemDataAmountList9 = new List<SerializedItemDataAmount>();
        SerializedItemDataAmount serializedItemDataAmount19 = new SerializedItemDataAmount();
        serializedItemDataAmount19.amount = 500;
        serializedItemDataAmount19.id = 60000;
        serializedItemDataAmountList9.Add(serializedItemDataAmount19);
        SerializedItemDataAmount serializedItemDataAmount20 = new SerializedItemDataAmount();
        serializedItemDataAmount20.amount = 15;
        serializedItemDataAmount20.id = 18013;
        serializedItemDataAmountList9.Add(serializedItemDataAmount20);
        serializedItemDataAmountList1 = serializedItemDataAmountList9;
        List<SerializedItemDataAmount> serializedItemDataAmountList10 = new List<SerializedItemDataAmount>();
        SerializedItemDataAmount serializedItemDataAmount21 = new SerializedItemDataAmount();
        serializedItemDataAmount21.amount = 1;
        serializedItemDataAmount21.id = 3090;
        serializedItemDataAmountList10.Add(serializedItemDataAmount21);
        SerializedItemDataAmount serializedItemDataAmount22 = new SerializedItemDataAmount();
        serializedItemDataAmount22.amount = 1;
        serializedItemDataAmount22.id = 3091;
        serializedItemDataAmountList10.Add(serializedItemDataAmount22);
        serializedItemDataAmountList2 = serializedItemDataAmountList10;
        break;
    }
    return (serializedItemDataAmountList1, serializedItemDataAmountList2);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.Open();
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

  public new InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>() { "Open" }
      };
    }
  }

  public void Drop()
  {
    this.collider.enabled = false;
    this.graphics.localScale = Vector3.one * 0.1f;
    this.graphics.DOScale(Vector3.one, 0.4f);
    this.graphics.localPosition = new Vector3(0.0f, 0.0f, -20f);
    this.graphics.DOLocalMoveZ(0.0f, 0.6f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InSine).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
    {
      this.collider.enabled = true;
      DOVirtual.DelayedCall(0.25f, (TweenCallback) (() => { }));
    })).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.35f);
  }
}
