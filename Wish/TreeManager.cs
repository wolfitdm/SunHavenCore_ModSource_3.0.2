// Decompiled with JetBrains decompiler
// Type: Wish.TreeManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using UnityEngine;

#nullable disable
namespace Wish;

public class TreeManager : SerializedMonoBehaviour, IInitializeOnSceneLoad
{
  private static TreeManager _instance;
  public Tree oakTree;
  public RectInt treeSpawnArea;
  public float treeChancePerTile = 0.08f;
  public bool spawnTreesOnAwake;
  private int numTrees;

  public static TreeManager Instance
  {
    get
    {
      if ((Object) TreeManager._instance == (Object) null)
        TreeManager._instance = Object.FindObjectOfType<TreeManager>();
      return TreeManager._instance;
    }
  }

  public void SpawnTrees()
  {
    for (int xMin = this.treeSpawnArea.xMin; xMin < this.treeSpawnArea.xMax; ++xMin)
    {
      for (int yMin = this.treeSpawnArea.yMin; yMin < this.treeSpawnArea.yMax; ++yMin)
      {
        if ((double) Random.value < (double) this.treeChancePerTile && !SingletonBehaviour<GameManager>.Instance.HasObject(new Vector3Int(xMin - 1, yMin - 1, 0), new Vector2Int(3, 3)))
        {
          Object.Instantiate<Tree>(this.oakTree, new Vector3((float) xMin, (float) yMin * 1.41421354f, 0.0f), Quaternion.identity).GetComponent<Tree>();
          ++this.numTrees;
        }
      }
    }
  }

  public void Initialize()
  {
  }

  public int Order => 10;
}
