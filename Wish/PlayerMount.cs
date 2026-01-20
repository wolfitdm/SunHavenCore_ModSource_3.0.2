// Decompiled with JetBrains decompiler
// Type: Wish.PlayerMount
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(1000)]
public class PlayerMount : MonoBehaviour
{
  [HideInInspector]
  public int id = 1;
  public Vector2 playerOffset;
  public bool rotateChestDirection;
  public bool freezeJumpAnimations = true;
  public bool grabAnimations = true;
  private PlayerAnimationLayers animationLayers;
  private Player owner;
  private Animator animator;
  private FloatRef moveSpeed = new FloatRef()
  {
    value = 1.3f
  };
  [Header("Audio Sources")]
  [SerializeField]
  private bool hasFootsteps = true;
  [SerializeField]
  private float footstepVol;
  [SerializeField]
  private AudioClip _grassFootstepsLeft;
  [SerializeField]
  private AudioClip _grassFootstepsRight;
  [SerializeField]
  private AudioClip _stoneFootstepsLeft;
  [SerializeField]
  private AudioClip _stoneFootstepsRight;
  [Header("Looping Sound")]
  [SerializeField]
  private bool hasLoopingSound;
  [SerializeField]
  private float loopSoundVol;
  [SerializeField]
  private AudioClip loopSound;
  private AudioSource loopSoundAS;
  private bool isLoopingSoundPlaying;
  [Header("Prefab")]
  [SerializeField]
  private bool hasPrefab;
  [SerializeField]
  private GameObject prefab;
  [SerializeField]
  private Vector3 prefabOffset;

  public bool OnMount { get; private set; }

  private void Update()
  {
    if (!(bool) (Object) this.animationLayers || !(bool) (Object) this.animator.runtimeAnimatorController)
      return;
    if (!this.OnMount)
    {
      this.animationLayers.Offset = Vector2.zero;
    }
    else
    {
      this.animationLayers.Offset = this.playerOffset;
      this.UpdateAnimator();
    }
  }

  private void UpdateAnimator()
  {
    this.animator.SetInteger("Direction", (int) this.owner.facingDirection);
    this.animator.SetFloat("Speed", this.owner.input.magnitude);
  }

  public void SetPlayer(Player player)
  {
    this.owner = player;
    this.animationLayers = player.AnimationLayers;
    this.animator = this.GetComponent<Animator>();
    this.UpdateAnimator();
  }

  public void SummonMount()
  {
    this.OnMount = true;
    this.owner.FreezeWalkAnimations = true;
    this.owner.moveSpeedMultipliers.Add(this.moveSpeed);
    this.animationLayers.rotateChestDirection = this.rotateChestDirection;
    this.owner.rotateChestDirection = this.rotateChestDirection;
    this.owner.FreezeJumpAnimation = this.freezeJumpAnimations;
    this.animationLayers.grabAnimation = this.grabAnimations;
    this.gameObject.SetActive(true);
  }

  public void UnMount()
  {
    this.OnMount = false;
    this.StopLoopingSound();
    this.owner.FreezeWalkAnimations = false;
    this.animationLayers.Offset = Vector2.zero;
    this.owner.moveSpeedMultipliers.Remove(this.moveSpeed);
    this.animationLayers.rotateChestDirection = false;
    this.animationLayers.grabAnimation = false;
    this.owner.rotateChestDirection = false;
    this.owner.FreezeJumpAnimation = false;
    this.gameObject.SetActive(false);
  }

  public void SpawnPrefab()
  {
    Object.Instantiate<GameObject>(this.prefab, new Vector3(this.transform.position.x + this.prefabOffset.x, this.transform.position.y + this.prefabOffset.y, this.transform.position.z + this.prefabOffset.z), Quaternion.identity);
  }

  public void PlayLoopingSound()
  {
    if (this.isLoopingSoundPlaying)
      return;
    if ((Object) this.loopSoundAS == (Object) null)
      this.loopSoundAS = AudioManager.Instance.PlayAudioDontDestroy(this.loopSound, 0.6f).GetComponent<AudioSource>();
    else
      this.loopSoundAS.Play();
    this.isLoopingSoundPlaying = true;
  }

  public void StopLoopingSound()
  {
    this.isLoopingSoundPlaying = false;
    if (!((Object) this.loopSoundAS != (Object) null))
      return;
    this.loopSoundAS.Stop();
  }

  public void PlayMoveSoundLeft()
  {
    AudioClip footstepsLeftAudio = this.GetFootstepsLeftAudio();
    if (!((Object) footstepsLeftAudio != (Object) null))
      return;
    AudioManager.Instance.PlayOneShot(footstepsLeftAudio, this.transform.position, this.footstepVol);
  }

  public void PlayMoveSoundRight()
  {
    AudioClip footstepsRightAudio = this.GetFootstepsRightAudio();
    if (!((Object) footstepsRightAudio != (Object) null))
      return;
    AudioManager.Instance.PlayOneShot(footstepsRightAudio, this.transform.position, this.footstepVol);
  }

  private AudioClip GetFootstepsLeftAudio()
  {
    switch (SingletonBehaviour<TileManager>.Instance.GetTileInfo(Player.Instance.Position))
    {
      case TileInfo.Wood:
      case TileInfo.WoodenPlank:
      case TileInfo.OakPlank:
      case TileInfo.DiagonalDarkOak:
      case TileInfo.OvergrownWoodenSlat:
      case TileInfo.SimpleWoven:
      case TileInfo.WoodenSteppingStone:
      case TileInfo.MismatchedWooden:
        return this._stoneFootstepsLeft;
      case TileInfo.Stone:
      case TileInfo.Workshop:
      case TileInfo.Brick:
      case TileInfo.WhiteStone:
      case TileInfo.Patterned:
      case TileInfo.OceanBrick:
      case TileInfo.Brinestones:
      case TileInfo.Rainbow:
      case TileInfo.SeashellCheckered:
      case TileInfo.TeddyBear:
      case TileInfo.GoldenMoon:
      case TileInfo.PurpleMoon:
      case TileInfo.SpookyFloor:
      case TileInfo.CherryAndStrawberry:
      case TileInfo.BlueSkull:
      case TileInfo.BlackSkull:
      case TileInfo.OvergrownPinkBrick:
      case TileInfo.PinkBrick:
      case TileInfo.MottledBrownStone:
      case TileInfo.MottledPinkStone:
      case TileInfo.BrownTiledFloor:
      case TileInfo.SimpleStones:
      case TileInfo.LightFloralStone:
      case TileInfo.ChiseledFloralStone:
      case TileInfo.GrassyStoney:
      case TileInfo.RoundedStone:
      case TileInfo.DarkFloralStone:
      case TileInfo.SteppingStone:
      case TileInfo.RoseStone:
      case TileInfo.HeartCheckered:
      case TileInfo.StitchedSpookyFloor:
      case TileInfo.OrangeGilded:
      case TileInfo.SteelPlate:
        return this._stoneFootstepsLeft;
      case TileInfo.SandFloor:
      case TileInfo.BeachSand:
        return this._stoneFootstepsLeft;
      case TileInfo.GrassyFlower:
        return this._grassFootstepsLeft;
      default:
        switch (SingletonBehaviour<TileManager>.Instance.GetFootstepType(Player.Instance.Position))
        {
          case FootstepType.Grass:
            return this._grassFootstepsLeft;
          case FootstepType.Stone:
            return this._stoneFootstepsLeft;
          case FootstepType.Wood:
            return this._stoneFootstepsLeft;
          default:
            return this._stoneFootstepsLeft;
        }
    }
  }

  private AudioClip GetFootstepsRightAudio()
  {
    switch (SingletonBehaviour<TileManager>.Instance.GetTileInfo(Player.Instance.Position))
    {
      case TileInfo.Wood:
      case TileInfo.WoodenPlank:
      case TileInfo.OakPlank:
      case TileInfo.DiagonalDarkOak:
      case TileInfo.OvergrownWoodenSlat:
      case TileInfo.SimpleWoven:
      case TileInfo.WoodenSteppingStone:
      case TileInfo.MismatchedWooden:
        return this._stoneFootstepsRight;
      case TileInfo.Stone:
      case TileInfo.Workshop:
      case TileInfo.Brick:
      case TileInfo.WhiteStone:
      case TileInfo.Patterned:
      case TileInfo.OceanBrick:
      case TileInfo.Brinestones:
      case TileInfo.Rainbow:
      case TileInfo.SeashellCheckered:
      case TileInfo.TeddyBear:
      case TileInfo.GoldenMoon:
      case TileInfo.PurpleMoon:
      case TileInfo.SpookyFloor:
      case TileInfo.CherryAndStrawberry:
      case TileInfo.BlueSkull:
      case TileInfo.BlackSkull:
      case TileInfo.OvergrownPinkBrick:
      case TileInfo.PinkBrick:
      case TileInfo.MottledBrownStone:
      case TileInfo.MottledPinkStone:
      case TileInfo.BrownTiledFloor:
      case TileInfo.SimpleStones:
      case TileInfo.LightFloralStone:
      case TileInfo.ChiseledFloralStone:
      case TileInfo.GrassyStoney:
      case TileInfo.RoundedStone:
      case TileInfo.DarkFloralStone:
      case TileInfo.SteppingStone:
      case TileInfo.RoseStone:
      case TileInfo.HeartCheckered:
      case TileInfo.StitchedSpookyFloor:
      case TileInfo.OrangeGilded:
      case TileInfo.SteelPlate:
        return this._stoneFootstepsRight;
      case TileInfo.SandFloor:
      case TileInfo.BeachSand:
        return this._stoneFootstepsRight;
      case TileInfo.GrassyFlower:
        return this._grassFootstepsRight;
      default:
        switch (SingletonBehaviour<TileManager>.Instance.GetFootstepType(Player.Instance.Position))
        {
          case FootstepType.Grass:
            return this._grassFootstepsRight;
          case FootstepType.Stone:
            return this._stoneFootstepsRight;
          case FootstepType.Wood:
            return this._stoneFootstepsRight;
          default:
            return this._stoneFootstepsRight;
        }
    }
  }
}
