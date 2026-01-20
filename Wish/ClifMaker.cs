// Decompiled with JetBrains decompiler
// Type: Wish.ClifMaker
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class ClifMaker : MonoBehaviour
{
  public List<int> zValues;
  public int height;
  public bool setEditting = true;
  private MeshGenerator _meshGenerator;
  public int pixelWidth;

  public void SetMesh()
  {
    this._meshGenerator = this.GetComponent<MeshGenerator>();
    if (this.pixelWidth == 0 || this.zValues == null || this.zValues.Count <= 0)
      return;
    this._meshGenerator.SetDefault();
    Square square1 = this._meshGenerator.Squares[0];
    this._meshGenerator.Squares.Clear();
    int num = Mathf.RoundToInt(square1.TopRight.x - square1.TopLeft.x);
    for (int index = 0; index < num; index += this.pixelWidth)
    {
      Square square2 = new Square()
      {
        TopLeft = new Vector3(square1.TopLeft.x + (float) index, (float) (this.height - this.zValues[index / this.pixelWidth]), (float) this.height),
        TopRight = new Vector3(square1.TopLeft.x + (float) index + (float) this.pixelWidth, (float) (this.height - this.zValues[index / this.pixelWidth + 1]), (float) this.height),
        BotLeft = new Vector3(square1.BotLeft.x + (float) index, 0.0f, (float) this.zValues[index / this.pixelWidth]),
        BotRight = new Vector3(square1.BotLeft.x + (float) index + (float) this.pixelWidth, 0.0f, (float) this.zValues[index / this.pixelWidth + 1])
      };
      square2.GenerateRandomColor();
      this._meshGenerator.Squares.Add(square2);
    }
    if ((double) this.height < (double) square1.TopLeft.y)
      this._meshGenerator.Flatten(this.setEditting);
    this._meshGenerator.GenerateMesh();
  }

  public void MakeList()
  {
    this._meshGenerator = this.GetComponent<MeshGenerator>();
    this._meshGenerator.SetDefault();
    Square square = this._meshGenerator.Squares[0];
    int num = Mathf.RoundToInt(square.TopRight.x - square.TopLeft.x);
    this.zValues = new List<int>();
    for (int index = 0; index < num / this.pixelWidth + 2; ++index)
      this.zValues.Add(0);
  }
}
