// Decompiled with JetBrains decompiler
// Type: Wish.EntityMovement
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class EntityMovement : MonoBehaviour
{
  [SerializeField]
  private float _jumpPower = 10f;
  [SerializeField]
  private float _jumpDuration = 1.25f;
  private float _jumpMultiplier = 1f;
  private float _currentHeight;
  private float _currentJumpPower;
  private bool _jumping;
  private float _currentGroundLevel;
  public UnityAction OnLand;

  public float JumpHeight => this._currentHeight;

  public float JumpVelocity => this._currentJumpPower;

  public float JumpDurationMultiplier { get; set; } = 1f;

  private void LateUpdate()
  {
    if (!this._jumping)
      return;
    this._currentHeight += this._currentJumpPower * Time.deltaTime;
    this._currentJumpPower -= (float) ((double) Time.deltaTime / (double) this._jumpDuration * 60.0 / (double) Mathf.Max(this._jumpMultiplier, 0.1f) / (1.0 + (!((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null) || SceneSettingsManager.Instance.GetCurrentSceneSettings.townType != TownType.BrinestoneDeeps ? 0.0 : -0.20000000298023224)));
  }

  public void Jump(float multiplier = 1f)
  {
    this._currentJumpPower = (double) this._currentJumpPower == 0.0 ? this._jumpPower * multiplier : Mathf.Lerp(this._currentJumpPower, this._jumpPower * multiplier, 0.7f);
    this._jumping = true;
  }

  public void StopJump()
  {
    this._currentJumpPower = 0.0f;
    this._currentHeight = 0.0f;
    this._jumping = false;
  }

  public void KnockBack(float power)
  {
    this._currentJumpPower = power - this._currentHeight;
    this._jumping = true;
  }

  public void Move(Vector2 direction)
  {
  }

  public void SetJumpMultiplier(float multiplier) => this._jumpMultiplier = multiplier;
}
