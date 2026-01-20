// Decompiled with JetBrains decompiler
// Type: SetInteractiveShaderEffects
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using Wish;

#nullable disable
public class SetInteractiveShaderEffects : MonoBehaviour
{
  [SerializeField]
  private RenderTexture rt;
  [SerializeField]
  private Transform target;
  private Camera cam;

  private void Awake()
  {
    this.cam = this.GetComponent<Camera>();
    Shader.SetGlobalTexture("_GlobalEffectRT", (Texture) this.rt);
    Shader.SetGlobalFloat("_OrthographicCamSize", this.cam.orthographicSize);
  }

  private void Update()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    if ((Object) this.target == (Object) null)
      this.target = Player.Instance.Camera.transform;
    this.transform.position = new Vector3(this.target.transform.position.x, this.target.transform.position.y + 1f, this.target.transform.position.z);
    Shader.SetGlobalVector("_Position", (Vector4) (this.transform.position + new Vector3(0.0f, 50f, 51f)));
    this.cam.orthographicSize = Player.Instance.Camera.orthographicSize;
    Shader.SetGlobalFloat("_OrthographicCamSize", this.cam.orthographicSize);
  }
}
