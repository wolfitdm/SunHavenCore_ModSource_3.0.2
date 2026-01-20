// Decompiled with JetBrains decompiler
// Type: Wish.Forageable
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

public class Forageable : Decoration, IInteractable, IDamageReceiver
{
  [Header("Forage Settings")]
  [SerializeField]
  public float respawnRate;
  [SerializeField]
  public ForageCollectType collectionType;
  protected bool hasLootTable;
  [SerializeField]
  protected ItemData itemData;
  [SerializeField]
  protected List<RandomArray> lootTable;
  [SerializeField]
  private ItemRarity rarity;
  [SerializeField]
  protected ParticleSystem shineParticles;
  [SerializeField]
  protected AudioClip pickupSound;
  [SerializeField]
  protected List<ProfessionExp> professionEXP;
  protected ForageableSaveData data;
  protected Collider2D[] colliders;
  private bool opening;
  private Animator animator;

  public override bool Pickaxeable => this.pickaxeable && this.data.active;

  protected override void Awake()
  {
    base.Awake();
    this.colliders = this.GetComponentsInChildren<Collider2D>();
    this.animator = this.GetComponentInChildren<Animator>();
    this.data = new ForageableSaveData() { active = true };
    this.UpdateActive();
    if (!(bool) (Object) this.shineParticles)
      return;
    ParticleSystem.MainModule main = this.shineParticles.main;
    Color color = Color.white;
    switch ((bool) (Object) this.itemData ? (int) this.itemData.rarity : (int) this.rarity)
    {
      case 1:
        color = Color.green;
        break;
      case 2:
        color = Color.blue;
        break;
      case 3:
        color = Color.magenta;
        break;
      case 4:
        color = new Color(0.92f, 0.53f, 0.19f);
        break;
      default:
        color = Color.white;
        break;
    }
    main.startColor = new ParticleSystem.MinMaxGradient(color);
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<ForageableSaveData>(decorationData.meta, ref this.data))
    {
      float respawnRate = this.respawnRate;
      if (GameManager.Multiplayer)
        respawnRate *= Mathf.Lerp(1f, 2.35f, (float) NetworkLobbyManager.Instance.GamePlayers.Count / 8f);
      this.data.active = Utilities.Chance(respawnRate / 2f);
      SceneSettings sceneSettings;
      this.data.active = this.collectionType != ForageCollectType.Chest || !SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) decorationData.sceneID, out sceneSettings) || sceneSettings.mapType != MapType.Mine ? Utilities.Chance(this.respawnRate) : (!GameSave.Mining.GetNode("Mining10d") ? Utilities.Chance(this.respawnRate * 4f) : Utilities.Chance(this.respawnRate * 4f * (float) GameSave.Mining.GetNodeAmount("Mining10d")));
    }
    this.UpdateActive();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<ForageableSaveData>(this.data);
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    if (this.localOnly)
      return;
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    if (this.localOnly)
      return;
    if (!Decoration.DeserializeMeta<ForageableSaveData>(newMeta, ref this.data))
      this.data.active = false;
    this.SaveMeta();
    this.UpdateActive();
  }

  public void SetActive(bool active)
  {
    this.data.active = active;
    this.UpdateActive();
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
    if (this.collectionType == ForageCollectType.Pickup)
    {
      this.data.active = false;
      Player.Instance.Pickup(this.itemData.id, rollForExtra: true);
      foreach (ProfessionExp professionExp in this.professionEXP)
        Player.Instance.AddEXP(professionExp.profession, professionExp.exp);
      this.AddHealthAndMana();
      this.SaveMeta();
      this.SendNewMeta(this.meta);
      this.UpdateActive();
    }
    else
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
          this.collectionType == ForageCollectType.Pickup ? ScriptLocalization.Pick : "Unlock"
        },
        canInteract = this.data != null && this.data.active && (this.collectionType == ForageCollectType.Pickup || this.collectionType == ForageCollectType.Chest)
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
    this.Break();
    return new DamageHit() { hit = true, damageTaken = 1f };
  }

  public void Break()
  {
    if (this.data.active)
    {
      int amount1 = (bool) (Object) MineGenerator2.Instance ? GameSave.Mining.GetNodeAmount("Mining7d") * 2 : 0;
      for (int index = 0; index < 1 + (Utilities.Chance((float) amount1 * 0.2f) ? 1 : 0); ++index)
      {
        foreach (RandomArray randomArray in this.lootTable)
        {
          if (randomArray.Length > 0)
          {
            int amount2;
            ItemData itemData = randomArray.RandomItem(out amount2);
            if ((Object) itemData != (Object) null)
              Pickup.Spawn(this.Center, itemData.id, amount2);
          }
        }
      }
      Player.Instance.lastPickupTime = Time.time;
      MineGenerator2.Instance?.AttemptToDropRustyKey(this.Center, 0.5f);
      foreach (ProfessionExp professionExp in this.professionEXP)
        Player.Instance.AddEXP(professionExp.profession, professionExp.exp);
      if ((bool) (Object) MineGenerator2.Instance)
        Player.Instance.AddEXP(ProfessionType.Mining, (float) amount1);
      this.AddHealthAndMana();
      this.data.active = false;
      this.SaveMeta();
      this.SendNewMeta(this.meta);
      this.UpdateActive();
    }
    AudioManager.Instance.PlayOneShot(this.pickupSound, this.Center);
  }

  public void Open()
  {
    if (this.opening)
      return;
    this.animator?.SetTrigger(nameof (Open));
    this.StartCoroutine(this.OpenRoutine());
    this.AddHealthAndMana();
  }

  public void Close() => this.animator?.SetBool("Open", false);

  protected IEnumerator OpenRoutine()
  {
    Forageable forageable = this;
    forageable.opening = true;
    foreach (ProfessionExp professionExp in forageable.professionEXP)
      Player.Instance.AddEXP(professionExp.profession, professionExp.exp);
    for (int i = 0; i < 10; ++i)
    {
      int amount;
      ItemData itemData = forageable.lootTable[0].RandomItem(out amount);
      Pickup.Spawn((float) ((double) forageable.transform.position.x + (double) forageable.Size.x / 2.0 / 6.0 - 0.5), forageable.transform.position.y, forageable.transform.position.z, itemData.id, amount, pickupTime: (float) (0.30000001192092896 + (double) (10 - i) * 0.15000000596046448), spawnForce: 350f);
      yield return (object) new WaitForSeconds(0.15f);
    }
    if (GameSave.Exploration.GetNode("Exploration2c"))
      Pickup.Spawn((float) ((double) forageable.transform.position.x + (double) forageable.Size.x / 2.0 / 6.0 - 0.5), forageable.transform.position.y, forageable.transform.position.z, 60000, 40 + GameSave.Exploration.GetNodeAmount("Exploration2c") * 40, spawnForce: 350f);
    if (GameSave.Mining.GetNode("Mining10d"))
      GameSave.CurrentCharacter.AddStatBonus(StatType.Health, 1f);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Treasure"))
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Treasure_Title, ScriptLocalization.Tooltips_Treasure_Text, new List<(Transform, Vector3, Direction)>(), 12, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Treasure", true)));
    forageable.data.active = false;
    forageable.SaveMeta();
    forageable.SendNewMeta(forageable.meta);
    forageable.UpdateActive();
    forageable.opening = false;
  }

  protected void AddHealthAndMana()
  {
    int nodeAmount = GameSave.Exploration.GetNodeAmount("Exploration4c");
    if (nodeAmount <= 0)
      return;
    Player.Instance.Heal((float) nodeAmount);
    Player.Instance.AddMana((float) nodeAmount);
  }
}
