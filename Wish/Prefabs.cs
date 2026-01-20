// Decompiled with JetBrains decompiler
// Type: Wish.Prefabs
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-1000)]
public class Prefabs : SingletonBehaviour<Prefabs>
{
  public Player Player;
  public GameObject Pickup;
  public GameObject WorldItemIcon;
  public GameObject Shadow;
  public GameObject Selection;
  public Sprite decorationGrid;
  [Header("UI")]
  public ItemIcon ItemIcon;
  public WorldInteraction interaction;
  public Sprite heartUIEmote;
  public GameObject NPCNameplate;
  public GameObject RotateCanvas;
  public KeybindCanvas KeybindCanvas;
  public UIKeybindHelp UIKeybindHelp;
  [Header("Emotes")]
  public GameObject Heart;
  public UnityEngine.AnimationClip HeartAnimation;
  public GameObject WeddingHeart;
  public UnityEngine.AnimationClip AngryAnimation;
  public GameObject Angry;
  [Header("Icons")]
  public GameObject bronzeQuality;
  public GameObject silverQuality;
  public GameObject goldQuality;
  public GameObject legendaryQuality;
  public GameObject enchantedQuality;
  public GameObject sparkles;
  public Sprite noBackground;
  public Sprite commonRarityBackground;
  public Sprite uncommonRarityBackground;
  public Sprite rareRarityBackground;
  public Sprite epicRarityBackground;
  public Sprite legendaryRarityBackground;
  public Sprite redRarityBackground;
  public GameObject wateringCanSlider;
  public Sprite coins;
  [Header("Particles")]
  public ParticleSystem spawnParticles;
  public ParticleSystem smallWaterDistortionRipples;
  public ParticleSystem verySmallWaterDistortionRipples;
  public ParticleSystem waterSplashParticles;
  public ParticleSystem manaGainParticles;
  public GameObject stunParticles;
  public GameObject aggroParticles;
  public ParticleSystem monsterSpawnParticles;
  public ParticleSystem fertilizedParticlesEarth1;
  public ParticleSystem fertilizedParticlesEarth2;
  public ParticleSystem fertilizedParticlesFire1;
  public ParticleSystem fertilizedParticlesFire2;
  public ParticleSystem fertilizedParticlesWater1;
  public ParticleSystem fertilizedParticlesWater2;
  public ParticleSystem fertilizedParticlesSlime;
  public ParticleSystem fishShineParticles;
  public ParticleSystem infusedParticles;
  public GameObject cropCompleteParticles;
  public GameObject frozenCropParticles;
  public GameObject entangledCropParticles;
  public GameObject onFireCropParticles;
  public GameObject springPest;
  public GameObject summerPest;
  public GameObject fallPest;
  public GameObject winterPest;
  public ParticleSystem eatParticles;
  public GameObject butterfly1;
  public GameObject greenhouseTeleportation;
  [Header("Materials")]
  public Material mainMaterial;
  public Material fadeMaterial;
  [Header("Audio")]
  public AudioClip crickets;
  public AudioClip sfx_rain;
  public AudioClip sfx_rainMuffled;
  public AudioClip sfx_wind;
  public AudioClip sfx_barrenWind;
  public AudioClip sfx_dayAmbience;
  public AudioClip sfx_cicadas;
  public AudioClip sfx_crickets;
  public AudioClip cropHit;
  public AudioClip hoeHit;
  public AudioClip crossbowShoot;
  public AudioClip aggroSound;
  public AudioClip cropPopupSound;
  public AudioClip closeUISound;
  public AudioClip plantSeedsSound;
  public AudioClip errorSound;
  public AudioClip rustyKeySound;
  public AudioClip passOutSound;
  public AudioClip pickupSound;
  public AudioClip smallBiteSound;
  public AudioClip bigBiteSound;
  public AudioClip mushroomBounceSound;
  public AudioClip mailBoxOpenSound;
  public AudioClip shakeTreeSound;
  public AudioClip switchItemSound;
  public AudioClip addMoneySound;
  public AudioClip addTicketsSound;
  public AudioClip addOrbsSound;
  public AudioClip changeTabsSound;
  public AudioClip toggleQuestTrackerSound;
  public AudioClip assignSkillPointSound;
  public AudioClip chestOpen;
  public AudioClip playerHurt;
  public AudioClip minecartDoorOpen;
  public AudioClip openMenu;
  public AudioClip castLine;
  public AudioClip finishCrafting;
  public AudioClip openTutorialPopup;
  public AudioClip levelUpSound;
  public AudioClip questCompleteSound;
  public AudioClip sortItems;
  public AudioClip playerLand;
  public AudioClip snaccoonCrunch;
  public AudioClip pickupItemSound;
  public AudioClip dropItemSound;
  public AudioClip placeDecorationSound;
  public AudioClip sceneTransition;
  public AudioClip monsterDeath;
  public AudioClip eatSound;
  public AudioClip uiOpen;
  public AudioClip uiClose;
  public AudioClip actionBarScroll;
  public AudioClip fishingMiniGameHit;
  public AudioClip fishingMiniGamePerfect;
  public AudioClip fishingMiniGameMiss;
  public AudioClip sfx_buildingUpgrade;
  public AudioClip sfx_buildingCustomization;
  public AudioClip teleport;
  public AudioClip petLeashSound;
  [Header("LayerMasks")]
  public LayerMask wall;
  public LayerMask npcWander;
  public LayerMask interactables;
  public LayerMask dash;
  public LayerMask pathfindingMask;
}
