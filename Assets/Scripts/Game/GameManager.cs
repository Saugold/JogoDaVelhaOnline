using System;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : NetworkBehaviour
{
    [Header("UI")]
    [SerializeField] private Button[] cells;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private GameObject resetButton;

    [Header("Multiplayer Data")]
    private NetworkVariable<FixedString32Bytes> currentPlayerNet = new();
    private NetworkList<FixedString32Bytes> boardNet;

    [Header("Singleplayer Data")]
    private string[] boardLocal = new string[9];
    private string currentPlayerLocal = "X";

    private bool gameOver = false;

    // ---------------------------------------------------
    // INITIALIZATION
    // ---------------------------------------------------
    void Awake()
    {
        // NEVER recreate NetworkList manually — let Netcode handle it
        boardNet = new NetworkList<FixedString32Bytes>();

        // Prepare offline mode
        if (!GameModeManager.IsMultiplayer)
            for (int i = 0; i < 9; i++)
                boardLocal[i] = "";
    }
    void OnDisable()
    {
        if (GameModeManager.IsMultiplayer)
        {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientDisconnectCallback -= OnPlayerDisconnected;
            }
        }
    }

    void OnEnable()
    {
        if (GameModeManager.IsMultiplayer)
        {
            if (NetworkManager.Singleton != null)
                NetworkManager.Singleton.OnClientDisconnectCallback += OnPlayerDisconnected;
        }
    }
    public override void OnNetworkSpawn()
    {
        if (GameModeManager.IsMultiplayer)
        {
            if (IsServer)
            {
                boardNet.Clear();
                for (int i = 0; i < 9; i++)
                    boardNet.Add("");

                currentPlayerNet.Value = "X"; // Server decides who starts
            }

            boardNet.OnListChanged += OnBoardChanged;
        }
    }
    void Start()
    {
        SetupButtons();
    }

    // ---------------------------------------------------
    // BUTTON SETUP
    // ---------------------------------------------------
    void SetupButtons()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            int idx = i;

            cells[i].onClick.AddListener(() =>
            {
                if (gameOver) return;

                if (GameModeManager.IsMultiplayer)
                    MakeMoveMultiplayer(idx);
                else
                    MakeMoveLocal(idx);
            });

            cells[i].GetComponentInChildren<TextMeshProUGUI>().text = " ";
        }
    }

    // ---------------------------------------------------
    // SINGLEPLAYER LOGIC
    // ---------------------------------------------------
    void MakeMoveLocal(int index)
    {
        if (!string.IsNullOrEmpty(boardLocal[index])) return;

        boardLocal[index] = currentPlayerLocal;
        UpdateBoardVisualLocal();

        if (CheckWinLocal(out int a, out int b, out int c))
        {
            HighlightLocal(a, b, c);
            ShowResultLocal("WinMessage", currentPlayerLocal);
        }
        else if (IsDrawLocal())
        {
            ShowResultLocal("DrawMessage", "");
        }
        else
        {
            currentPlayerLocal = (currentPlayerLocal == "X") ? "O" : "X";
        }
    }

    void UpdateBoardVisualLocal()
    {
        for (int i = 0; i < 9; i++)
        {
            cells[i].GetComponentInChildren<TextMeshProUGUI>().text = boardLocal[i];
        }
    }

    bool CheckWinLocal(out int aOut, out int bOut, out int cOut)
    {
        int[,] wins = {
            {0,1,2}, {3,4,5}, {6,7,8},
            {0,3,6}, {1,4,7}, {2,5,8},
            {0,4,8}, {2,4,6}
        };

        aOut = bOut = cOut = -1;

        for (int i = 0; i < wins.GetLength(0); i++)
        {
            int a = wins[i, 0], b = wins[i, 1], c = wins[i, 2];

            if (!string.IsNullOrEmpty(boardLocal[a]) &&
                boardLocal[a] == boardLocal[b] &&
                boardLocal[b] == boardLocal[c])
            {
                aOut = a; bOut = b; cOut = c;
                return true;
            }
        }
        return false;
    }

    bool IsDrawLocal()
    {
        foreach (var cell in boardLocal)
            if (string.IsNullOrEmpty(cell))
                return false;

        return true;
    }

    void HighlightLocal(int a, int b, int c)
    {
        cells[a].GetComponentInChildren<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
        cells[b].GetComponentInChildren<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
        cells[c].GetComponentInChildren<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
    }

    void ShowResultLocal(string key, string playerSymbol)
    {
        string msg = LocalizationHelper.LocalizePopUp(key);

        if (!string.IsNullOrEmpty(playerSymbol))
            msg = string.Format(msg, playerSymbol);

        resultText.text = msg;
        gameOver = true;
        resetButton.SetActive(true);
    }


    // ---------------------------------------------------
    // MULTIPLAYER LOGIC
    // ---------------------------------------------------
    void MakeMoveMultiplayer(int index)
    {
        string mySymbol = IsServer ? "X" : "O";

        if (currentPlayerNet.Value.ToString() != mySymbol)
            return;

        MakeMoveServerRpc(index);
    }

    [ServerRpc(RequireOwnership = false)]
    void MakeMoveServerRpc(int index)
    {
        if (!string.IsNullOrEmpty(boardNet[index].ToString()))
            return;

        boardNet[index] = currentPlayerNet.Value;

        if (CheckWinNet(out int a, out int b, out int c))
        {
            ShowResultClientRpc("WinMessage", currentPlayerNet.Value.ToString(), a, b, c);
        }
        else if (IsDrawNet())
        {
            ShowResultClientRpc("DrawMessage", "", -1, -1, -1);
        }
        else
        {
            currentPlayerNet.Value = (currentPlayerNet.Value == "X") ? "O" : "X";
        }
    }

    [ClientRpc]
    void ShowResultClientRpc(string key, string playerSymbol, int a, int b, int c)
    {
        string msg = LocalizationHelper.LocalizePopUp(key);

        if (!string.IsNullOrEmpty(playerSymbol))
            msg = string.Format(msg, playerSymbol);

        resultText.text = msg;
        gameOver = true;

        if (a >= 0) HighlightLocal(a, b, c);
        if (IsHost)
            resetButton.SetActive(true);
    }

    void OnBoardChanged(NetworkListEvent<FixedString32Bytes> e)
    {
        for (int i = 0; i < 9; i++)
        {
            cells[i].GetComponentInChildren<TextMeshProUGUI>().text = boardNet[i].ToString();
        }
    }

    bool CheckWinNet(out int aOut, out int bOut, out int cOut)
    {
        aOut = bOut = cOut = -1;

        int[,] wins = {
            {0,1,2}, {3,4,5}, {6,7,8},
            {0,3,6}, {1,4,7}, {2,5,8},
            {0,4,8}, {2,4,6}
        };

        for (int i = 0; i < wins.GetLength(0); i++)
        {
            int a = wins[i, 0], b = wins[i, 1], c = wins[i, 2];

            if (!string.IsNullOrEmpty(boardNet[a].ToString()) &&
                boardNet[a].ToString() == boardNet[b].ToString() &&
                boardNet[b].ToString() == boardNet[c].ToString())
            {
                aOut = a; bOut = b; cOut = c;
                return true;
            }
        }

        return false;
    }

    bool IsDrawNet()
    {
        foreach (var cell in boardNet)
            if (string.IsNullOrEmpty(cell.ToString()))
                return false;

        return true;
    }

    // ---------------------------------------------------
    // RESET
    // ---------------------------------------------------
    public void OnRestartButtonClicked()
    {
        SceneController.instance.ReloadScene();
    }

    public async void LeaveMatch()
    {
        if (GameModeManager.IsMultiplayer)
        {
            try
            {
                if (NetworkManager.Singleton != null)
                {
                    if (NetworkManager.Singleton.IsHost)
                    {
                        NetworkManager.Singleton.Shutdown();
                    }
                    else if (NetworkManager.Singleton.IsClient)
                    {
                        NetworkManager.Singleton.Shutdown();
                    }
                }

            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao sair da partida: {e}");
            }
        }
        else SceneController.instance.OfflineChangeScene("Menu");
    }
    void OnPlayerDisconnected(ulong clientId)
    {
        Debug.Log($"Jogador {clientId} desconectou.");
        GameEvents.TriggerShowPopupLeaveMatch(LocalizationHelper.LocalizePopUp("JOGADOR_SAIU_PARTIDA"));

        NotifyPlayerLeftClientRpc(clientId);
    }

    [ClientRpc]
    void NotifyPlayerLeftClientRpc(ulong clientId)
    {
        if (NetworkManager.Singleton.IsHost)
            return;

        GameEvents.TriggerShowPopupLeaveMatch(LocalizationHelper.LocalizePopUp("JOGADOR_SAIU_PARTIDA"));
    }
}
