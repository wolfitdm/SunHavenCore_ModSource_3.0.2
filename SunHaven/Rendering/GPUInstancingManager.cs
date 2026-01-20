// Decompiled with JetBrains decompiler
// Type: SunHaven.Rendering.GPUInstancingManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace SunHaven.Rendering;

public class GPUInstancingManager : MonoBehaviour
{
  public static GPUInstancingManager Instance;
  public bool renderingEnabled = true;
  [SerializeField]
  private bool loggingEnabled;
  private List<GPUInstancingManager.ItemType> itemTypes = new List<GPUInstancingManager.ItemType>();
  private Dictionary<Material, GPUInstancingManager.ItemType> itemTypeDictionary = new Dictionary<Material, GPUInstancingManager.ItemType>();
  private Dictionary<GameObject, GPUInstancingManager.ItemDetails> itemDictionary = new Dictionary<GameObject, GPUInstancingManager.ItemDetails>();
  private Dictionary<GameObject, GPUInstancingManager.ItemType> itemItemTypeDictionary = new Dictionary<GameObject, GPUInstancingManager.ItemType>();

  private void Awake()
  {
    if (!(bool) (Object) GPUInstancingManager.Instance)
      GPUInstancingManager.Instance = this;
    this.ResetItems();
  }

  private void Start()
  {
  }

  private void ResetItems()
  {
    this.itemTypes.Clear();
    this.itemTypeDictionary.Clear();
    this.itemDictionary.Clear();
  }

  private bool ItemTypeExists(Material material)
  {
    bool flag = false;
    if (this.itemTypeDictionary.TryGetValue(material, out GPUInstancingManager.ItemType _))
      flag = true;
    return flag;
  }

  private bool ItemExists(GameObject gameObjectItem)
  {
    bool flag = false;
    if (this.itemDictionary.TryGetValue(gameObjectItem, out GPUInstancingManager.ItemDetails _))
      flag = true;
    return flag;
  }

  private void Update()
  {
    if (this.renderingEnabled)
      this.DrawItems();
    if (!this.loggingEnabled)
      return;
    this.LogDetails();
  }

  private void DrawItems()
  {
    foreach (GPUInstancingManager.ItemType itemType in this.itemTypes)
      itemType.stationaryInstancer.BeginFrame(itemType.items.Count, itemType.changedSinceLastRender);
    foreach (GPUInstancingManager.ItemType itemType in this.itemTypes)
    {
      if (itemType.changedSinceLastRender)
      {
        foreach (GPUInstancingManager.ItemDetails itemDetails in itemType.items)
        {
          if (itemDetails.visible)
            itemType.stationaryInstancer.DrawItem(itemDetails.worldPosition, itemDetails.rotation, itemDetails.scale);
        }
      }
    }
    foreach (GPUInstancingManager.ItemType itemType1 in this.itemTypes)
    {
      itemType1.stationaryInstancer.EndFrame(itemType1.changedSinceLastRender);
      GPUInstancingManager.ItemType itemType2;
      if (itemType1.changedSinceLastRender && this.itemTypeDictionary.TryGetValue(itemType1.material, out itemType2))
        itemType2.changedSinceLastRender = false;
    }
  }

  private void LogDetails()
  {
    Debug.Log((object) ("itemTypes.Count=" + this.itemTypes.Count.ToString()));
    foreach (GPUInstancingManager.ItemType itemType in this.itemTypes)
      Debug.Log((object) $"{itemType.name} Count={itemType.items.Count.ToString()}");
  }

  public void AddItem(
    GameObject newGameObject,
    Mesh mesh,
    Material material,
    Transform childGraphicsTransform,
    Vector3 localScale,
    LayerMask layer)
  {
    if (this.ItemExists(newGameObject))
      return;
    GPUInstancingManager.ItemType itemType;
    if (!this.itemTypeDictionary.TryGetValue(material, out itemType))
    {
      ShadowCastingMode selectedShadowCastingMode = ShadowCastingMode.On;
      bool selectedReceiveShadows = true;
      itemType = new GPUInstancingManager.ItemType()
      {
        mesh = mesh,
        material = material,
        stationaryInstancer = new StationaryInstancer(mesh, material, 0, (int) layer, selectedShadowCastingMode, selectedReceiveShadows),
        items = new List<GPUInstancingManager.ItemDetails>()
      };
      itemType.mesh = mesh;
      itemType.name = newGameObject.name;
      this.itemTypes.Add(itemType);
      this.itemTypeDictionary.Add(material, itemType);
    }
    GPUInstancingManager.ItemDetails itemDetails = new GPUInstancingManager.ItemDetails()
    {
      gameObjectInScene = newGameObject,
      worldPosition = childGraphicsTransform.position
    };
    itemDetails.rotation = itemDetails.gameObjectInScene.transform.rotation;
    itemDetails.scale = localScale;
    itemDetails.visible = true;
    itemType.items.Add(itemDetails);
    this.itemDictionary.Add(itemDetails.gameObjectInScene, itemDetails);
    this.itemItemTypeDictionary.Add(itemDetails.gameObjectInScene, itemType);
    itemType.changedSinceLastRender = true;
  }

  private bool HaveAnyItemTypesChangedSinceLastRender()
  {
    bool flag = false;
    foreach (GPUInstancingManager.ItemType itemType in this.itemTypes)
      ;
    return flag;
  }

  public void RemoveItem(GameObject existingGameObject)
  {
    GPUInstancingManager.ItemType itemType;
    if (this.itemItemTypeDictionary.TryGetValue(existingGameObject, out itemType))
    {
      for (int index = 0; index < itemType.items.Count; ++index)
      {
        if ((Object) itemType.items[index].gameObjectInScene == (Object) existingGameObject)
        {
          itemType.items.RemoveAt(index);
          break;
        }
      }
      this.itemDictionary.Remove(existingGameObject);
      this.itemItemTypeDictionary.Remove(existingGameObject);
    }
    itemType.changedSinceLastRender = true;
  }

  public void DisableInstancedRender(GameObject existingGameObject)
  {
    GPUInstancingManager.ItemDetails itemDetails;
    if (!this.itemDictionary.TryGetValue(existingGameObject, out itemDetails))
      return;
    itemDetails.visible = false;
  }

  public void EnableInstancedRender(GameObject existingGameObject)
  {
    GPUInstancingManager.ItemDetails itemDetails;
    if (!((Object) existingGameObject != (Object) null) || !this.itemDictionary.TryGetValue(existingGameObject, out itemDetails))
      return;
    itemDetails.visible = true;
  }

  private void OnDestroy()
  {
    foreach (GPUInstancingManager.ItemType itemType in this.itemTypes)
      itemType.stationaryInstancer.ReleaseResources();
  }

  public class ItemDetails
  {
    public GameObject gameObjectInScene;
    public Vector3 worldPosition;
    public Vector3 scale;
    public Quaternion rotation;
    public bool visible;
  }

  public class ItemType
  {
    public Mesh mesh;
    public Material material;
    public StationaryInstancer stationaryInstancer;
    public List<GPUInstancingManager.ItemDetails> items;
    public bool changedSinceLastRender;
    public string name;
  }
}
