// Decompiled with JetBrains decompiler
// Type: SunHaven.Rendering.StationaryInstancer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace SunHaven.Rendering;

public class StationaryInstancer
{
  private Material itemMaterial;
  private Mesh itemMesh;
  private int layer;
  private int submeshIndex;
  private ShadowCastingMode shadowCastingMode;
  private bool receiveShadows;
  private Camera renderCamera;
  private Matrix4x4[] MatrixArray;
  private int matrixSize = 100;
  private const int matrixSizePadding = 20;
  private bool renderEnabled = true;
  private int meshCount;
  private bool atLeastOneUnit;
  private uint[] args = new uint[5];
  private ComputeBuffer matrixBuffer;
  private ComputeBuffer argsBuffer;
  private int argsOffset;
  private const int bytesPerMatrix = 64 /*0x40*/;
  private Bounds bounds;
  private MaterialPropertyBlock materialPropertyBlock;

  public StationaryInstancer(
    Mesh selectedMesh,
    Material selectedMaterial,
    int selectedSubmeshIndex,
    int selectedLayer,
    ShadowCastingMode selectedShadowCastingMode,
    bool selectedReceiveShadows)
  {
    this.itemMesh = selectedMesh;
    this.itemMaterial = selectedMaterial;
    this.submeshIndex = selectedSubmeshIndex;
    this.layer = selectedLayer;
    this.shadowCastingMode = selectedShadowCastingMode;
    this.receiveShadows = selectedReceiveShadows;
    this.renderCamera = (Camera) null;
    this.InitializeMatrixArray();
    this.InitializeArgsBuffer();
    this.InitializeMatrixBuffer();
    this.InitializeBounds();
    if (!Application.isBatchMode)
      return;
    this.renderEnabled = false;
  }

  private void InitializeMatrixArray()
  {
    this.MatrixArray = new Matrix4x4[this.matrixSize];
    for (int index = 0; index < this.matrixSize; ++index)
    {
      this.MatrixArray[index] = new Matrix4x4();
      this.MatrixArray[index].SetTRS(Vector3.zero, Quaternion.identity, Vector3.one);
    }
  }

  private void InitializeArgsBuffer()
  {
    this.argsBuffer = new ComputeBuffer(5, 4, ComputeBufferType.DrawIndirect);
    this.args[0] = (UnityEngine.Object) this.itemMesh != (UnityEngine.Object) null ? this.itemMesh.GetIndexCount(0) : 0U;
    this.args[1] = (uint) this.meshCount;
    this.argsBuffer.SetData((Array) this.args);
  }

  private void UpdateArgsBuffer()
  {
    this.args[0] = (UnityEngine.Object) this.itemMesh != (UnityEngine.Object) null ? this.itemMesh.GetIndexCount(0) : 0U;
    this.args[1] = (uint) this.meshCount;
    this.argsBuffer.SetData((Array) this.args);
  }

  private void InitializeMatrixBuffer()
  {
    this.matrixBuffer = new ComputeBuffer(this.matrixSize, 64 /*0x40*/);
    this.matrixBuffer.SetData((Array) this.MatrixArray);
    this.itemMaterial.SetBuffer("_InstancedItemProperties", this.matrixBuffer);
  }

  private void UpdateMatrixBuffer()
  {
    this.matrixBuffer.SetData((Array) this.MatrixArray);
    this.itemMaterial.SetBuffer("_InstancedItemProperties", this.matrixBuffer);
  }

  private void InitializeBounds()
  {
    this.bounds = new Bounds(Vector3.zero, Vector3.one * (10000f + 1f));
  }

  public void BeginFrame(int maxToRender, bool anythingChanged)
  {
    if (maxToRender > this.matrixSize)
    {
      this.matrixBuffer.Release();
      this.matrixSize = maxToRender + 20;
      this.InitializeMatrixArray();
      this.InitializeMatrixBuffer();
    }
    if (!anythingChanged)
      return;
    this.meshCount = 0;
    this.atLeastOneUnit = false;
  }

  public void DrawItem(Vector3 position, Quaternion rotation, Vector3 scale)
  {
    this.MatrixArray[this.meshCount].SetTRS(position, rotation, scale);
    ++this.meshCount;
    this.atLeastOneUnit = true;
  }

  public void EndFrame(bool anythingChanged)
  {
    if (!this.atLeastOneUnit || !this.renderEnabled)
      return;
    if (anythingChanged)
    {
      this.UpdateMatrixBuffer();
      this.UpdateArgsBuffer();
    }
    Graphics.DrawMeshInstancedIndirect(this.itemMesh, this.submeshIndex, this.itemMaterial, this.bounds, this.argsBuffer, this.argsOffset, this.materialPropertyBlock, this.shadowCastingMode, this.receiveShadows, this.layer);
  }

  public void ReleaseResources()
  {
    if (this.matrixBuffer != null)
    {
      this.matrixBuffer.Release();
      this.matrixBuffer = (ComputeBuffer) null;
    }
    if (this.argsBuffer == null)
      return;
    this.argsBuffer.Release();
    this.argsBuffer = (ComputeBuffer) null;
  }
}
