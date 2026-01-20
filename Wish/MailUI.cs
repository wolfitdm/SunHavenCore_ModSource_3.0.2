// Decompiled with JetBrains decompiler
// Type: Wish.MailUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class MailUI : MonoBehaviour
{
  public TextMeshProUGUI messageTMP;
  public TextMeshProUGUI pageTMP;
  public GameObject mailBubble;
  public UnityEngine.UI.Button nextButton;
  public UnityEngine.UI.Button acceptButton;
  public UnityEngine.UI.Button acceptItemsButton;
  public UnityEngine.UI.Button nextPageButton;
  public UnityEngine.UI.Button prevPageButton;
  public UnityEngine.UI.Button exitButton;
  public GameObject envolopeImage;
  public GameObject items;
  public List<ItemImage> itemImages;
}
