// Decompiled with JetBrains decompiler
// Type: KidGraphics
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wish;

#nullable disable
public class KidGraphics : MonoBehaviour
{
  [Header("Head")]
  [Tooltip("South North East West, order for animations")]
  public int[] headIndex;
  public Vector2[] headOffset;
  private Animation _headAnimation;
  [SerializeField]
  private MeshGenerator _head;
  [SerializeField]
  private Animator headAnimator;
  [Header("Head Glow")]
  [Tooltip("South North East West, order for animations")]
  public int[] headGlowIndex;
  public Vector2[] headGlowOffset;
  private Animation _headGlowAnimation;
  [SerializeField]
  private MeshGenerator _headGlow;
  [Header("Hair")]
  [Tooltip("South North East West, order for animations")]
  public int[] hairIndex;
  public Vector2[] hairOffset;
  private Animation _hairAnimation;
  [SerializeField]
  private MeshGenerator _hair;
  [SerializeField]
  private Animator hairAnimator;
  [Header("Hair Glow")]
  [Tooltip("South North East West, order for animations")]
  public int[] hairGlowIndex;
  public Vector2[] hairGlowOffset;
  private Animation _hairGlowAnimation;
  [SerializeField]
  private MeshGenerator _hairGlow;
  [Header("Body")]
  [Tooltip("South North East West, order for animations")]
  public int[] bodyIndex;
  public Vector2[] bodyOffset;
  [SerializeField]
  private MeshGenerator _body;
  [SerializeField]
  private Animator bodyAnimator;
  [Header("Wings")]
  [Tooltip("South North East West, order for animations")]
  public int[] wingIndex;
  public Vector2[] wingOffset;
  [SerializeField]
  private MeshGenerator _wing;
  [SerializeField]
  private Animator wingAnimator;
  [Header("Wings Glow")]
  [Tooltip("South North East West, order for animations")]
  public int[] wingsGlowIndex;
  public Vector2[] wingsGlowOffset;
  private Animation _wingsGlowAnimation;
  [SerializeField]
  private MeshGenerator _wingsGlow;
  [Header("Face")]
  [Tooltip("South North East West, order for animations")]
  public int[] faceIndex;
  public Vector2[] faceOffset;
  [SerializeField]
  private MeshGenerator _face;
  [SerializeField]
  private Animator faceAnimator;
  [Header("Outfit")]
  [Tooltip("South North East West, order for animations")]
  public int[] outfitIndex;
  public Vector2[] outfitOffset;
  [SerializeField]
  private MeshGenerator _outfit;
  [SerializeField]
  private Animator outfitAnimator;
  [Header("Tail")]
  [Tooltip("South North East West, order for animations")]
  public int[] tailIndex;
  public Vector2[] tailOffset;
  [SerializeField]
  private MeshGenerator _tail;
  [SerializeField]
  private Animator tailAnimator;
  [Header("Eyes")]
  [Tooltip("South North East West, order for animations")]
  public int[] eyeIndex;
  public Vector2[] eyeOffset;
  [SerializeField]
  private MeshGenerator _eyes;
  [SerializeField]
  private Animator eyeAnimator;
  [Header("Eyes Glow")]
  [Tooltip("South North East West, order for animations")]
  public int[] eyesGlowIndex;
  public Vector2[] eyesGlowOffset;
  private Animation _eyesGlowAnimation;
  [SerializeField]
  private MeshGenerator _eyesGlow;
  public KidGraphics.KidDataAndColor selectedHead;
  public KidGraphics.KidDataAndColor selectedHeadGlow;
  public KidGraphics.KidDataAndColor selectedHair;
  public KidGraphics.KidDataAndColor selectedHairGlow;
  public KidGraphics.KidDataAndColor selectedFace;
  public KidGraphics.KidDataAndColor selectedWings;
  public KidGraphics.KidDataAndColor selectedWingsGlow;
  public KidGraphics.KidDataAndColor selectedBody;
  public KidGraphics.KidDataAndColor selectedOutfit;
  public KidGraphics.KidDataAndColor selectedTail;
  public KidGraphics.KidDataAndColor selectedEyes;
  public KidGraphics.KidDataAndColor selectedEyesGlow;
  public KidGraphics.KidDataAndColor defaultHead;
  public KidGraphics.KidDataAndColor defaultHair;
  public KidGraphics.KidDataAndColor defaultFace;
  public KidGraphics.KidDataAndColor defualtWings;
  public KidGraphics.KidDataAndColor defualtBody;
  public KidGraphics.KidDataAndColor defaultOutfit;
  public KidGraphics.KidDataAndColor defaultTail;
  public KidGraphics.KidDataAndColor defaultEyes;
  [SerializeField]
  private AnimationIndex headAnimations;
  [SerializeField]
  private AnimationIndex hairAnimations;
  [SerializeField]
  private AnimationIndex faceAnimations;
  [SerializeField]
  private AnimationIndex wingsAnimations;
  [SerializeField]
  private AnimationIndex bodyAnimations;
  [SerializeField]
  private AnimationIndex outfitAnimations;
  [SerializeField]
  private AnimationIndex tailAnimations;
  [SerializeField]
  private AnimationIndex eyesAnimations;
  [HideInInspector]
  public Direction facingDirection = Direction.South;
  private List<KidGraphics.KidDataAndColor> savedDataAndColors = new List<KidGraphics.KidDataAndColor>();
  [SerializeField]
  private NPCAI npcAI;

  public void UpdateSpeed(float speed)
  {
    this.headAnimator.SetFloat("Speed", speed);
    this.hairAnimator.SetFloat("Speed", speed);
    this.faceAnimator.SetFloat("Speed", speed);
    this.wingAnimator.SetFloat("Speed", speed);
    this.bodyAnimator.SetFloat("Speed", speed);
    this.outfitAnimator.SetFloat("Speed", speed);
    this.tailAnimator.SetFloat("Speed", speed);
    this.eyeAnimator.SetFloat("Speed", speed);
  }

  public void Initialize()
  {
    this.SetDefaultClothing();
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.kidClothingDatas.Count == 0)
      Debug.Log((object) "No clothing data found, using default");
    else
      this.SetClothingFromSave();
  }

  private void SetDefaultClothing()
  {
    this.selectedHead = this.defaultHead;
    this.selectedEyes = this.defaultEyes;
    this.selectedHair = this.defaultHair;
    this.selectedFace = this.defaultFace;
    this.selectedWings = this.defualtWings;
    this.selectedBody = this.defualtBody;
    this.selectedOutfit = this.defaultOutfit;
    this.selectedTail = this.defaultTail;
  }

  private void SetClothingFromSave()
  {
    foreach (KidClothingData kidClothingData in (IEnumerable<KidClothingData>) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.kidClothingDatas)
    {
      KidClothingData item = kidClothingData;
      Database.GetData<KidCloathingData>(item.ClothingID, (Action<KidCloathingData>) (data =>
      {
        if ((UnityEngine.Object) data == (UnityEngine.Object) null)
        {
          Debug.LogError((object) ("Could not find clothing data for " + item.ClothingID.ToString()));
        }
        else
        {
          (KidCloathingData, ClothingColor) valueTuple = (data, item.ClothingColor);
          this.SetSelectedLayer(data.ClothingLayer, valueTuple);
        }
      }));
    }
  }

  private void SetSelectedLayer(ClothingLayer layer, (KidCloathingData, ClothingColor) item)
  {
    switch (layer)
    {
      case ClothingLayer.Back:
        this.selectedWings = new KidGraphics.KidDataAndColor(item.Item1, item.Item2);
        if (!this.selectedWings.KidClothingData.HasGlow)
          break;
        this.selectedWingsGlow = new KidGraphics.KidDataAndColor(this.selectedWings.KidClothingData, item.Item2);
        break;
      case ClothingLayer.Tail:
        this.selectedTail = new KidGraphics.KidDataAndColor(item.Item1, item.Item2);
        break;
      case ClothingLayer.Hair:
        this.selectedHair = new KidGraphics.KidDataAndColor(item.Item1, item.Item2);
        if (!this.selectedHair.KidClothingData.HasGlow)
          break;
        this.selectedHairGlow = new KidGraphics.KidDataAndColor(this.selectedHair.KidClothingData, item.Item2);
        break;
      case ClothingLayer.Eyes:
        this.selectedEyes = new KidGraphics.KidDataAndColor(item.Item1, item.Item2);
        if (!this.selectedEyes.KidClothingData.HasGlow)
          break;
        this.selectedEyesGlow = new KidGraphics.KidDataAndColor(this.selectedEyes.KidClothingData, item.Item2);
        break;
      case ClothingLayer.Head:
        this.selectedHead = new KidGraphics.KidDataAndColor(item.Item1, item.Item2);
        if (!this.selectedHead.KidClothingData.HasGlow)
          break;
        this.selectedHeadGlow = new KidGraphics.KidDataAndColor(this.selectedHead.KidClothingData, item.Item2);
        break;
      case ClothingLayer.Chest:
        this.selectedOutfit = new KidGraphics.KidDataAndColor(item.Item1, item.Item2);
        break;
      case ClothingLayer.Body:
        this.selectedBody = new KidGraphics.KidDataAndColor(item.Item1, item.Item2);
        break;
      case ClothingLayer.Face:
        this.selectedFace = new KidGraphics.KidDataAndColor(item.Item1, item.Item2);
        break;
    }
  }

  public void UpdateSingleItem(KidCloathingData data, ClothingColor color)
  {
    switch (data.ClothingLayer)
    {
      case ClothingLayer.Back:
        this.selectedWings = new KidGraphics.KidDataAndColor(data, color);
        if (!data.HasGlow)
          break;
        this.selectedWingsGlow = new KidGraphics.KidDataAndColor(data, color);
        break;
      case ClothingLayer.Tail:
        this.selectedTail = new KidGraphics.KidDataAndColor(data, color);
        break;
      case ClothingLayer.Hair:
        this.selectedHair = new KidGraphics.KidDataAndColor(data, color);
        if (!data.HasGlow)
          break;
        this.selectedHairGlow = new KidGraphics.KidDataAndColor(data, color);
        break;
      case ClothingLayer.Eyes:
        this.selectedEyes = new KidGraphics.KidDataAndColor(data, color);
        if (!data.HasGlow)
          break;
        this.selectedEyesGlow = new KidGraphics.KidDataAndColor(data, color);
        break;
      case ClothingLayer.Head:
        this.selectedHead = new KidGraphics.KidDataAndColor(data, color);
        if (!data.HasGlow)
          break;
        this.selectedHeadGlow = new KidGraphics.KidDataAndColor(data, color);
        break;
      case ClothingLayer.Chest:
        this.selectedOutfit = new KidGraphics.KidDataAndColor(data, color);
        break;
      case ClothingLayer.Body:
        this.selectedBody = new KidGraphics.KidDataAndColor(data, color);
        break;
      case ClothingLayer.Face:
        this.selectedFace = new KidGraphics.KidDataAndColor(data, color);
        break;
    }
  }

  private void Start()
  {
    this._wing.Offset(0, 0, this.GetDirctionalIndex(this.wingIndex, this.facingDirection));
    this.SetDefaultClothing();
    this.Initialize();
  }

  private void LateUpdate()
  {
    if ((bool) (UnityEngine.Object) this.npcAI)
    {
      this.UpdateSpeed(this.npcAI.GetSpeed());
      this.facingDirection = this.GetComponentInParent<NPCAI>().FacingDirection;
    }
    int index1 = this.bodyAnimations.index;
    int index2 = this.hairAnimations.index;
    int index3 = this.faceAnimations.index;
    int index4 = this.wingsAnimations.index;
    int index5 = this.outfitAnimations.index;
    int index6 = this.headAnimations.index;
    int index7 = this.tailAnimations.index;
    int index8 = this.eyesAnimations.index;
    this.UpdateBodyPart(this._body, this.selectedBody.GetDirectionalClip(this.facingDirection).Frames, index1, this.GetDirctionalOffset(this.bodyOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.bodyIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.bodyIndex, this.facingDirection));
    this.UpdateBodyPart(this._hair, this.selectedHair.GetDirectionalClip(this.facingDirection).Frames, index2, this.GetDirctionalOffset(this.hairOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.hairIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.hairIndex, this.facingDirection));
    if (this.selectedHair.KidClothingData.HasGlow)
    {
      this._hairGlow.gameObject.SetActive(true);
      this.UpdateBodyPart(this._hairGlow, this.selectedHairGlow.GetDirectionalClip(this.facingDirection, true).Frames, index2, this.GetDirctionalOffset(this.hairGlowOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.hairGlowIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.hairGlowIndex, this.facingDirection));
    }
    else
      this._hairGlow.gameObject.SetActive(false);
    this.UpdateBodyPart(this._face, this.selectedFace.GetDirectionalClip(this.facingDirection).Frames, index3, this.GetDirctionalOffset(this.faceOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.faceIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.faceIndex, this.facingDirection));
    this.UpdateBodyPart(this._wing, this.selectedWings.GetDirectionalClip(this.facingDirection).Frames, index4, this.GetDirctionalOffset(this.wingOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.wingIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.wingIndex, this.facingDirection));
    if (this.selectedWings.KidClothingData.HasGlow)
    {
      this._wingsGlow.gameObject.SetActive(true);
      this.UpdateBodyPart(this._wingsGlow, this.selectedWingsGlow.GetDirectionalClip(this.facingDirection, true).Frames, index4, this.GetDirctionalOffset(this.wingsGlowOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.wingsGlowIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.wingsGlowIndex, this.facingDirection));
    }
    else
      this._wingsGlow.gameObject.SetActive(false);
    this.UpdateBodyPart(this._outfit, this.selectedOutfit.GetDirectionalClip(this.facingDirection).Frames, index5, this.GetDirctionalOffset(this.outfitOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.outfitIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.outfitIndex, this.facingDirection));
    this.UpdateBodyPart(this._head, this.selectedHead.GetDirectionalClip(this.facingDirection).Frames, index6, this.GetDirctionalOffset(this.headOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.headIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.headIndex, this.facingDirection));
    if (this.selectedHead.KidClothingData.HasGlow)
    {
      this._headGlow.gameObject.SetActive(true);
      this.UpdateBodyPart(this._headGlow, this.selectedHeadGlow.GetDirectionalClip(this.facingDirection, true).Frames, index6, this.GetDirctionalOffset(this.headGlowOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.headGlowIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.headGlowIndex, this.facingDirection));
    }
    else
      this._headGlow.gameObject.SetActive(false);
    this.UpdateBodyPart(this._tail, this.selectedTail.GetDirectionalClip(this.facingDirection).Frames, index7, this.GetDirctionalOffset(this.tailOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.tailIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.tailIndex, this.facingDirection));
    this.UpdateBodyPart(this._eyes, this.selectedEyes.GetDirectionalClip(this.facingDirection).Frames, index8, this.GetDirctionalOffset(this.eyeOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.eyeIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.eyeIndex, this.facingDirection));
    if (this.selectedEyes.KidClothingData.HasGlow)
    {
      this._eyesGlow.gameObject.SetActive(true);
      this.UpdateBodyPart(this._eyesGlow, this.selectedEyesGlow.GetDirectionalClip(this.facingDirection, true).Frames, index6, this.GetDirctionalOffset(this.eyesGlowOffset, this.facingDirection), (float) this.GetDirctionalIndex(this.eyesGlowIndex, this.facingDirection), (float) this.GetDirctionalIndex(this.eyesGlowIndex, this.facingDirection));
    }
    else
      this._eyesGlow.gameObject.SetActive(false);
  }

  private void UpdateBodyPart(
    MeshGenerator renderer,
    List<Sprite> sprites,
    int index,
    Vector2 offset,
    float sortingOrder,
    float northSortingOrder,
    bool useChestDirection = false)
  {
    if (index < 0 || sprites == null || index >= sprites.Count)
    {
      renderer.gameObject.SetActive(false);
    }
    else
    {
      renderer.gameObject.SetActive(true);
      renderer.sprite = sprites[Mathf.Clamp(index, 0, sprites.Count - 1)];
      renderer.transform.localPosition = new Vector3(offset.x, offset.y / 1.41421354f, (float) (-(double) offset.y / 1.4142135381698608)) * 0.0416666679f;
      float num = (float) (-(this.facingDirection == Direction.North ? (double) northSortingOrder : (double) sortingOrder) * 9.9999997473787516E-05);
      renderer.transform.localPosition += new Vector3(0.0f, num, num);
    }
  }

  private Vector2 GetDirctionalOffset(Vector2[] offsetType, Direction facingDirection)
  {
    switch (facingDirection)
    {
      case Direction.North:
        return offsetType[1];
      case Direction.South:
        return offsetType[0];
      case Direction.East:
        return offsetType[2];
      case Direction.West:
        return offsetType[3];
      default:
        return offsetType[0];
    }
  }

  private int GetDirctionalIndex(int[] indexType, Direction facingDirection)
  {
    switch (facingDirection)
    {
      case Direction.North:
        return indexType[1];
      case Direction.South:
        return indexType[0];
      case Direction.East:
        return indexType[2];
      case Direction.West:
        return indexType[3];
      default:
        return indexType[0];
    }
  }

  [Serializable]
  public struct KidDataAndColor(KidCloathingData kidClothingData, ClothingColor color)
  {
    public KidCloathingData KidClothingData = kidClothingData;
    public ClothingColor Color = color;

    public bool IsEmpty() => (UnityEngine.Object) this.KidClothingData == (UnityEngine.Object) null;

    public Wish.AnimationClip GetDirectionalClip(Direction direction, bool isGlow = false)
    {
      if (!(bool) (UnityEngine.Object) this.KidClothingData)
        return (Wish.AnimationClip) null;
      KidCloathingColorData cloathingColorData = isGlow ? this.KidClothingData.GlowData : this.KidClothingData.ColorData;
      if (cloathingColorData.CloathingColors == null)
        return cloathingColorData.CloathingColors[this.Color][1];
      List<Wish.AnimationClip> animationClipList;
      if (!cloathingColorData.CloathingColors.TryGetValue(this.Color, out animationClipList))
        return cloathingColorData.CloathingColors.Values.First<List<Wish.AnimationClip>>()[0];
      switch (direction)
      {
        case Direction.North:
          return animationClipList[1];
        case Direction.South:
          return animationClipList[0];
        case Direction.East:
          return animationClipList[2];
        case Direction.West:
          return animationClipList[3];
        default:
          return animationClipList[0];
      }
    }
  }
}
