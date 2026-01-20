// Decompiled with JetBrains decompiler
// Type: Wish.PlayerAnimationLayers
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PlayerAnimationLayers : MonoBehaviour
{
  [Header("Head")]
  public int headIndex;
  public Vector2 headOffset;
  [SerializeField]
  private MeshGenerator _head;
  [HideInInspector]
  public MeshGenerator head;
  [SerializeField]
  private Sprite[] _headSprites;
  [SerializeField]
  private AnimationIndex _headAnimations;
  [Header("Arms")]
  public int topArmIndex;
  public Vector2 armOffset;
  [SerializeField]
  private MeshGenerator _topArms;
  [SerializeField]
  private Sprite[] _topArmSprites;
  [SerializeField]
  private AnimationIndex _topArmAnimations;
  [Space]
  public int bottomArmIndex;
  [SerializeField]
  private MeshGenerator _bottomArm;
  [SerializeField]
  private Sprite[] _bottomArmSprites;
  [SerializeField]
  private AnimationIndex _bottomArmAnimations;
  [Header("Legs")]
  public int legIndex;
  public Vector2 legOffset;
  [SerializeField]
  private MeshGenerator _leg;
  [SerializeField]
  private Sprite[] _legSprites;
  [SerializeField]
  private AnimationIndex _legAnimations;
  [Header("Shirt")]
  public int chestIndex;
  public Vector2 chestOffset;
  [SerializeField]
  private MeshGenerator _chest;
  [SerializeField]
  private Sprite[] _chestSprites;
  [SerializeField]
  private AnimationIndex _chestAnimations;
  [Header("Mouth")]
  public int mouthIndex;
  public Vector2 mouthOffset;
  [SerializeField]
  private MeshGenerator _mouth;
  [SerializeField]
  private Sprite[] _mouthSprites;
  [SerializeField]
  private AnimationIndex _mouthAnimations;
  [Header("Eyes")]
  public int eyeIndex;
  public Vector2 eyeOffset;
  [SerializeField]
  private MeshGenerator _eye;
  [SerializeField]
  private Sprite[] _eyeSprites;
  [SerializeField]
  private AnimationIndex _eyeAnimations;
  [SerializeField]
  private Sprite[] _eyeEmoteSprites;
  [Header("Other Clothing")]
  [SerializeField]
  private MeshGenerator _gloves;
  [SerializeField]
  private Sprite[] _glovesSprites;
  [SerializeField]
  private MeshGenerator _backGloves;
  [SerializeField]
  private Sprite[] _backGlovesSprites;
  [SerializeField]
  private MeshGenerator _sleeves;
  [SerializeField]
  private Sprite[] _sleevesSprites;
  [SerializeField]
  private MeshGenerator _backSleeves;
  [SerializeField]
  private Sprite[] _backSleevesSprites;
  [SerializeField]
  private MeshGenerator _hat;
  [SerializeField]
  private Sprite[] _hatSprites;
  [SerializeField]
  private MeshGenerator _hair;
  [SerializeField]
  private Sprite[] _hairSprites;
  [SerializeField]
  private MeshGenerator _ears;
  [SerializeField]
  private Sprite[] _earsSprites;
  [SerializeField]
  private MeshGenerator _chestArmor;
  [SerializeField]
  private Sprite[] _chestArmorSprites;
  [SerializeField]
  private MeshGenerator _pants;
  [SerializeField]
  private Sprite[] _pantsSprites;
  [SerializeField]
  private MeshGenerator _tail;
  [HideInInspector]
  public MeshGenerator tail;
  [SerializeField]
  private Sprite[] _tailSprites;
  [SerializeField]
  private MeshGenerator _back;
  [SerializeField]
  private Sprite[] _backSprites;
  [SerializeField]
  private MeshGenerator _overlay;
  [SerializeField]
  private Sprite[] _overlaySprites;
  [SerializeField]
  private MeshGenerator _face;
  [SerializeField]
  private Sprite[] _faceSprites;
  [SerializeField]
  private MeshGenerator _hatGlow;
  [SerializeField]
  private MeshGenerator _eyeGlow;
  [SerializeField]
  private MeshGenerator _wingGlow;
  [SerializeField]
  private MeshGenerator _hairGlow;
  [SerializeField]
  private Transform _useItem;
  [SerializeField]
  private Player _player;
  private HatType _hatType;
  private float randomTimeOffset;
  public IList<string> styleData;
  public byte race;
  [HideInInspector]
  public bool male = true;
  public bool rotateChestDirection;
  public bool grabAnimation;
  public bool faceOnTopOfHair;
  public bool faceBehindHairWhenFacingNorth;
  private bool mainMenuPlayer;
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("PlayerAnimationLayers.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("PlayerAnimationLayers.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("PlayerAnimationLayers.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("PlayerAnimationLayers.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("PlayerAnimationLayers.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("PlayerAnimationLayers.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("PlayerAnimationLayers.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("PlayerAnimationLayers.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("PlayerAnimationLayers.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("PlayerAnimationLayersUpdateBodyPart.Step1");
  private static readonly ProfilerMarker s_Step11PerfMarker = new ProfilerMarker("PlayerAnimationLayersUpdateBodyPart.Step2");
  private static readonly List<Square> legSquares = new List<Square>()
  {
    new Square()
    {
      TopLeft = new Vector3(-20f, 52f, 52f),
      TopRight = new Vector3(20f, 52f, 52f),
      BotLeft = new Vector3(-20f, 0.0f, 0.0f),
      BotRight = new Vector3(20f, 0.0f, 0.0f)
    }
  };
  private static readonly List<Square> nagaLegSquares = new List<Square>()
  {
    new Square()
    {
      TopLeft = new Vector3(-30f, 48f, 48f),
      TopRight = new Vector3(30f, 48f, 48f),
      BotLeft = new Vector3(-30f, 2f, 2f),
      BotRight = new Vector3(30f, 2f, 2f)
    },
    new Square()
    {
      TopLeft = new Vector3(-30f, 2f, 2f),
      TopRight = new Vector3(30f, 2f, 2f),
      BotLeft = new Vector3(-30f, -18f, 2f),
      BotRight = new Vector3(30f, -18f, 2f)
    }
  };
  private Dictionary<ClothingLayer, ClothingLayerData> currentlyLoadingClothing = new Dictionary<ClothingLayer, ClothingLayerData>();

  public Vector2 Offset { get; set; }

  private void Start()
  {
    this.randomTimeOffset = UnityEngine.Random.Range(0.0f, 10f);
    this.tail = this._tail;
    this.head = this._head;
    this.mainMenuPlayer = (bool) (UnityEngine.Object) UnityEngine.Object.FindObjectOfType<MainMenuController>();
    if (this.mainMenuPlayer)
      return;
    if ((bool) (UnityEngine.Object) Player.Instance)
      this.UpdateShaders();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.UpdateShaders);
    ScenePortalManager.onFinishLoadingDecorations += new UnityAction(this.UpdateShaders);
  }

  private void OnDestroy()
  {
    if (this.mainMenuPlayer)
      return;
    ScenePortalManager.onFinishLoadingDecorations -= new UnityAction(this.UpdateShaders);
  }

  private void UpdateBodyPart(
    MeshGenerator renderer,
    Sprite[] sprites,
    int index,
    Vector2 offset,
    float sortingOrder,
    float northSortingOrder,
    bool useChestDirection = false)
  {
    if (index < 0 || sprites == null || index >= sprites.Length)
    {
      renderer.gameObject.SetActive(false);
    }
    else
    {
      renderer.gameObject.SetActive(true);
      renderer.sprite = sprites[index];
      renderer.transform.localPosition = new Vector3(offset.x, offset.y / 1.41421354f, (float) (-(double) offset.y / 1.4142135381698608)) * 0.0416666679f;
      float num = (float) (-((useChestDirection ? (int) this._player.GetChestDirection() : (int) this._player.facingDirection) == 0 ? (double) northSortingOrder : (double) sortingOrder) * 9.9999997473787516E-05);
      renderer.transform.localPosition += new Vector3(0.0f, num, num);
    }
  }

  private void UpdateTransform(
    Transform trans,
    Vector2 offset,
    float sortingOrder,
    float northSortingOrder)
  {
    trans.gameObject.SetActive(true);
    trans.localPosition = new Vector3(offset.x, offset.y / 1.41421354f, (float) (-(double) offset.y / 1.4142135381698608)) * 0.0416666679f;
    float num = (float) (-(this._player.facingDirection == Direction.North ? (double) northSortingOrder : (double) sortingOrder) * 9.9999997473787516E-05);
    trans.localPosition += new Vector3(0.0f, num, num);
  }

  public void LateUpdate()
  {
    this.transform.localPosition = new Vector3(this.Offset.x, this.Offset.y / 1.41421354f, (float) (-(double) this.Offset.y / 1.4142135381698608));
    this.topArmIndex = this._topArmAnimations.index;
    this.bottomArmIndex = this._bottomArmAnimations.index;
    this.armOffset = this._topArmAnimations.offset;
    this.headIndex = this._headAnimations.index;
    this.headOffset = this._headAnimations.offset;
    this.chestIndex = this._chestAnimations.index;
    this.chestOffset = this._chestAnimations.offset;
    this.legIndex = this._legAnimations.index;
    this.legOffset = this._legAnimations.offset;
    this.eyeIndex = this._eyeAnimations.index;
    this.eyeOffset = this._eyeAnimations.offset;
    this.mouthIndex = this._mouthAnimations.index;
    this.mouthOffset = this._mouthAnimations.offset;
    if (this.rotateChestDirection)
      this.RotatedHeadIndex();
    if (this.grabAnimation)
      this.GrabAnimation();
    int race = (int) this.race;
    if (this.race == (byte) 3)
    {
      this.HandleNageAnimations();
      this.UpdateBodyPart(this._chest, this._chestSprites, this.chestIndex, this.chestOffset, 8f, 8f);
      this.UpdateBodyPart(this._leg, this._legSprites, this.legIndex, this.legOffset, 9f, 9f);
    }
    else
    {
      this._leg.Squares = PlayerAnimationLayers.legSquares;
      this.UpdateBodyPart(this._chest, this._chestSprites, this.chestIndex, this.chestOffset, 10f, 10f);
      this.UpdateBodyPart(this._leg, this._legSprites, this.legIndex, this.legOffset, 9f, 9f);
    }
    this.UpdateBodyPart(this._head, this._headSprites, this.headIndex, this.headOffset, 14f, 14f);
    this.UpdateBodyPart(this._topArms, this._topArmSprites, this.topArmIndex, this.chestOffset, 21f, 21f);
    this.UpdateBodyPart(this._bottomArm, this._bottomArmSprites, this.bottomArmIndex, this.chestOffset, 6f, 6f);
    this.UpdateBodyPart(this._mouth, this._mouthSprites, this.mouthIndex, this.headOffset, 16f, 16f);
    if (this.eyeIndex >= 12)
      this.UpdateBodyPart(this._eye, this._eyeEmoteSprites, this.eyeIndex - 12, this.headOffset, this.race == (byte) 4 ? 18f : 18f, 18f);
    else
      this.UpdateBodyPart(this._eye, this._eyeSprites, this.eyeIndex, this.headOffset, this.race == (byte) 4 ? 18f : 18f, 18f);
    this.UpdateBodyPart(this._eyeGlow, this._eyeSprites, this.eyeIndex == -1 ? -1 : this.eyeIndex + 12, this.headOffset, 21f, 21f);
    this.UpdateBodyPart(this._gloves, this._glovesSprites, this.topArmIndex, this.chestOffset, 22f, 22f);
    this.UpdateBodyPart(this._backGloves, this._backGlovesSprites, this.bottomArmIndex, this.chestOffset, 8f, 8f);
    this.UpdateBodyPart(this._sleeves, this._sleevesSprites, this.topArmIndex, this.chestOffset, 23f, 23f);
    this.UpdateBodyPart(this._backSleeves, this._backSleevesSprites, this.bottomArmIndex, this.chestOffset, 12f, 12f);
    int index1 = this.headIndex;
    if (this.race == (byte) 4)
    {
      switch (this._hatType)
      {
        case HatType.Hat:
          this.UpdateBodyPart(this._hair, this._hairSprites, this._hairSprites.Length >= 20 ? this.headIndex * 5 + (int) ((double) Time.timeSinceLevelLoad * 6.0) % 5 + 20 : this.headIndex * 5 + (int) ((double) Time.timeSinceLevelLoad * 6.0) % 5, this.headOffset, 19f, 28f);
          break;
        case HatType.Helmet:
          this.UpdateBodyPart(this._hair, (Sprite[]) null, this.headIndex * 5 + (int) ((double) Time.timeSinceLevelLoad * 6.0) % 5, this.headOffset, 19f, 28f);
          break;
        case HatType.Wig:
          this.UpdateBodyPart(this._hair, (Sprite[]) null, this.headIndex * 5 + (int) ((double) Time.timeSinceLevelLoad * 6.0) % 5, this.headOffset, 19f, 28f);
          break;
        default:
          this.UpdateBodyPart(this._hair, this._hairSprites, this.headIndex * 5 + (int) ((double) Time.timeSinceLevelLoad * 6.0) % 5, this.headOffset, 19f, 28f);
          break;
      }
      this.UpdateBodyPart(this._hairGlow, (Sprite[]) null, -1, this.headOffset, 22f, 29f);
    }
    else
    {
      if (this._hairSprites != null)
      {
        bool flag = false;
        if (this._hairSprites.Length == 32 /*0x20*/ || this._hairSprites.Length == 24 || this._hairSprites.Length == 20 || this._hairSprites.Length == 16 /*0x10*/)
        {
          index1 = this.GetAnimatedHairIndex();
          flag = true;
        }
        switch (this._hatType)
        {
          case HatType.Hat:
            if (flag && this._hairSprites.Length == 16 /*0x10*/)
            {
              this.UpdateBodyPart(this._hair, this._hairSprites, index1, this.headOffset, 19f, 28f);
              break;
            }
            this.UpdateBodyPart(this._hair, this._hairSprites, this._hairSprites.Length >= 32 /*0x20*/ ? index1 + 16 /*0x10*/ : (this._hairSprites.Length >= 20 ? this.headIndex + 16 /*0x10*/ : this.headIndex), this.headOffset, 19f, 28f);
            break;
          case HatType.Helmet:
            this.UpdateBodyPart(this._hair, (Sprite[]) null, this.headIndex, this.headOffset, 19f, 28f);
            break;
          case HatType.Wig:
            this.UpdateBodyPart(this._hair, (Sprite[]) null, this.headIndex, this.headOffset, 19f, 28f);
            break;
          default:
            this.UpdateBodyPart(this._hair, this._hairSprites, index1, this.headOffset, 19f, 28f);
            break;
        }
      }
      this.UpdateBodyPart(this._hairGlow, this._hairSprites, -1, this.headOffset, 22f, 29f);
    }
    this._hair.SetDefault();
    this.UpdateBodyPart(this._hat, this._hatSprites, this._hatSprites.Length >= 9 ? this.GetAnimatedHatIndex(this._hatSprites.Length) : this.headIndex, this.headOffset, 20f, this._hatType == HatType.Horns ? 18f : 29f);
    this._hat.SetDefault();
    this.UpdateBodyPart(this._hatGlow, this._hatSprites, this._hatSprites.Length == 8 ? this.chestIndex + 4 : -1, this.headOffset, 21f, 30f);
    this._hatGlow.SetDefault();
    int index2 = this.headIndex;
    if (this._hatType == HatType.Helmet)
      index2 = -1;
    if (this.race == (byte) 1 || this.race == (byte) 2)
      this.UpdateBodyPart(this._ears, this._earsSprites, index2, this.headOffset, 21f, 15f);
    else
      this.UpdateBodyPart(this._ears, this._earsSprites, index2, this.headOffset, 15f, 15f);
    this.UpdateBodyPart(this._chestArmor, this._chestArmorSprites, this.chestIndex, this.chestOffset, 13f, 13f);
    if (this.race == (byte) 3)
      this.UpdateBodyPart(this._pants, (Sprite[]) null, this.legIndex, this.legOffset, 11f, 11f);
    else
      this.UpdateBodyPart(this._pants, this._pantsSprites, this.legIndex, this.legOffset, 11f, 11f);
    int animatedWingIndex = this.GetAnimatedWingIndex(this._backSprites.Length);
    this.UpdateBodyPart(this._back, this._backSprites, animatedWingIndex, this.chestOffset, 1f, 31f, true);
    this._back.SetDefault();
    this.UpdateBodyPart(this._wingGlow, this._backSprites, animatedWingIndex + 16 /*0x10*/, this.chestOffset, 2f, 32f, true);
    this._wingGlow.SetDefault();
    this.UpdateBodyPart(this._tail, this._tailSprites, this._tailSprites == null || this._tailSprites.Length <= 4 ? this.chestIndex : this.chestIndex * 4 + (int) ((double) Time.timeSinceLevelLoad * 4.0) % 4, this.legOffset, 2f, 27.5f, true);
    this.UpdateBodyPart(this._overlay, this._overlaySprites, 0, this.legOffset, 50f, 50f);
    this.UpdateBodyPart(this._face, !this.faceOnTopOfHair || this._hatType != HatType.Helmet ? this._faceSprites : (Sprite[]) null, this.headIndex, this.headOffset, this.faceOnTopOfHair ? 20f : 17f, this.faceBehindHairWhenFacingNorth ? 29.5f : 17f);
    if (!((UnityEngine.Object) this._useItem != (UnityEngine.Object) null))
      return;
    this.UpdateTransform(this._useItem, this.chestOffset + new Vector2(0.0f, 15f), 20.5f, 0.0f);
  }

  private void RotatedHeadIndex()
  {
    if (!this.rotateChestDirection)
      return;
    switch (this.headIndex)
    {
      case 0:
        this.headIndex = 3;
        break;
      case 1:
        this.headIndex = 0;
        break;
      case 2:
        this.headIndex = 1;
        break;
      case 3:
        this.headIndex = 2;
        break;
    }
  }

  private void GrabAnimation()
  {
    if (!this.grabAnimation)
      return;
    switch (this.headIndex)
    {
      case 0:
        this.topArmIndex = 10;
        this.legIndex = 2;
        break;
      case 1:
        this.topArmIndex = 25;
        this.legIndex = 8;
        break;
      case 2:
        this.topArmIndex = 40;
        this.legIndex = 14;
        break;
      case 3:
        this.topArmIndex = 55;
        this.legIndex = 20;
        break;
    }
  }

  public void UpdateShaders()
  {
    this.DelayOneFrame((Action) (() =>
    {
      string underwaterVariant = PlayerAnimationLayers.UnderwaterVariant;
      this.UpdateLayerShader(this._leg, "Materials/PlayerMaterial_Breath" + underwaterVariant);
      this.UpdateLayerShader(this._topArms, "Materials/PlayerMaterial_Breath" + underwaterVariant);
      this.UpdateLayerShader(this._bottomArm, "Materials/PlayerMaterial_Breath" + underwaterVariant);
      this.UpdateLayerShader(this._gloves, "Materials/PlayerMaterial_Breath" + underwaterVariant);
      this.UpdateLayerShader(this._backGloves, "Materials/PlayerMaterial_Breath" + underwaterVariant);
      this.UpdateLayerShader(this._back, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._tail, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._sleeves, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._backSleeves, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._hat, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._hair, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._eye, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._mouth, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._ears, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._head, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._chestArmor, "Materials/PlayerMaterial_Breath" + underwaterVariant);
      this.UpdateLayerShader(this._chest, "Materials/PlayerMaterial_Breath" + underwaterVariant);
      this.UpdateLayerShader(this._pants, "Materials/PlayerMaterial_Breath" + underwaterVariant);
      this.UpdateLayerShader(this._overlay, "Materials/PlayerMaterial_NoBreath" + underwaterVariant);
      this.UpdateLayerShader(this._face, "Materials/MainMaterial_Fade_Player" + underwaterVariant);
    }));
  }

  private void UpdateLayerShader(MeshGenerator meshGen, string shaderToLoad)
  {
    if (!meshGen.shader.name.Contains("Player"))
      return;
    meshGen.shader = Resources.Load<Material>(shaderToLoad);
  }

  public void SetClothingLayer(
    ClothingLayer clothingLayer,
    Sprite[] sprites,
    Material material,
    GameObject extra)
  {
    string underwaterVariant = PlayerAnimationLayers.UnderwaterVariant;
    switch (clothingLayer)
    {
      case ClothingLayer.FrontArms:
        this._topArmSprites = sprites;
        this._topArms.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_Breath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._topArms.transform);
        break;
      case ClothingLayer.BackArms:
        this._bottomArmSprites = sprites;
        this._bottomArm.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_Breath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._bottomArm.transform);
        break;
      case ClothingLayer.FrontGloves:
        this._glovesSprites = sprites;
        this._gloves.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_Breath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._gloves.transform);
        break;
      case ClothingLayer.BackGloves:
        this._backGlovesSprites = sprites;
        this._backGloves.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_Breath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._backGloves.transform);
        break;
      case ClothingLayer.Back:
        this._backSprites = sprites;
        this._back.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._back.transform);
        break;
      case ClothingLayer.Tail:
        this._tailSprites = sprites;
        this._tail.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._tail.transform);
        break;
      case ClothingLayer.FrontSleeves:
        this._sleevesSprites = sprites;
        this._sleeves.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._sleeves.transform);
        break;
      case ClothingLayer.Hat:
        this._hatSprites = sprites;
        this._hat.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._hat.transform);
        break;
      case ClothingLayer.Hair:
        this._hairSprites = sprites;
        this._hair.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._hair.transform);
        break;
      case ClothingLayer.Eyes:
        this._eyeSprites = sprites;
        this._eye.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._eye.transform);
        break;
      case ClothingLayer.Mouth:
        this._mouthSprites = sprites;
        this._mouth.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._mouth.transform);
        break;
      case ClothingLayer.Ears:
        this._earsSprites = sprites;
        this._ears.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._ears.transform);
        break;
      case ClothingLayer.Head:
        this._headSprites = sprites;
        this._head.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._head.transform);
        break;
      case ClothingLayer.Chest:
        this._chestArmorSprites = sprites;
        this._chestArmor.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_Breath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._chestArmor.transform);
        break;
      case ClothingLayer.Body:
        this._chestSprites = sprites;
        this._chest.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_Breath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._chest.transform);
        break;
      case ClothingLayer.Pants:
        this._pantsSprites = sprites;
        this._pants.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_Breath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._pants.transform);
        break;
      case ClothingLayer.Legs:
        this._legSprites = sprites;
        this._leg.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_Breath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._leg.transform);
        break;
      case ClothingLayer.Overlay:
        this._overlaySprites = sprites;
        this._overlay.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._overlay.transform);
        break;
      case ClothingLayer.Face:
        this._faceSprites = sprites;
        this._face.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/MainMaterial_Fade_Player" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._face.transform);
        break;
      case ClothingLayer.BackSleeves:
        this._backSleevesSprites = sprites;
        this._backSleeves.shader = (UnityEngine.Object) material == (UnityEngine.Object) null ? Resources.Load<Material>("Materials/PlayerMaterial_NoBreath" + underwaterVariant) : material;
        this.InstantiateExtra(extra, this._backSleeves.transform);
        break;
    }
  }

  private static string UnderwaterVariant
  {
    get
    {
      string underwaterVariant = "";
      if ((UnityEngine.Object) SceneSettingsManager.Instance != (UnityEngine.Object) null && (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (UnityEngine.Object) null)
        underwaterVariant = SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.BrinestoneDeeps ? "_Underwater" : "";
      return underwaterVariant;
    }
  }

  private void InstantiateExtra(GameObject extra, Transform layer)
  {
    foreach (Component component in layer.transform)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    if (!((UnityEngine.Object) extra != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.Instantiate<GameObject>(extra, extra.transform.localPosition, Quaternion.identity, layer.transform).transform.localPosition = extra.transform.localPosition;
  }

  public void EquipArmor(ArmorType armorType, int armorID)
  {
    Database.GetData<ArmorData>(armorID, (Action<ArmorData>) (armorData =>
    {
      if ((bool) (UnityEngine.Object) armorData)
        this.EquipArmor(armorData);
      else
        this.UnequipArmor(armorType);
    }));
  }

  public void EquipArmor(ArmorData armorData)
  {
    switch (armorData.armorType)
    {
      case ArmorType.Chest:
        ClothingLayerData style1 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetStyle(ClothingLayer.Chest, armorData.Style);
        this.SetClothingLayer(ClothingLayer.BackSleeves, (Sprite[]) null, (Material) null, (GameObject) null);
        if ((UnityEngine.Object) style1 == (UnityEngine.Object) null)
        {
          this.UnequipArmor(armorData.armorType);
          break;
        }
        this.SetClothingLayer(style1);
        break;
      case ArmorType.Pants:
        ClothingLayerData style2 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetStyle(ClothingLayer.Pants, armorData.Style);
        if ((UnityEngine.Object) style2 == (UnityEngine.Object) null)
        {
          this.UnequipArmor(armorData.armorType);
          break;
        }
        this.SetClothingLayer(style2);
        break;
      case ArmorType.Gloves:
        ClothingLayerData style3 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetStyle(ClothingLayer.FrontGloves, armorData.Style);
        if ((UnityEngine.Object) style3 == (UnityEngine.Object) null)
        {
          this.UnequipArmor(armorData.armorType);
          break;
        }
        this.SetClothingLayer(style3);
        break;
      case ArmorType.Hat:
        ClothingLayerData style4 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetStyle(ClothingLayer.Hat, armorData.Style);
        if ((UnityEngine.Object) style4 == (UnityEngine.Object) null)
        {
          this.UnequipArmor(armorData.armorType);
          break;
        }
        this.SetClothingLayer(style4);
        break;
      case ArmorType.Back:
        ClothingLayerData style5 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetStyle(ClothingLayer.Back, armorData.Style);
        if ((UnityEngine.Object) style5 == (UnityEngine.Object) null)
        {
          this.UnequipArmor(armorData.armorType);
          break;
        }
        this.SetClothingLayer(style5);
        break;
    }
  }

  public void UnequipArmor(ArmorType armorType)
  {
    if (SingletonBehaviour<ClothingLoader>.Instance.LoadedClothing)
      return;
    switch (armorType)
    {
      case ArmorType.Chest:
        ClothingLayerData playerStyle1 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetPlayerStyle(this._player.AnimationLayers, ClothingLayer.Chest);
        this.SetClothingLayer(ClothingLayer.BackSleeves, (Sprite[]) null, (Material) null, (GameObject) null);
        if ((UnityEngine.Object) playerStyle1 == (UnityEngine.Object) null)
        {
          this.SetClothingLayer(ClothingLayer.Chest, (Sprite[]) null, (Material) null, (GameObject) null);
          this.SetClothingLayer(ClothingLayer.FrontSleeves, (Sprite[]) null, (Material) null, (GameObject) null);
          break;
        }
        this.SetClothingLayer(playerStyle1);
        break;
      case ArmorType.Pants:
        ClothingLayerData playerStyle2 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetPlayerStyle(this._player.AnimationLayers, ClothingLayer.Pants);
        if ((UnityEngine.Object) playerStyle2 == (UnityEngine.Object) null)
        {
          this.SetClothingLayer(ClothingLayer.Pants, (Sprite[]) null, (Material) null, (GameObject) null);
          break;
        }
        this.SetClothingLayer(playerStyle2);
        break;
      case ArmorType.Gloves:
        ClothingLayerData playerStyle3 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetPlayerStyle(this._player.AnimationLayers, ClothingLayer.FrontGloves);
        if ((UnityEngine.Object) playerStyle3 == (UnityEngine.Object) null)
        {
          this.SetClothingLayer(ClothingLayer.FrontGloves, (Sprite[]) null, (Material) null, (GameObject) null);
          this.SetClothingLayer(ClothingLayer.BackGloves, (Sprite[]) null, (Material) null, (GameObject) null);
          break;
        }
        this.SetClothingLayer(playerStyle3);
        break;
      case ArmorType.Hat:
        ClothingLayerData playerStyle4 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetPlayerStyle(this._player.AnimationLayers, ClothingLayer.Hat);
        if ((UnityEngine.Object) playerStyle4 == (UnityEngine.Object) null)
        {
          this.SetClothingLayer(ClothingLayer.Hat, (Sprite[]) null, (Material) null, (GameObject) null);
          break;
        }
        this.SetClothingLayer(playerStyle4);
        break;
      case ArmorType.Back:
        ClothingLayerData playerStyle5 = SingletonBehaviour<CharacterClothingStyles>.Instance.GetPlayerStyle(this._player.AnimationLayers, ClothingLayer.Back);
        if ((UnityEngine.Object) playerStyle5 == (UnityEngine.Object) null)
        {
          this.SetClothingLayer(ClothingLayer.Back, (Sprite[]) null, (Material) null, (GameObject) null);
          break;
        }
        this.SetClothingLayer(playerStyle5);
        break;
    }
  }

  public void SetClothingLayer(
    ClothingLayerInfo clothingLayerInfo,
    Material material = null,
    GameObject extra = null)
  {
    this.SetClothingLayer(clothingLayerInfo.clothingLayer, clothingLayerInfo.sprites, material, extra);
  }

  public void SetClothingLayer(ClothingLayerData clothingLayerData)
  {
    foreach (ClothingLayer clothingLayer in clothingLayerData.clothingLayers)
      this.currentlyLoadingClothing[clothingLayer] = clothingLayerData;
    clothingLayerData.LoadClothingSprites((UnityAction<ClothingLayerSprites>) (clothingLayerSprites =>
    {
      foreach (ClothingLayerInfo clothingLayerInfo in clothingLayerSprites._clothingLayerInfo)
      {
        if ((UnityEngine.Object) this.currentlyLoadingClothing[clothingLayerInfo.clothingLayer] != (UnityEngine.Object) clothingLayerData)
          return;
        this.SetClothingLayer(clothingLayerInfo, clothingLayerData.material, clothingLayerData.extra);
      }
      if (clothingLayerData.isHelmet)
      {
        this._hatType = clothingLayerData.HatHair;
      }
      else
      {
        if (!clothingLayerData.isFace)
          return;
        this.faceOnTopOfHair = clothingLayerData.faceOnTopOfHair;
        this.faceBehindHairWhenFacingNorth = clothingLayerData.faceBehindHairWhenFacingNorth;
      }
    }));
  }

  private void HandleNageAnimations()
  {
    this._leg.Squares = PlayerAnimationLayers.nagaLegSquares;
    bool flag = false;
    switch (this.topArmIndex)
    {
      case 0:
      case 1:
      case 2:
      case 3:
      case 4:
      case 15:
      case 16 /*0x10*/:
      case 17:
      case 18:
      case 19:
      case 30:
      case 31 /*0x1F*/:
      case 32 /*0x20*/:
      case 33:
      case 34:
      case 45:
      case 46:
      case 47:
      case 48 /*0x30*/:
      case 49:
        flag = true;
        break;
    }
    switch (this.legIndex)
    {
      case 0:
        this.legIndex = 0;
        break;
      case 1:
      case 2:
      case 3:
      case 4:
        this.legIndex = 2 + (int) ((double) Time.timeSinceLevelLoad * 6.0) % 8;
        if (flag)
        {
          this.topArmIndex = 2 + (int) ((double) Time.timeSinceLevelLoad * 6.0 / 4.0 + 1.0) % 2;
          this.bottomArmIndex = -1;
          break;
        }
        break;
      case 5:
        this.legIndex = 1;
        break;
      case 6:
        this.legIndex = 10;
        break;
      case 7:
      case 8:
      case 9:
      case 10:
        this.legIndex = 12 + (int) ((double) Time.timeSinceLevelLoad * 6.0) % 8;
        if (flag)
        {
          this.topArmIndex = 17 + (int) ((double) Time.timeSinceLevelLoad * 6.0 / 4.0 + 1.0) % 2;
          this.bottomArmIndex = 2 + (int) ((double) Time.timeSinceLevelLoad * 6.0 / 4.0 + 1.0) % 2;
          break;
        }
        break;
      case 11:
        this.legIndex = 11;
        break;
      case 12:
        this.legIndex = 20;
        break;
      case 13:
      case 14:
      case 15:
      case 16 /*0x10*/:
        this.legIndex = 22 + (int) ((double) Time.timeSinceLevelLoad * 6.0) % 8;
        if (flag)
        {
          this.topArmIndex = 32 /*0x20*/ + (int) ((double) Time.timeSinceLevelLoad * 6.0 / 4.0 + 1.0) % 2;
          this.bottomArmIndex = -1;
          break;
        }
        break;
      case 17:
        this.legIndex = 21;
        break;
      case 18:
        this.legIndex = 30;
        break;
      case 19:
      case 20:
      case 21:
      case 22:
        this.legIndex = 32 /*0x20*/ + (int) ((double) Time.timeSinceLevelLoad * 6.0) % 8;
        if (flag)
        {
          this.topArmIndex = 47 + (int) ((double) Time.timeSinceLevelLoad * 6.0 / 4.0 + 1.0) % 2;
          this.bottomArmIndex = 6 + (int) ((double) Time.timeSinceLevelLoad * 6.0 / 4.0 + 1.0) % 2;
          break;
        }
        break;
      case 23:
        this.legIndex = 31 /*0x1F*/;
        break;
    }
    switch (this.legIndex)
    {
      case 1:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 2:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 3:
        this.chestOffset = new Vector2(1f, -1f);
        break;
      case 4:
        this.chestOffset = new Vector2(2f, -1f);
        break;
      case 5:
        this.chestOffset = new Vector2(1f, -1f);
        break;
      case 6:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 7:
        this.chestOffset = new Vector2(-1f, -1f);
        break;
      case 8:
        this.chestOffset = new Vector2(-2f, -1f);
        break;
      case 9:
        this.chestOffset = new Vector2(-1f, -1f);
        break;
      case 10:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 11:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 12:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 13:
        this.chestOffset = new Vector2(0.0f, -2f);
        break;
      case 14:
        this.chestOffset = new Vector2(0.0f, -2f);
        break;
      case 15:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 16 /*0x10*/:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 17:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 18:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 19:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 20:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 21:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 22:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 23:
        this.chestOffset = new Vector2(-1f, -1f);
        break;
      case 24:
        this.chestOffset = new Vector2(-2f, -1f);
        break;
      case 25:
        this.chestOffset = new Vector2(-1f, -1f);
        break;
      case 26:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 27:
        this.chestOffset = new Vector2(1f, -1f);
        break;
      case 28:
        this.chestOffset = new Vector2(2f, -1f);
        break;
      case 29:
        this.chestOffset = new Vector2(1f, -1f);
        break;
      case 30:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 31 /*0x1F*/:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 32 /*0x20*/:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 33:
        this.chestOffset = new Vector2(0.0f, -2f);
        break;
      case 34:
        this.chestOffset = new Vector2(0.0f, -2f);
        break;
      case 35:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 36:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      case 37:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 38:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
      case 39:
        this.chestOffset = new Vector2(0.0f, -1f);
        break;
      default:
        this.chestOffset = new Vector2(0.0f, 0.0f);
        break;
    }
    this.headOffset = this.chestOffset;
    this.armOffset = this.chestOffset;
    this.eyeOffset = this.chestOffset;
    this.mouthOffset = this.chestOffset;
  }

  private int GetAnimatedHairIndex()
  {
    int num = (int) (((double) Time.timeSinceLevelLoad + (double) this.randomTimeOffset + 1.25) * 5.0) % ((double) this._player.Velocity.magnitude > 0.10000000149011612 || !this._player.Grounded ? 4 : 20);
    if (num >= 4)
      num = 0;
    if (((double) this._player.Velocity.magnitude > 0.10000000149011612 || !this._player.Grounded) && num == 0)
      num = 2;
    return this.headIndex * 4 + num;
  }

  private int GetAnimatedHatIndex(int frames)
  {
    int num1 = frames / 4;
    int num2 = (int) (((double) Time.timeSinceLevelLoad + (double) this.randomTimeOffset + 0.25) * 5.0) % ((double) this._player.Velocity.magnitude > 0.10000000149011612 || !this._player.Grounded ? num1 : num1 * 3);
    if (num2 >= num1)
      num2 = 0;
    return this.headIndex * num1 + num2;
  }

  private int GetAnimatedChestIndex(int frames)
  {
    int num1 = frames / 4;
    int num2 = (int) (((double) Time.timeSinceLevelLoad + (double) this.randomTimeOffset + 0.25) * 5.0) % ((double) this._player.Velocity.magnitude > 0.10000000149011612 || !this._player.Grounded ? num1 : num1 * 3);
    if (num2 >= num1)
      num2 = 0;
    return this.chestIndex * num1 + num2;
  }

  private int GetAnimatedWingIndex(int spriteCount)
  {
    int animatedWingIndex;
    if (spriteCount == 12)
    {
      if (this._player.Grounded)
      {
        int num = (int) (((double) Time.timeSinceLevelLoad + (double) this.randomTimeOffset) * 5.0) % 20;
        if (num == 3)
          num = 1;
        if (num >= 4)
          num = 0;
        animatedWingIndex = this.chestIndex * 3 + num;
      }
      else
        animatedWingIndex = this.chestIndex * 3 + 2;
    }
    else if (this._player.Grounded)
    {
      int num = (int) (((double) Time.timeSinceLevelLoad + (double) this.randomTimeOffset) * 5.0) % 20;
      if (num >= 4)
        num = 0;
      animatedWingIndex = this.chestIndex * 4 + num;
    }
    else
      animatedWingIndex = this.chestIndex * 4 + 2;
    return animatedWingIndex;
  }

  private int GetHatIndex(int spriteCount)
  {
    int hatIndex;
    if (spriteCount == 12)
    {
      if (this._player.Grounded)
      {
        int num = (int) (((double) Time.timeSinceLevelLoad + (double) this.randomTimeOffset) * 5.0) % 20;
        if (num == 3)
          num = 1;
        if (num >= 4)
          num = 0;
        hatIndex = this.chestIndex * 3 + num;
      }
      else
        hatIndex = this.chestIndex * 3 + 2;
    }
    else if (this._player.Grounded)
    {
      int num = (int) (((double) Time.timeSinceLevelLoad + (double) this.randomTimeOffset) * 5.0) % 20;
      if (num >= 4)
        num = 0;
      hatIndex = this.chestIndex * 4 + num;
    }
    else
      hatIndex = this.chestIndex * 4 + 2;
    return hatIndex;
  }

  public static int GetSortingOrderByLayer(ClothingLayer layer)
  {
    switch (layer)
    {
      case ClothingLayer.FrontArms:
        return 21;
      case ClothingLayer.BackArms:
        return 6;
      case ClothingLayer.FrontGloves:
        return 23;
      case ClothingLayer.BackGloves:
        return 8;
      case ClothingLayer.Back:
        return 1;
      case ClothingLayer.Tail:
        return 2;
      case ClothingLayer.FrontSleeves:
        return 22;
      case ClothingLayer.Hat:
        return 20;
      case ClothingLayer.Hair:
        return 19;
      case ClothingLayer.Eyes:
        return 18;
      case ClothingLayer.Mouth:
        return 17;
      case ClothingLayer.Ears:
        return 15;
      case ClothingLayer.Head:
        return 14;
      case ClothingLayer.Chest:
        return 13;
      case ClothingLayer.Body:
        return 8;
      case ClothingLayer.Pants:
        return 11;
      case ClothingLayer.Legs:
        return 9;
      case ClothingLayer.Overlay:
        return 50;
      case ClothingLayer.Face:
        return 16 /*0x10*/;
      case ClothingLayer.HairAccessory:
        return 10;
      case ClothingLayer.BackSleeves:
        return 12;
      default:
        return 0;
    }
  }
}
