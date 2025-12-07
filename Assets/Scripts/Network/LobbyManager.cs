using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    [Header("UI Inputs")]
    public TMP_InputField playerNameInput;
    public TMP_InputField lobbyCodeInput;
    public GameObject startGameButton;

    private Lobby hostLobby;
    private Lobby joinedLobby;
    private bool startedGame = false;
    private List<string> previousPlayerIds = new List<string>();
    #region Initialization & Authentication
    async void Start()
    {
        await UnityServices.InitializeAsync();

    }

    async Task AuthenticateAsync()
    {
        if (AuthenticationService.Instance.IsSignedIn) return;

        AuthenticationService.Instance.ClearSessionToken();
        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        Debug.Log($"Player authenticated: {AuthenticationService.Instance.PlayerId}");
    }
    #endregion

    #region Lobby Management
    public async void CreateLobbyAsync()
    {
        startedGame = false;
        await AuthenticateAsync();
        if (string.IsNullOrWhiteSpace(playerNameInput.text))
        {
            GameEvents.TriggerShowPopup(LocalizationHelper.LocalizePopUp("SEM_NOME"));
            return;
        }
        CreateLobbyOptions options = new CreateLobbyOptions
        {
            Player = GetPlayer(),
            Data = new Dictionary<string, DataObject>
            {
                { "StartGame", new DataObject(DataObject.VisibilityOptions.Member, "0") }
            }
        };

        hostLobby = await LobbyService.Instance.CreateLobbyAsync("Lobby", 2, options);
        joinedLobby = hostLobby;
        UpdatePlayers();
        Debug.Log($"Lobby created: {hostLobby.LobbyCode}");
        UiManager.instance.OpenLobbyPanel();

        InvokeRepeating(nameof(SendLobbyHeartbeatAsync), 15f, 15f);
        InvokeRepeating(nameof(UpdateLobbyAsync), 3f, 3f);

        startGameButton.SetActive(true);
    }

    public async void JoinLobbyByCode()
    {
        startedGame = false;
        await AuthenticateAsync();

        JoinLobbyByCodeOptions options = new JoinLobbyByCodeOptions
        {
            Player = GetPlayer()
        };

        string lobbyCode = lobbyCodeInput.text;
        if (string.IsNullOrWhiteSpace(playerNameInput.text))
        {
            GameEvents.TriggerShowPopup(LocalizationHelper.LocalizePopUp("SEM_NOME"));
            return;
        }
        try
        {

            joinedLobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyCode, options);
        }
        catch (LobbyServiceException e)
        {
            GameEvents.TriggerShowPopup(LocalizationHelper.LocalizePopUp("ERRO_ENTRAR"));
            Debug.LogError($"Erro ao entrar no lobby: {e.Message}");
            return;
        }
        Debug.Log($"Joined lobby: {joinedLobby.LobbyCode}");
        UiManager.instance.OpenLobbyPanel();
        UpdatePlayers();

        InvokeRepeating(nameof(CheckForUpdates), 3f, 3f);
    }

    async Task UpdateLobbyAsync()
    {
        if (joinedLobby == null) return;

        try
        {
            var updatedLobby = await LobbyService.Instance.GetLobbyAsync(joinedLobby.Id);
            if (previousPlayerIds.Count > 0 && updatedLobby.Players.Count < previousPlayerIds.Count)
            {

                if (hostLobby != null)
                {
                    GameEvents.TriggerShowPopup(LocalizationHelper.LocalizePopUp("JOGADOR_SAIU"));
                    Debug.Log("Um jogador saiu do lobby");
                }
            }
            previousPlayerIds.Clear();
            foreach (var player in updatedLobby.Players)
                previousPlayerIds.Add(player.Id);
            int oldNumPlayers = joinedLobby.Players.Count;
            joinedLobby = updatedLobby;
            Debug.Log("Valor de StartGame agora: " + joinedLobby.Data["StartGame"].Value);

            int playersUI = UiManager.instance.ReturnPlayersNumber();
            if (updatedLobby.Players.Count != oldNumPlayers)
            {
                joinedLobby = updatedLobby;
                UpdatePlayers();
            }
        }
        catch (LobbyServiceException e)
        {
            if (e.Reason == LobbyExceptionReason.RateLimited)
                Debug.LogWarning("Rate limit atingido. Tentando novamente em alguns segundos...");
            else
            {
                GameEvents.TriggerShowPopup(LocalizationHelper.LocalizePopUp("LOBBY_DESFEITO"));
                LeaveLobby();
            }
        }
    }

    void UpdatePlayers()
    {
        List<string> names = new List<string>();
        foreach (var player in joinedLobby.Players)
        {
            if (player.Data.ContainsKey("name"))
                names.Add(player.Data["name"].Value);
        }

        UiManager.instance.LoadLobbyInfo(names, joinedLobby.LobbyCode);
    }

    public async void LeaveLobby()
    {
        if (joinedLobby == null) return;

        try
        {
            if (hostLobby != null)
            {
                await LobbyService.Instance.DeleteLobbyAsync(hostLobby.Id);
                GameEvents.TriggerShowPopup(LocalizationHelper.LocalizePopUp("ENCERRADO_HOST"));
                Debug.Log("Lobby encerrado pelo host.");

            }
            else
            {
                await LobbyService.Instance.RemovePlayerAsync(joinedLobby.Id, AuthenticationService.Instance.PlayerId);
                GameEvents.TriggerShowPopup(LocalizationHelper.LocalizePopUp("SAIU_LOBBY"));
                Debug.Log("Jogador saiu do lobby.");
            }
        }
        catch (LobbyServiceException e)
        {
            Debug.LogError($"Erro ao sair do lobby: {e.Message}");
        }
        finally
        {
            hostLobby = null;
            joinedLobby = null;
            UiManager.instance.QuitLobby();
            CancelInvoke();
        }
    }
    #endregion

    #region Relay Setup
    async Task<string> CreateRelay()
    {
        try
        {
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(4);
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "dtls"));

            NetworkManager.Singleton.StartHost();
            Debug.Log($"Relay criado. Join Code: {joinCode}");
            return joinCode;
        }
        catch (Exception e)
        {
            GameEvents.TriggerShowPopup(LocalizationHelper.LocalizePopUp("ERRO_CRIAR"));
            Debug.LogError($"Erro ao criar Relay: {e.Message}");
            return null;
        }
    }

    async void JoinRelay(string joinCode)
    {
        try
        {
            JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
            UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "dtls"));

            bool success = NetworkManager.Singleton.StartClient();
            NetworkManager.Singleton.OnClientConnectedCallback += (id) =>
            {
                Debug.Log($"Cliente conectado: {id}");
                int total = NetworkManager.Singleton.ConnectedClientsList.Count;
                Debug.Log($"Clientes conectados: {total}");

            };
            GameModeManager.StartMultiplayer();
        }
        catch (Exception e)
        {
            GameEvents.TriggerShowPopup(LocalizationHelper.LocalizePopUp("ERRO_CONECTAR"));
            Debug.LogError($"Erro ao conectar ao Relay: {e.Message}");
        }
    }
    #endregion

    #region Game Control
    public async void StartGame()
    {
        string relayJoinCode = await CreateRelay();
        if (string.IsNullOrEmpty(relayJoinCode)) return;

        Lobby lobby = await LobbyService.Instance.UpdateLobbyAsync(joinedLobby.Id, new UpdateLobbyOptions
        {
            Data = new Dictionary<string, DataObject>
            {
                { "StartGame", new DataObject(DataObject.VisibilityOptions.Member, relayJoinCode) }
            }
        });
        joinedLobby = lobby;
        CancelInvoke(nameof(SendLobbyHeartbeatAsync));

        Debug.Log("Jogo iniciado! Relay Code enviado aos jogadores.");
        UiManager.instance.CloseAllPanels();
        Task.Delay(5000).Wait();

        SceneController.instance.ChangeScene("Jogo da velha");

        Debug.Log("Esperando os jogadores conectarem ao Relay...");

    }


    async void CheckForUpdates()
    {
        if (joinedLobby == null || startedGame) return;

        await UpdateLobbyAsync();

        if (joinedLobby.Data["StartGame"].Value != "0")
        {
            if (hostLobby == null)
            {
                JoinRelay(joinedLobby.Data["StartGame"].Value);
            }

            startedGame = true;
            CancelInvoke(nameof(CheckForUpdates));
        }
    }
    #endregion

    #region Utility
    Player GetPlayer()
    {
        return new Player
        {
            Data = new Dictionary<string, PlayerDataObject>
            {
                { "name", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Public, playerNameInput.text) }
            }
        };
    }

    async void SendLobbyHeartbeatAsync()
    {
        if (hostLobby == null) return;

        try
        {
            await LobbyService.Instance.SendHeartbeatPingAsync(hostLobby.Id);
            Debug.Log($"Heartbeat enviado para: {hostLobby.LobbyCode}");
            var updatedLobby = await LobbyService.Instance.GetLobbyAsync(joinedLobby.Id);
            Debug.Log(updatedLobby.Players.Count + " jogadores no lobby.");
        }
        catch (LobbyServiceException e)
        {
            Debug.LogWarning($"Falha ao enviar heartbeat: {e.Message}");
        }
    }
    private List<string> DetectPlayerChanges(Lobby updatedLobby)
    {
        var currentPlayerIds = GetCurrentPlayerIds();
        var playersWhoLeft = new List<string>();

        foreach (var previousId in previousPlayerIds)
        {
            if (!currentPlayerIds.Contains(previousId))
            {
                playersWhoLeft.Add(previousId);
            }
        }

        return playersWhoLeft;
    }
    private List<string> GetCurrentPlayerIds()
    {
        var ids = new List<string>();
        foreach (var player in joinedLobby.Players)
        {
            ids.Add(player.Id);
        }
        return ids;
    }

    private string GetPlayerName(string playerId)
    {
        foreach (var player in joinedLobby.Players)
        {
            if (player.Id == playerId && player.Data.ContainsKey("name"))
                return player.Data["name"].Value;
        }
        return "Jogador";
    }
    #endregion
}
