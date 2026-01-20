// Decompiled with JetBrains decompiler
// Type: Wish.TeleportationSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class TeleportationSpell : SpellUseItem
{
  [Header("Teleportation UI")]
  [SerializeField]
  private GameObject ui;
  [SerializeField]
  private GameObject btn_SHTeleport;
  [SerializeField]
  private GameObject btn_WGTeleport;
  [SerializeField]
  private GameObject btn_NVTeleport;
  [SerializeField]
  private GameObject btn_BSDTeleport;
  [SerializeField]
  private GameObject btn_GCTeleport;
  [Header("Teleportation Graphics")]
  [SerializeField]
  private GameObject vfx_SunHaven;
  [SerializeField]
  private Transform spawnPoint_SunHaven;
  [SerializeField]
  private GameObject vfx_Withergate;
  [SerializeField]
  private Transform spawnPoint_Withergate;
  [SerializeField]
  private GameObject vfx_Nelvari;
  [SerializeField]
  private Transform spawnPoint_Nelvari;
  [SerializeField]
  private GameObject vfx_Brinestone;
  [SerializeField]
  private Transform spawnPoint_Brinestone;
  [SerializeField]
  private GameObject vfx_GreatCity;
  [SerializeField]
  private Transform spawnPoint_GreatCity;

  public override void UseDown1()
  {
    if (Cutscene.Active || Cutscene.DelayedStart || Player.Instance.Teleporting)
      return;
    Vector2 offset = this.GetOffset();
    int skillLevel = 1;
    if ((double) Player.Instance.Mana < (double) this.manaCost[Mathf.Clamp(skillLevel - 1, 0, this.manaCost.Count - 1)] || !this.Attack(offset, true))
      return;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    Player.Instance.Teleporting = true;
    Player.Instance.Invincible = true;
    this.StartCoroutine(this.Cast(this.player.facingDirection, skillLevel));
    this.SpellEvent(offset, ZeroFormatterSerializer.Serialize<SpellData>(new SpellData()
    {
      skillLevel = (byte) skillLevel
    }));
  }

  public override void ReceiveUseEvent(Vector2 mousePosition, byte[] meta)
  {
    byte skillLevel = 1;
    SpellData data;
    if (UseItem.DeserializeMeta<SpellData>(meta, out data))
      skillLevel = data.skillLevel;
    this.Attack(mousePosition);
    this.StartCoroutine(this.Cast(this.player.facingDirection, (int) skillLevel, false));
  }

  private IEnumerator Cast(Direction direction, int skillLevel, bool fromLocalPlayer = true)
  {
    TeleportationSpell teleportationSpell = this;
    if (fromLocalPlayer)
      PlayerInput.DisableInput("teleportation");
    teleportationSpell.Casting = true;
    teleportationSpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.3f / teleportationSpell.AttackSpeed());
    teleportationSpell._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.1f / teleportationSpell.AttackSpeed());
    if (fromLocalPlayer)
    {
      teleportationSpell.CheckTeleportUnlocked();
      UIHandler.Instance.OpenUI(teleportationSpell.ui, teleportationSpell.ui.transform.parent);
      PlayerInput.EnableInput("teleportation");
    }
    yield return (object) new WaitForSeconds(0.45f / teleportationSpell.AttackSpeed());
    teleportationSpell._swingAnimation = SwingAnimation.None;
    teleportationSpell.Casting = false;
  }

  public void CheckTeleportUnlocked()
  {
    this.btn_SHTeleport.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedSHTeleport"));
    this.btn_WGTeleport.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWGTeleport"));
    this.btn_NVTeleport.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedNVTeleport"));
    this.btn_GCTeleport.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGCTeleport"));
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneWhirlpoolLocked"))
      return;
    this.btn_BSDTeleport.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedBSDTeleport"));
  }

  public void CloseTeleportationUI()
  {
    UIHandler.Instance.CloseExternalUI(this.ui);
    this.Casting = false;
    Player.Instance.Teleporting = false;
    Player.Instance.Invincible = false;
  }

  public void TeleportToSunHaven()
  {
    UIHandler.Instance.CloseExternalUI(this.ui);
    PlayerInput.DisableInput("teleportation");
    Player.Instance.Invincible = true;
    this.Casting = true;
    Player.Instance.facingDirection = Direction.South;
    int num = 1;
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(num - 1, 0, this.manaCost.Count - 1)]);
    GameObject teleport = Object.Instantiate<GameObject>(this.vfx_SunHaven, this.spawnPoint_SunHaven.position, Quaternion.identity);
    DOVirtual.DelayedCall(3f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366f, 124f, 0.0f), "2playerfarm", (UnityAction) (() => { }), (UnityAction) (() =>
    {
      DestroyUtilities.DestroyDebug((Object) teleport.gameObject);
      Player.Instance.ShowGraphics();
      Player.Instance.facingDirection = Direction.South;
      PlayerInput.EnableInput("teleportation");
      Player.Instance.Invincible = false;
      Player.Instance.Teleporting = false;
      this.Casting = false;
    }))));
  }

  public void TeleportToWithergate()
  {
    UIHandler.Instance.CloseExternalUI(this.ui);
    PlayerInput.DisableInput("teleportation");
    Player.Instance.Invincible = true;
    this.Casting = true;
    Player.Instance.facingDirection = Direction.South;
    int num = 1;
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(num - 1, 0, this.manaCost.Count - 1)]);
    GameObject teleport = Object.Instantiate<GameObject>(this.vfx_Withergate, this.spawnPoint_Withergate.position, Quaternion.identity);
    DOVirtual.DelayedCall(3.12f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(138f, 89f, 0.0f), "WithergateRooftopFarm", (UnityAction) (() => { }), (UnityAction) (() =>
    {
      DestroyUtilities.DestroyDebug((Object) teleport.gameObject);
      Player.Instance.ShowGraphics();
      Player.Instance.facingDirection = Direction.South;
      PlayerInput.EnableInput("teleportation");
      Player.Instance.Invincible = false;
      Player.Instance.Teleporting = false;
      this.Casting = false;
    }))));
  }

  public void TeleportToNelVari()
  {
    UIHandler.Instance.CloseExternalUI(this.ui);
    PlayerInput.DisableInput("teleportation");
    Player.Instance.Invincible = true;
    this.Casting = true;
    Player.Instance.facingDirection = Direction.South;
    int num = 1;
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(num - 1, 0, this.manaCost.Count - 1)]);
    GameObject teleport = Object.Instantiate<GameObject>(this.vfx_Nelvari, this.spawnPoint_Nelvari.position, Quaternion.identity);
    DOVirtual.DelayedCall(3.1f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(130.9583f, 102.4126f, 0.0f), "NelvariFarm", (UnityAction) (() => { }), (UnityAction) (() =>
    {
      DestroyUtilities.DestroyDebug((Object) teleport.gameObject);
      Player.Instance.ShowGraphics();
      Player.Instance.facingDirection = Direction.South;
      PlayerInput.EnableInput("teleportation");
      Player.Instance.Invincible = false;
      Player.Instance.Teleporting = false;
      this.Casting = false;
    }))));
  }

  public void TeleportToBrinestone()
  {
    UIHandler.Instance.CloseExternalUI(this.ui);
    PlayerInput.DisableInput("teleportation");
    Player.Instance.Invincible = true;
    this.Casting = true;
    Player.Instance.facingDirection = Direction.South;
    int num = 1;
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(num - 1, 0, this.manaCost.Count - 1)]);
    GameObject teleport = Object.Instantiate<GameObject>(this.vfx_Brinestone, this.spawnPoint_Brinestone.position, Quaternion.identity);
    DOVirtual.DelayedCall(3.25f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(256f, 342f, 0.0f), "UnderwaterCity", (UnityAction) (() => { }), (UnityAction) (() =>
    {
      DestroyUtilities.DestroyDebug((Object) teleport.gameObject);
      Player.Instance.ShowGraphics();
      Player.Instance.facingDirection = Direction.South;
      PlayerInput.EnableInput("teleportation");
      Player.Instance.Invincible = false;
      Player.Instance.Teleporting = false;
      this.Casting = false;
    }))));
  }

  public void TeleportToGreatCity()
  {
    UIHandler.Instance.CloseExternalUI(this.ui);
    PlayerInput.DisableInput("teleportation");
    Player.Instance.Invincible = true;
    this.Casting = true;
    Player.Instance.facingDirection = Direction.South;
    int num = 1;
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(num - 1, 0, this.manaCost.Count - 1)]);
    GameObject teleport = Object.Instantiate<GameObject>(this.vfx_GreatCity, this.spawnPoint_GreatCity.position, Quaternion.identity);
    DOVirtual.DelayedCall(3.25f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(467.5833f, 256.3851f, 0.0f), "GCMainDistrictApartmentExterior", (UnityAction) (() => { }), (UnityAction) (() =>
    {
      DestroyUtilities.DestroyDebug((Object) teleport.gameObject);
      Player.Instance.ShowGraphics();
      Player.Instance.facingDirection = Direction.South;
      PlayerInput.EnableInput("teleportation");
      Player.Instance.Invincible = false;
      Player.Instance.Teleporting = false;
      this.Casting = false;
    }))));
  }
}
