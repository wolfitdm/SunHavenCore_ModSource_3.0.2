// Decompiled with JetBrains decompiler
// Type: Wish.TreasureChest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class TreasureChest : Decoration, IInteractable
{
  protected Animator animator;
  [SerializeField]
  protected RandomArray drops;
  [SerializeField]
  protected float foragingEXP;
  protected TreasureChestData data;

  protected override void Awake()
  {
    base.Awake();
    this.animator = this.GetComponentInChildren<Animator>();
  }

  public void Open()
  {
    if (this.data.opening)
      return;
    this.animator.SetBool(nameof (Open), true);
    this.StartCoroutine(this.OpenRoutine());
  }

  public void Close() => this.animator.SetBool("Open", false);

  public override void SaveMeta()
  {
    base.SaveMeta();
    this.meta = ZeroFormatterSerializer.Serialize<TreasureChestData>(this.data);
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<TreasureChestData>(decorationData.meta, ref this.data))
      this.data = new TreasureChestData()
      {
        opening = false
      };
    this.data.opening = false;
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
    if (Decoration.DeserializeMeta<TreasureChestData>(newMeta, ref this.data))
      return;
    this.data = new TreasureChestData() { opening = false };
  }

  protected IEnumerator OpenRoutine()
  {
    TreasureChest treasureChest = this;
    treasureChest.data.opening = true;
    treasureChest.SaveMeta();
    treasureChest.SendNewMeta(treasureChest.meta);
    if ((double) treasureChest.foragingEXP > 0.0)
      Player.Instance.AddEXP(ProfessionType.Exploration, treasureChest.foragingEXP);
    for (int i = 1; i <= 7; ++i)
    {
      int amount;
      ItemData itemData = treasureChest.drops.RandomItem(out amount);
      Pickup.Spawn((float) ((double) treasureChest.transform.position.x + (double) treasureChest.Size.x / 2.0 / 6.0 - 0.5), treasureChest.transform.position.y, treasureChest.transform.position.z, itemData.id, amount, pickupTime: (float) (0.30000001192092896 + (double) (10 - i) * 0.15000000596046448), spawnForce: 350f);
      yield return (object) new WaitForSeconds(0.15f);
    }
    if (GameSave.Exploration.GetNode("Exploration2c"))
      Pickup.Spawn((float) ((double) treasureChest.transform.position.x + (double) treasureChest.Size.x / 2.0 / 6.0 - 0.5), treasureChest.transform.position.y, treasureChest.transform.position.z, 60000, 40 + GameSave.Exploration.GetNodeAmount("Exploration2c") * 40, spawnForce: 350f);
    if (GameSave.Mining.GetNode("Mining10d"))
      GameSave.CurrentCharacter.AddStatBonus(StatType.Health, 1f);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Treasure"))
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Treasure_Title, ScriptLocalization.Tooltips_Treasure_Text, new List<(Transform, Vector3, Direction)>(), 12, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Treasure", true)));
    SingletonBehaviour<GameManager>.Instance?.DeleteObjectSubTile(treasureChest.Position, treasureChest.Size, (int) ScenePortalManager.ActiveSceneIndex);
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
        interactionText = new List<string>()
        {
          ScriptLocalization.Open
        }
      };
    }
  }
}
