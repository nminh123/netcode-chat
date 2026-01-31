using System;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Chat
{
    public class ChatManager : NetworkBehaviour
    {
        public static ChatManager Singleton;

        public ChatMessage chatMessagePrefab;
        public CanvasGroup chatContent;
        [SerializeField] private TMP_InputField m_textInput;

        [SerializeField][ReadOnly] private FixedString32Bytes m_userName;

        void Awake()
        {
            Singleton = this;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                SendChatMessage(m_textInput.text, m_userName.ToString());
                m_textInput.text = "";
            }
        }

        private void SendChatMessage(string message, FixedString32Bytes? user_name)
        {
            if(string.IsNullOrWhiteSpace(message)) return;

            DateTime now = DateTime.Now;
            string s = $"[{now.Hour}:{now.Minute}:{now.Second}] {user_name.ToString()}: {message}";
            SendChatMessageServerRpc(s);
        }

        public void AddMessage(string message)
        {
            ChatMessage cm = Instantiate(chatMessagePrefab, chatContent.transform);
            cm.SetMessage(message);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void SendChatMessageServerRpc(string message)
        {
            ReceiveChatMessageClientRpc(message);
        }

        [Rpc(SendTo.Everyone)]
        public void ReceiveChatMessageClientRpc(string message)
        {
            ChatManager.Singleton.AddMessage(message);
        }
    }
}