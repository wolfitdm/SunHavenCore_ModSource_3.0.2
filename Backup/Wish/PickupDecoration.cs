// Decompiled with JetBrains decompiler
// Type: Wish.PickupDecoration
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class PickupDecoration : Decoration, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  protected ItemData itemData;
  [SerializeField]
  protected float foragingEXP;
  protected MeshGenerator meshGenerator;

  protected override void Awake()
  {
    base.Awake();
    this.meshGenerator = this.GetComponentInChildren<MeshGenerator>();
    this.meshGenerator.sprite = this.itemData.icon;
    this.meshGenerator.enabled = true;
    this.meshGenerator.GenerateMesh();
  }

  public void Initialize()
  {
    this.meshGenerator = this.GetComponentInChildren<MeshGenerator>();
    this.meshGenerator.sprite = this.itemData.icon;
    this.meshGenerator.enabled = true;
    this.meshGenerator.GenerateMesh();
  }

  public int Order => 1001;

  public virtual void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    Player.Instance.Pickup(this.itemData.id, rollForExtra: true);
    this.AddHealthAndMana();
    if ((double) this.foragingEXP > 0.0)
      Player.Instance.AddEXP(ProfessionType.Exploration, this.foragingEXP);
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex);
  }

  protected void AddHealthAndMana()
  {
    int nodeAmount = GameSave.Exploration.GetNodeAmount("Exploration4c");
    if (nodeAmount <= 0)
      return;
    Player.Instance.Heal((float) nodeAmount);
    Player.Instance.AddMana((float) nodeAmount);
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
          ScriptLocalization.Pickup
        }
      };
    }
  }
}
