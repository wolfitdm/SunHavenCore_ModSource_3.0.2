// Decompiled with JetBrains decompiler
// Type: Wish.Placeable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(10000)]
public class Placeable : UseItem
{
  [SerializeField]
  private bool useAbleByPlayer = true;
  [SerializeField]
  private bool requireFarmMap;
  [SerializeField]
  private bool require2playerfarmMap;
  [SerializeField]
  private bool requireNelVariFarmMap;
  [SerializeField]
  private bool requireWithergatefarmMap;
  [SerializeField]
  private bool requireHouseMap;
  [SerializeField]
  public Decoration _decoration;
  [SerializeField]
  public Sprite _previewSprite;
  [SerializeField]
  public Sprite _secondaryPreviewSprite;
  [SerializeField]
  public ItemData _itemData;
  [SerializeField]
  public bool _canDestroyDecorations;
  [SerializeField]
  public float range = 4f;
  [SerializeField]
  public bool snapToTile;
  [SerializeField]
  public bool snapToX;
  [SerializeField]
  public bool snapToY;
  [SerializeField]
  public Vector2 previewOffset = Vector2.zero;
  [SerializeField]
  public bool confirmPlacement;
  [SerializeField]
  public string decorationName;
  [SerializeField]
  public int decorationMax;
  private SpriteRenderer _decorationPreview;
  private SpriteRenderer _secondaryPreview;
  private Vector2Int roundedMousePos;
  protected float width;
  protected bool confirmPlacing;
  protected bool canBePlaced;
  protected byte variation;
  private Dictionary<Decoration, GameObject> decors = new Dictionary<Decoration, GameObject>();
  private bool destroying;
  protected float placeTimer;
  private GameObject myDecorationGrid;

  public Decoration Decoration => this._decoration;

  protected virtual Sprite PreviewSprite => this._previewSprite;

  protected virtual bool Rotateable => false;

  protected virtual void Start()
  {
    if (!this.useAbleByPlayer)
      return;
    Player.Instance?.controllerOffset.SetOffsetFromDirection();
  }

  protected virtual void LateUpdate()
  {
    if (!this.player.IsOwner || !this.useAbleByPlayer || !(bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance || this.confirmPlacing || !(bool) (UnityEngine.Object) this.PreviewSprite)
      return;
    if (!(bool) (UnityEngine.Object) this._decorationPreview)
      this.MakeDecorationPreview((byte) 0);
    this.player.controllerOffset.PlacementMode = true;
    this.width = (float) ((double) this._decoration.VariationSize((int) this.variation).x / 6.0 / 2.0);
    bool flag = this._decoration.placeableOnWalls || this._decoration.placeableInWater;
    Vector2 vector2_1 = Wish.Utilities.MousePositionFloat((float) (1.5 * (flag ? 2.0 : 1.0))) * 6f;
    float num1 = flag ? this.range * 2f : this.range;
    if (MouseVisualManager.UsingController)
    {
      Vector2 vector2_2 = (Vector2) (this.player.OffsetPosition + (Vector3) this.player.controllerOffset.Offset * 2f * num1);
      vector2_2.y /= 1.41421354f;
      vector2_1 = vector2_2 * 6f;
    }
    vector2_1.x = Mathf.Clamp(vector2_1.x, (float) (((double) this.player.ExactPosition.x - (double) num1) * 6.0), (float) (((double) this.player.ExactPosition.x + (double) num1) * 6.0));
    vector2_1.y = Mathf.Clamp(vector2_1.y, (float) (((double) this.player.ExactPosition.y - (double) num1) * 6.0), (float) (((double) this.player.ExactPosition.y + (double) num1) * 6.0));
    this.roundedMousePos = new Vector2Int((int) ((double) vector2_1.x - (double) this.width * 6.0), (int) vector2_1.y);
    if (this.snapToTile || this.snapToX)
      this.roundedMousePos.x = (int) (((double) this.roundedMousePos.x + 3.0) / 6.0) * 6;
    if (this.snapToTile || this.snapToY)
      this.roundedMousePos.y = this.roundedMousePos.y / 6 * 6;
    this._decorationPreview.transform.position = new Vector3((float) this.roundedMousePos.x / 6f + this.previewOffset.x, (float) ((double) this.roundedMousePos.y / 6.0 * 1.4142135381698608 - 6.0) + this.previewOffset.y, -6f);
    Vector3Int position = new Vector3Int(this.roundedMousePos.x, this.roundedMousePos.y, 0);
    this.canBePlaced = false;
    double num2 = (double) SingletonBehaviour<GameManager>.Instance.InvalidDecorationPlacement(ref position, this._decoration, this._decoration.VariationSize((int) this.variation), this._decoration.PlacementSize, false, this._canDestroyDecorations, ref this.canBePlaced);
    if (this.InvalidPlaceable())
      this.canBePlaced = false;
    this._decorationPreview.color = !this.canBePlaced ? new Color(1f, 0.33f, 0.33f, 0.67f) : new Color(1f, 1f, 1f, 0.67f);
    if ((bool) (UnityEngine.Object) this._secondaryPreview)
      this._secondaryPreview.color = this._decorationPreview.color;
    this.placeTimer -= Time.deltaTime;
  }

  protected bool InvalidPlaceable()
  {
    if (!this.useAbleByPlayer || this.require2playerfarmMap && !ScenePortalManager.ActiveSceneName.Equals("2playerfarm") || this.requireNelVariFarmMap && !ScenePortalManager.ActiveSceneName.Equals("NelvariFarm") || this.requireFarmMap && (!SceneSettingsManager.Instance.sceneDictionary.ContainsKey((int) ScenePortalManager.ActiveSceneIndex) || SceneSettingsManager.Instance.sceneDictionary[(int) ScenePortalManager.ActiveSceneIndex].mapType != MapType.Farm))
      return true;
    if (!this.requireHouseMap)
      return false;
    return !SceneSettingsManager.Instance.sceneDictionary.ContainsKey((int) ScenePortalManager.ActiveSceneIndex) || SceneSettingsManager.Instance.sceneDictionary[(int) ScenePortalManager.ActiveSceneIndex].mapType != MapType.House;
  }

  protected virtual void OnDisable()
  {
    if ((bool) (UnityEngine.Object) this._decorationPreview)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this._decorationPreview.gameObject);
    if (!this.player.IsOwner)
      return;
    Player.Instance.RemovePauseObject("placeable");
    Player.Instance.controllerOffset.PlacementMode = false;
    Player.Instance.controllerOffset.ResetOffset();
    foreach (KeyValuePair<Decoration, GameObject> decor in this.decors)
    {
      if ((UnityEngine.Object) decor.Value != (UnityEngine.Object) null)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) decor.Value);
    }
    this.destroying = true;
  }

  public override void Use1()
  {
    if ((double) this.placeTimer > 0.0 || this.InvalidPlaceable() || !this.canBePlaced)
      return;
    if (this.confirmPlacement && !this.confirmPlacing)
    {
      this.confirmPlacing = true;
      Player.Instance.AddPauseObject("placeable");
      DialogueController.Instance.SetDefaultBox();
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.House_Warning_01
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Confrim),
            action = (UnityAction) (() => this.PlaceDecoration())
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.No_),
            action = (UnityAction) null
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() =>
      {
        Player.Instance.RemovePauseObject("placeable");
        this.confirmPlacing = false;
      });
      instance.PushDialogue(dialogue, onComplete, ignoreDialogueOnGoing: true);
    }
    else if (!this.decorationName.IsNullOrWhitespace() && this.decorationMax > 0)
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this.decorationName + "sPlaced") < this.decorationMax)
      {
        this.PlaceDecoration();
      }
      else
      {
        string dialogue = ScriptLocalization.Building_Warning_01.Replace("1111", this.decorationMax.ToString()).Replace("2222", this.decorationName);
        Player.Instance.PausePlayerWithDialogue(this.decorationName, dialogue);
      }
    }
    else
      this.PlaceDecoration();
  }

  protected virtual void PlaceDecoration()
  {
    byte[] meta = new byte[0];
    Vector3Int vector3Int = new Vector3Int(this.roundedMousePos.x, this.roundedMousePos.y, 0);
    this.ModifyMeta(ref meta, vector3Int);
    SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(vector3Int, this._itemData.id, meta, true, true, canDestroyDecorations: this._canDestroyDecorations, variation: this.variation, onDecorationPlaced: (Action<Decoration>) (newDecoration =>
    {
      if ((bool) (UnityEngine.Object) newDecoration)
      {
        AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.placeDecorationSound, newDecoration.Center, 0.5f);
        Player.Instance.Inventory.RemoveItem(this._itemData.id, 1);
        newDecoration.OnPlaced();
        this.placeTimer = 0.125f;
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Decoration") && this._itemData.id != 10502)
          SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_PlacingDecorations_Title, ScriptLocalization.Tooltips_PlacingDecorations_Text, new List<(Transform, Vector3, Direction)>(), 28, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Decoration", true)));
      }
      if (!this.decorationName.IsNullOrWhitespace())
        SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld(this.decorationName + "sPlaced", SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this.decorationName + "sPlaced") + 1);
      if (this.destroying)
        return;
      this.MakeDecorationGrid();
    }));
  }

  private void MakeDecorationGrid()
  {
    foreach (KeyValuePair<Decoration, GameObject> decor in this.decors)
    {
      if ((UnityEngine.Object) decor.Value != (UnityEngine.Object) null)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) decor.Value);
    }
    this.decors.Clear();
    if ((UnityEngine.Object) this.myDecorationGrid != (UnityEngine.Object) null)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.myDecorationGrid);
    this.myDecorationGrid = this.MakeDecorationGrid(this._decoration, this._decorationPreview.transform.position - new Vector3(this.previewOffset.x, this.previewOffset.y), 0.35f);
    this.myDecorationGrid.transform.SetParent(this._decorationPreview.transform);
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
    {
      if (!this.decors.ContainsKey(keyValuePair.Value) && !((UnityEngine.Object) keyValuePair.Value == (UnityEngine.Object) null))
        this.decors.Add(keyValuePair.Value, this.MakeDecorationGrid(keyValuePair.Value, new Vector3((float) keyValuePair.Value.Position.x / 6f, (float) ((double) keyValuePair.Value.Position.y / 6.0 * 1.4142135381698608) + keyValuePair.Value.transform.position.z, keyValuePair.Value.transform.position.z)));
    }
  }

  public void PlaceDecor() => this.PlaceDecoration();

  protected virtual void ModifyMeta(ref byte[] meta, Vector3Int placeSpot)
  {
  }

  protected void MakeDecorationPreview(byte variation)
  {
    if ((bool) (UnityEngine.Object) this._decorationPreview)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this._decorationPreview.gameObject);
    this.variation = variation;
    this._decorationPreview = new GameObject("Decoration Preview").AddComponent<SpriteRenderer>();
    this._decorationPreview.sprite = this.PreviewSprite;
    this._decorationPreview.transform.localScale = new Vector3(1f, 1f, 1f);
    this._decorationPreview.transform.eulerAngles = new Vector3(-45f, 0.0f, 0.0f);
    this._decorationPreview.transform.SetParent(this.transform);
    if ((bool) (UnityEngine.Object) this._secondaryPreviewSprite)
    {
      this._secondaryPreview = new GameObject("Secondary Decoration Preview").AddComponent<SpriteRenderer>();
      this._secondaryPreview.sprite = this._secondaryPreviewSprite;
      this._secondaryPreview.sortingOrder = -1;
      this._secondaryPreview.transform.SetParent(this._decorationPreview.transform);
      this._secondaryPreview.transform.localPosition = new Vector3(-this.previewOffset.x, -this.previewOffset.y, 0.0f);
      this._secondaryPreview.transform.localEulerAngles = Vector3.zero;
    }
    this._decoration.variation = variation;
    if (this.Rotateable)
      UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.RotateCanvas, this._decorationPreview.transform).transform.localPosition = new Vector3((float) ((double) this._decoration.size.x / 6.0 / 2.0), (float) ((double) this._decoration.size.y / 6.0 + 1.5), -10f);
    KeybindCanvas keybindCanvas = UnityEngine.Object.Instantiate<KeybindCanvas>(SingletonBehaviour<Prefabs>.Instance.KeybindCanvas, this._decorationPreview.transform);
    keybindCanvas.transform.localPosition = new Vector3(0.0f, -0.5f, 0.0f);
    keybindCanvas.action = "Swing";
    keybindCanvas.SetKeybindText();
    Transform child = keybindCanvas.transform.GetChild(0).GetChild(0).GetChild(0);
    Transform transform1 = UnityEngine.Object.Instantiate<Transform>(child, child.parent);
    transform1.transform.localPosition = new Vector3((float) ((double) this._decoration.size.x / 12.0 / 2.0), -0.2f, 0.0f);
    transform1.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
    UIKeybindHelp uiKeybindHelp1 = transform1.gameObject.AddComponent<UIKeybindHelp>();
    uiKeybindHelp1.keybindText = transform1.GetComponent<TextMeshProUGUI>();
    uiKeybindHelp1.switchText = "";
    uiKeybindHelp1.xboxText = "";
    uiKeybindHelp1.SetKeybindText();
    Transform transform2 = UnityEngine.Object.Instantiate<Transform>(child, child.parent);
    transform2.transform.localPosition = new Vector3((float) ((double) this._decoration.size.x / 12.0 / 2.0), (float) ((double) this._decoration.size.y / 12.0 + 0.20000000298023224), 0.0f);
    transform2.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
    UIKeybindHelp uiKeybindHelp2 = transform2.gameObject.AddComponent<UIKeybindHelp>();
    uiKeybindHelp2.keybindText = transform2.GetComponent<TextMeshProUGUI>();
    uiKeybindHelp2.switchText = "";
    uiKeybindHelp2.xboxText = "";
    uiKeybindHelp2.SetKeybindText();
    Transform transform3 = UnityEngine.Object.Instantiate<Transform>(child, child.parent);
    transform3.transform.localPosition = new Vector3(-0.2f, (float) ((double) this._decoration.size.y / 12.0 / 2.0), 0.0f);
    transform3.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
    UIKeybindHelp uiKeybindHelp3 = transform3.gameObject.AddComponent<UIKeybindHelp>();
    uiKeybindHelp3.keybindText = transform3.GetComponent<TextMeshProUGUI>();
    uiKeybindHelp3.switchText = "";
    uiKeybindHelp3.xboxText = "";
    uiKeybindHelp3.SetKeybindText();
    Transform transform4 = UnityEngine.Object.Instantiate<Transform>(child, child.parent);
    transform4.transform.localPosition = new Vector3((float) ((double) this._decoration.size.x / 12.0 + 0.20000000298023224), (float) ((double) this._decoration.size.y / 12.0 / 2.0), 0.0f);
    transform4.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
    UIKeybindHelp uiKeybindHelp4 = transform4.gameObject.AddComponent<UIKeybindHelp>();
    uiKeybindHelp4.keybindText = transform4.GetComponent<TextMeshProUGUI>();
    uiKeybindHelp4.switchText = "";
    uiKeybindHelp4.xboxText = "";
    uiKeybindHelp4.SetKeybindText();
    this.MakeDecorationGrid();
  }

  private GameObject MakeDecorationGrid(Decoration decoration, Vector3 position, float alpha = 0.25f)
  {
    GameObject gameObject = new GameObject();
    SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
    --spriteRenderer.sortingOrder;
    spriteRenderer.sprite = SingletonBehaviour<Prefabs>.Instance.decorationGrid;
    spriteRenderer.drawMode = SpriteDrawMode.Tiled;
    gameObject.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
    gameObject.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
    gameObject.transform.position = new Vector3(position.x + (float) (0.5 * (double) decoration.Size.x / 6.0), (float) ((double) position.y + 0.5 * (double) decoration.Size.y / 6.0 * 1.4142135381698608 - 0.014999999664723873), position.z - 0.015f);
    spriteRenderer.size = decoration.Size.ToVector2() / 6f;
    spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
    return gameObject;
  }
}
