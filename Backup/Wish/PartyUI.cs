// Decompiled with JetBrains decompiler
// Type: Wish.PartyUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class PartyUI : SingletonBehaviour<PartyUI>
{
  [SerializeField]
  private GameObject partyEventPanel;
  [SerializeField]
  private GameObject waitingForPlayersPanel;
  [SerializeField]
  private TextMeshProUGUI eventTMP;
  private Action onAccept;

  private void OnEnable()
  {
    GlobalEvents.OnStartPartyEvent += new Action<string, Action>(this.RequestToStartPartyEvent);
    GlobalEvents.OnWaitingForOtherPlayersStart += new Action(this.OnWaitingForOtherPlayersStart);
    GlobalEvents.OnWaitingForOtherPlayersEnd += new Action(this.OnWaitingForOtherPlayersEnd);
  }

  private void OnDisable()
  {
    GlobalEvents.OnStartPartyEvent -= new Action<string, Action>(this.RequestToStartPartyEvent);
    GlobalEvents.OnWaitingForOtherPlayersStart -= new Action(this.OnWaitingForOtherPlayersStart);
    GlobalEvents.OnWaitingForOtherPlayersEnd -= new Action(this.OnWaitingForOtherPlayersEnd);
  }

  private void OnWaitingForOtherPlayersStart() => this.waitingForPlayersPanel.SetActive(true);

  private void OnWaitingForOtherPlayersEnd() => this.waitingForPlayersPanel.SetActive(false);

  public void RequestToStartPartyEvent(string message, Action onAccept)
  {
    this.partyEventPanel.SetActive(true);
    this.eventTMP.text = message;
    this.onAccept = onAccept;
  }

  public void AcceptPartyEvent()
  {
    this.partyEventPanel.SetActive(false);
    Action onAccept = this.onAccept;
    if (onAccept != null)
      onAccept();
    this.onAccept = (Action) null;
  }

  public void DeclinePartyEvent()
  {
    this.partyEventPanel.SetActive(false);
    this.onAccept = (Action) null;
  }
}
