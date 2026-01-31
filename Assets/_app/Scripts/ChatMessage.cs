using System;
using TMPro;
using Unity.Collections;
using UnityEngine;

namespace Chat
{
    public class ChatMessage : MonoBehaviour
    {
        private TextMeshProUGUI m_message;

        private void Awake()
        {
            m_message = GetComponentInChildren<TextMeshProUGUI>();
        }

        public void SetMessage(string message)
        {
            m_message.text = message;
        }
    }
}