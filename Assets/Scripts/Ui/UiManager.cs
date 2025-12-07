using System.Collections.Generic;
using TMPro;
using Unity.Services.Lobbies.Models;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager instance;
    [SerializeField] private GameObject lobbyPanel;
    [SerializeField] private GameObject nameInput;
    [SerializeField] private GameObject joinLobbyPanel;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private Transform playerPannel;
    [SerializeField] private TextMeshProUGUI lobbyCode;
    [SerializeField] private PopUp popUp;
    public string mensagemTeste;
    private List<string> playersList = new List<string>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        GameEvents.OnShowPopup += ShowMessagePopup;
        GameEvents.OnShowPopupLeaveMatch += ShowMessagePopupLeaveMatch;
    }
    void OnDestroy()
    {
        GameEvents.OnShowPopup -= ShowMessagePopup;
        GameEvents.OnShowPopupLeaveMatch -= ShowMessagePopupLeaveMatch;
    }
    [ContextMenu("Execute")]
    void MonstrarPopUP()
    {
        ShowMessagePopup(mensagemTeste);
    }
    // Update is called once per frame
    void Update()
    {

    }
    public void LoadLobbyInfo(List<string> players, string lobbyCode)
    {

        foreach (var player in players)
        {
            if (playersList.Contains(player)) continue;
            playersList.Add(player);
        }
        playersList.RemoveAll(player => !players.Contains(player));
        this.lobbyCode.text = lobbyCode;
        CompletarLobby();
    }
    private void CompletarLobby()
    {
        if (playersList == null || playersList.Count == 0) return;
        DeleteAllChildren(playerPannel.gameObject);
        foreach (var player in playersList)
        {
            GameObject playerRef = Instantiate(playerPrefab, playerPannel);
            playerRef.GetComponentInChildren<TMP_Text>().text = player;
        }


    }
    void DeleteAllChildren(GameObject parent)
    {
        foreach (Transform child in parent.transform)
        {
            GameObject.Destroy(child.gameObject);
        }
    }
    public void OpenLobbyPanel()
    {
        lobbyPanel.SetActive(true);
        joinLobbyPanel.SetActive(false);
        optionsPanel.SetActive(false);
        nameInput.SetActive(false);

    }
    public void OpenOptionsPanel()
    {
        lobbyPanel.SetActive(false);
        optionsPanel.SetActive(false);
        nameInput.SetActive(false);
    }
    public void CloseLobbyPanel()
    {
        lobbyPanel.SetActive(false);
        joinLobbyPanel.SetActive(true);
        optionsPanel.SetActive(true);
        nameInput.SetActive(false);
    }
    public void CloseAllPanels()
    {
        lobbyPanel.SetActive(false);
        joinLobbyPanel.SetActive(false);
        optionsPanel.SetActive(false);
        nameInput.SetActive(false);
    }
    public void QuitLobby()
    {
        playersList.Clear();
        DeleteAllChildren(playerPannel.gameObject);
        lobbyPanel.SetActive(false);
        joinLobbyPanel.SetActive(false);
        optionsPanel.SetActive(true);
        nameInput.SetActive(true);
    }
    public int ReturnPlayersNumber()
    {
        int count = 0;
        foreach (Transform child in playerPannel)
        {
            count++;
        }
        return count;
    }
    public void ShowMessagePopup(string message)
    {
        popUp.gameObject.SetActive(true);
        popUp.ShowPopUp(message);
    }

    public void ShowMessagePopupLeaveMatch(string message)
    {
        popUp.gameObject.SetActive(true);
        popUp.ShowPopUpLeaveMatch(message);
    }
}
