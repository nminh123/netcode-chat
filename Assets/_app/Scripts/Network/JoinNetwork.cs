using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;
using System;

namespace Chat.Network
{
    public class JoinNetwork : MonoBehaviour
    {
        [SerializeField] private NetworkManager m_networkManager;
        public Button HostLobbyBtn, JoinLobbyBtn;

        private void Start()
        {
            HostLobbyBtn.onClick.AddListener(StartHost);
            JoinLobbyBtn.onClick.AddListener(JoinLobby);
        }

        private void StartHost()
        {
            m_networkManager.StartHost();
        }

        private void JoinLobby()
        {
            m_networkManager.StartClient();
        }
    }
}