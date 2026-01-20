// Decompiled with JetBrains decompiler
// Type: SunHaven.Rendering.RegisterWithGPUInstancingManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace SunHaven.Rendering;

public class RegisterWithGPUInstancingManager : MonoBehaviour
{
  [SerializeField]
  private Mesh mesh;
  [SerializeField]
  private Material material;
  [SerializeField]
  private Transform childGraphicsTransform;

  private void Awake()
  {
    if ((Object) this.mesh == (Object) null)
    {
      Debug.LogWarning((object) ("For best performance, please manually reference Mesh for " + this.gameObject.name));
      this.mesh = this.transform.GetComponentInChildren<MeshFilter>(true).mesh;
    }
    if ((Object) this.material == (Object) null)
    {
      Debug.LogWarning((object) ("For best performance, please manually reference Material for " + this.gameObject.name));
      this.material = this.transform.GetComponentInChildren<MeshRenderer>(true).material;
    }
    if (!this.material.enableInstancing)
    {
      Debug.LogWarning((object) ("Please manually Enable GPU Instancing for Material on " + this.gameObject.name));
      this.material.enableInstancing = true;
    }
    if ((Object) this.childGraphicsTransform == (Object) null)
    {
      Debug.LogWarning((object) ("Please manually reference Child Graphics Transform for " + this.gameObject.name));
    }
    else
    {
      if (!this.childGraphicsTransform.gameObject.activeInHierarchy)
        return;
      this.childGraphicsTransform.gameObject.SetActive(false);
    }
  }

  private void Start()
  {
    Vector3 localScale = new Vector3(1f, 1f, 1f);
    if ((Object) this.childGraphicsTransform != (Object) null)
    {
      localScale.x = this.gameObject.transform.localScale.x * this.childGraphicsTransform.localScale.x;
      localScale.y = this.gameObject.transform.localScale.y * this.childGraphicsTransform.localScale.y;
      localScale.z = this.gameObject.transform.localScale.z * this.childGraphicsTransform.localScale.z;
      if (!((Object) GPUInstancingManager.Instance != (Object) null))
        return;
      GPUInstancingManager.Instance.AddItem(this.gameObject, this.mesh, this.material, this.childGraphicsTransform, localScale, (LayerMask) this.childGraphicsTransform.gameObject.layer);
    }
    else
    {
      if (!((Object) GPUInstancingManager.Instance != (Object) null))
        return;
      GPUInstancingManager.Instance.AddItem(this.gameObject, this.mesh, this.material, this.gameObject.transform, this.gameObject.transform.localScale, (LayerMask) this.childGraphicsTransform.gameObject.layer);
    }
  }

  private void OnDestroy()
  {
    if (!((Object) GPUInstancingManager.Instance != (Object) null))
      return;
    GPUInstancingManager.Instance.RemoveItem(this.gameObject);
  }

  private void OnEnable()
  {
    if (!((Object) GPUInstancingManager.Instance != (Object) null))
      return;
    GPUInstancingManager.Instance.EnableInstancedRender(this.gameObject);
  }

  private void OnDisable()
  {
    if (!((Object) GPUInstancingManager.Instance != (Object) null))
      return;
    GPUInstancingManager.Instance.DisableInstancedRender(this.gameObject);
  }

  private void Reset()
  {
    Debug.Log((object) $"Adding RegisterWithGPUInstancingManager component to prefab {this.gameObject.name} and setting initial values.");
    this.childGraphicsTransform = this.gameObject.transform.Find("Graphics");
    this.childGraphicsTransform.gameObject.SetActive(false);
    this.mesh = this.transform.GetComponentInChildren<MeshFilter>(true).sharedMesh;
    this.material = this.transform.GetComponentInChildren<MeshRenderer>(true).sharedMaterial;
    if (this.material.enableInstancing)
      return;
    this.material.enableInstancing = true;
  }
}
