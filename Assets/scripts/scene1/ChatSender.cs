using scene1;
using UnityEngine;

public class ChatSender : MonoBehaviour
{
    public TMPro.TMP_Text textMeshPro;
    public void SendChatPacket()
    {
        Debug.Log(textMeshPro.text);
        if (WebSocketManager.Instance) WebSocketManager.Instance.SendChatPacket(textMeshPro.text);
        textMeshPro.text = "";
    }
}
