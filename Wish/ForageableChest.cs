// Decompiled with JetBrains decompiler
// Type: Wish.ForageableChest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class ForageableChest : Decoration, IInteractable, IDamageReceiver
{
  [Header("Forage Settings")]
  [SerializeField]
  protected float respawnRate;
  [SerializeField]
  protected ForageCollectType collectionType;
  protected bool hasLootTable;
  [SerializeField]
  protected ItemData itemData;
  [SerializeField]
  protected List<RandomArray> lootTable;
  [SerializeField]
  protected ParticleSystem shineParticles;
  [SerializeField]
  protected AudioClip pickupSound;
  protected ForageableSaveData data;
  protected Collider2D[] colliders;

  protected override void Awake()
  {
    base.Awake();
    this.colliders = this.GetComponentsInChildren<Collider2D>();
    this.data = new ForageableSaveData() { active = true };
    this.UpdateActive();
    if (!(bool) (Object) this.shineParticles)
      return;
    ParticleSystem.MainModule main = this.shineParticles.main;
    Color color = Color.white;
    if ((bool) (Object) this.itemData)
    {
      switch (this.itemData.rarity)
      {
        case ItemRarity.Uncommon:
          color = Color.green;
          break;
        case ItemRarity.Rare:
          color = Color.blue;
          break;
        case ItemRarity.Epic:
          color = Color.magenta;
          break;
        case ItemRarity.Legendary:
          color = new Color(0.92f, 0.53f, 0.19f);
          break;
        default:
          color = Color.white;
          break;
      }
    }
    main.startColor = new ParticleSystem.MinMaxGradient(color);
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<ForageableSaveData>(decorationData.meta, ref this.data))
      this.data.active = Utilities.Chance(this.respawnRate);
    this.UpdateActive();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<ForageableSaveData>(this.data);
  }

  public override void UpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
    if (!Decoration.DeserializeMeta<ForageableSaveData>(decorationData.meta, ref this.data))
      this.data.active = Utilities.Chance(this.respawnRate);
    this.data.active = this.data.active || Utilities.Chance(this.respawnRate);
    decorationData.meta = ZeroFormatterSerializer.Serialize<ForageableSaveData>(this.data);
  }

  protected void UpdateActive()
  {
    if (this.data.active)
    {
      this.graphics.gameObject.SetActive(true);
      foreach (Behaviour collider in this.colliders)
        collider.enabled = true;
    }
    else
    {
      this.graphics.gameObject.SetActive(false);
      foreach (Behaviour collider in this.colliders)
        collider.enabled = false;
    }
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || !this.data.active)
      return;
    this.data.active = false;
    Player.Instance.Pickup(this.itemData.id, rollForExtra: true);
    this.UpdateActive();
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
        interactionText = new List<string>() { "Pick" },
        canInteract = this.data != null && this.data.active && this.collectionType == ForageCollectType.Pickup
      };
    }
  }

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (this.collectionType != ForageCollectType.Breakable || damageInfo.damageType != DamageType.Player || damageInfo.hitType != HitType.Normal && damageInfo.hitType != HitType.Scythe)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    if (this.data.active)
    {
      foreach (RandomArray randomArray in this.lootTable)
      {
        if (randomArray.Length > 0)
        {
          int amount;
          ItemData itemData = randomArray.RandomItem(out amount);
          if ((Object) itemData != (Object) null)
            Pickup.Spawn(this.Center, itemData.id, amount);
        }
      }
      this.data.active = false;
      this.UpdateActive();
    }
    AudioManager.Instance.PlayOneShot(this.pickupSound, this.Center);
    return new DamageHit() { hit = true, damageTaken = 1f };
  }
}
