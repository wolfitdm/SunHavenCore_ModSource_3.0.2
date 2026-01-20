// Decompiled with JetBrains decompiler
// Type: Unit
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;

#nullable disable
public class Unit : MonoBehaviour
{
  public Transform target;
  public float speed = 20f;
  private Vector2[] path;
  private int targetIndex;

  private void Start() => this.StartCoroutine(this.RefreshPath());

  private IEnumerator RefreshPath()
  {
    Unit unit = this;
    Vector2 targetPositionOld = (Vector2) unit.target.position + Vector2.up;
    while (true)
    {
      if (targetPositionOld != (Vector2) unit.target.position)
      {
        targetPositionOld = (Vector2) unit.target.position;
        unit.path = Pathfinding.RequestPath((Vector2) unit.transform.position, (Vector2) unit.target.position);
        unit.StopCoroutine("FollowPath");
        unit.StartCoroutine("FollowPath");
      }
      yield return (object) new WaitForSeconds(0.25f);
    }
  }

  private IEnumerator FollowPath()
  {
    Unit unit = this;
    if (unit.path.Length != 0)
    {
      unit.targetIndex = 0;
      Vector2 currentWaypoint = unit.path[0];
      while (true)
      {
        if ((Vector2) unit.transform.position == currentWaypoint)
        {
          ++unit.targetIndex;
          if (unit.targetIndex < unit.path.Length)
            currentWaypoint = unit.path[unit.targetIndex];
          else
            break;
        }
        unit.transform.position = (Vector3) Vector2.MoveTowards((Vector2) unit.transform.position, currentWaypoint, unit.speed * Time.deltaTime);
        yield return (object) null;
      }
    }
  }

  public void OnDrawGizmos()
  {
    if (this.path == null)
      return;
    for (int targetIndex = this.targetIndex; targetIndex < this.path.Length; ++targetIndex)
    {
      Gizmos.color = Color.black;
      if (targetIndex == this.targetIndex)
        Gizmos.DrawLine(this.transform.position, (Vector3) this.path[targetIndex]);
      else
        Gizmos.DrawLine((Vector3) this.path[targetIndex - 1], (Vector3) this.path[targetIndex]);
    }
  }
}
