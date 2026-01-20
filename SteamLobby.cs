// Decompiled with JetBrains decompiler
// Type: SteamLobby
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Mirror;
using Steamworks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Wish;

#nullable disable
public class SteamLobby : MonoBehaviour
{
  public int maximumNumberOfPlayers = 8;
  public string sharedMoney = "Shared";
  public ELobbyType lobbyType = ELobbyType.k_ELobbyTypePublic;
  [SerializeField]
  private TMP_InputField numPlayersInputField;
  [SerializeField]
  private Slider maxNumPlayersSlider;
  protected Callback<LobbyCreated_t> lobbyCreated;
  protected Callback<LobbyEnter_t> lobbyEntered;
  private const string HostAddressKey = "HostAddress";
  public static CSteamID selectedLobby = CSteamID.Nil;

  private void Start()
  {
    if (!SteamManager.Initialized)
      return;
    this.lobbyCreated = Callback<LobbyCreated_t>.Create(new Callback<LobbyCreated_t>.DispatchDelegate(this.OnLobbyCreated));
    this.lobbyEntered = Callback<LobbyEnter_t>.Create(new Callback<LobbyEnter_t>.DispatchDelegate(this.OnLobbyEntered));
    this.SetMoneyType("Shared");
    this.SetMaxNumPlayers(8);
    SteamLobby.LeaveLobby();
  }

  public static void LeaveLobby()
  {
    if (!(SteamLobby.selectedLobby != CSteamID.Nil))
      return;
    SteamMatchmaking.LeaveLobby(SteamLobby.selectedLobby);
  }

  private void OnDestroy()
  {
    this.lobbyCreated?.Dispose();
    this.lobbyEntered?.Dispose();
  }

  public void HostLobby()
  {
    SteamMatchmaking.CreateLobby(this.lobbyType, this.maximumNumberOfPlayers);
  }

  private void OnLobbyCreated(LobbyCreated_t callback)
  {
    if (callback.m_eResult != EResult.k_EResultOK)
      return;
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.sharedMoney = this.sharedMoney == "Shared";
    NetworkManager.singleton.StartHost();
    CSteamID steamIDLobby = new CSteamID(callback.m_ulSteamIDLobby);
    Debug.Log((object) ("On Lobby Created " + steamIDLobby.ToString()));
    SteamMatchmaking.SetLobbyData(steamIDLobby, "HostAddress", SteamUser.GetSteamID().ToString());
    SteamLobby.selectedLobby = steamIDLobby;
    SteamMatchmaking.SetLobbyData(steamIDLobby, "gameID", "Sun Haven");
    SteamMatchmaking.SetLobbyData(steamIDLobby, "money", this.sharedMoney);
    MainMenuController.Instance.PlayGame();
  }

  public void ConnectToLobby(CSteamID steamId)
  {
    SteamMatchmaking.JoinLobby(steamId);
    SteamLobby.selectedLobby = steamId;
    Debug.Log((object) ("Connect to lobby " + steamId.ToString()));
  }

  private void OnLobbyEntered(LobbyEnter_t callback)
  {
    if (NetworkServer.active)
      return;
    string lobbyData = SteamMatchmaking.GetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "HostAddress");
    SteamLobby.selectedLobby = new CSteamID(callback.m_ulSteamIDLobby);
    NetworkManager.singleton.networkAddress = lobbyData;
    NetworkManager.singleton.StartClient();
    MainMenuController.Instance.PlayGame();
    Debug.Log((object) ("Lobby Entered " + new CSteamID(callback.m_ulSteamIDLobby).ToString()));
  }

  public void SetSelectedLobby(CSteamID steamId)
  {
    SteamLobby.selectedLobby = steamId;
    Debug.Log((object) ("Set selected lobby " + steamId.ToString()));
  }

  public void SetMoneyType(string type)
  {
    this.sharedMoney = type;
    if (SingletonBehaviour<GameSave>.Instance.CurrentWorld == null)
      return;
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.sharedMoney = type == "Shared";
  }

  public void SetLobbyType(string type)
  {
    switch (type)
    {
      case "Public":
        this.lobbyType = ELobbyType.k_ELobbyTypePublic;
        break;
      case "Private":
        this.lobbyType = ELobbyType.k_ELobbyTypePrivate;
        break;
      default:
        this.lobbyType = ELobbyType.k_ELobbyTypeFriendsOnly;
        break;
    }
  }

  public void SetMaxNumPlayers(string players)
  {
    try
    {
      this.SetMaxNumPlayers(int.Parse(players));
    }
    catch (Exception ex)
    {
      this.SetMaxNumPlayers(this.maximumNumberOfPlayers);
    }
  }

  public void SetMaxNumPlayers(int players)
  {
    players = Mathf.Clamp(players, 1, 8);
    this.maximumNumberOfPlayers = players;
    if ((UnityEngine.Object) this.numPlayersInputField != (UnityEngine.Object) null)
      this.numPlayersInputField.SetTextWithoutNotify(this.maximumNumberOfPlayers.ToString());
    if (!((UnityEngine.Object) this.maxNumPlayersSlider != (UnityEngine.Object) null))
      return;
    this.maxNumPlayersSlider.value = Mathf.InverseLerp(1f, 8f, (float) this.maximumNumberOfPlayers);
  }

  public void SetMaxNumPlayersFromSlider(float value)
  {
    int players = Mathf.RoundToInt(Mathf.Lerp(1f, 8f, value));
    this.SetMaxNumPlayers(players);
    this.maximumNumberOfPlayers = Mathf.Clamp(players, 1, 8);
  }
}
