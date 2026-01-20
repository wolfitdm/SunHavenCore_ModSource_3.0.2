// Decompiled with JetBrains decompiler
// Type: Wish.DisplayVersionNumber
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class DisplayVersionNumber : MonoBehaviour
{
  private TMP_Text versionText;

  private void Awake() => this.versionText = this.GetComponent<TMP_Text>();

  private void Start() => this.versionText.text = "Version: " + Application.version;
}
