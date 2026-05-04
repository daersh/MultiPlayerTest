using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Random = System.Random;

namespace scene1
{
    public class WebSocketManager : MonoBehaviour
    {
        public static WebSocketManager Instance { get; private set; }
    
        private ClientWebSocket _ws;
        public string playerId = new Random().Next().ToString();
        public string roomId = "test room";
        
        
        private ConcurrentQueue<GameMessageDto> _messageQueue = new ConcurrentQueue<GameMessageDto>();
        private Dictionary<string, GameObject> _players = new Dictionary<string, GameObject>();
        public GameObject otherPlayerPrefab; // other player object
        
        // chat Obj
        public GameObject chatContainer;    // chat panel
        public TMP_Text chatPrefab;       // chat prefab
        
        private void Awake()
        { 
            playerId =  new Random().Next().ToString();
            if(Instance)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            ServerInfo.Instance.OnUrlReady += Connect;
            // _ = ConnectToServer();
            if (chatPrefab == null)
            {
                chatPrefab = Resources.Load<TMP_Text>("ChatPrefab"); 
            }
            DontDestroyOnLoad(this);
        }
        
        void Connect(string url)
        {
            Debug.Log($"서버 접속 시작 (URL 준비됨): {url}");
            _ =ConnectToServer(url);
        }
    
        private async Task ConnectToServer(string url)
        {
            _ws = new ClientWebSocket();
            try
            {
                var uri = new Uri(url);
                await _ws.ConnectAsync(uri, CancellationToken.None);
                Debug.Log("Connected");
                _ = ReceiveMessage();
                SendPacket(new GameMessageDto(
                    "ENTER",
                    "test",
                    playerId,
                    0.00, 
                    0.00,
                    0.00,
                    "test"
                ));
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }

        private void Update()
        {
            while (_messageQueue.TryDequeue(out var msg))
                ProcessGameMessage(msg);
        }

        private void ProcessGameMessage(GameMessageDto msg)
        {
            var targetPos = new Vector3((float)msg.x, (float)msg.y, (float)msg.z);
            if (!otherPlayerPrefab) return;
            if(!_players.ContainsKey(msg.playerId) && !playerId.Equals(msg.playerId) )
            {
                Debug.Log("new player entered");
                var newPlayer = Instantiate(otherPlayerPrefab, targetPos, Quaternion.identity);
                newPlayer.name = msg.playerId;
                _players[msg.playerId] = newPlayer;
            }
            
            Debug.Log($"other Player event {msg.ToString()}");
            
            switch (msg.messageType)
            {
                case "MOVE":
                    if(!playerId.Equals(msg.playerId))
                        _players[msg.playerId].transform.position = targetPos;
                    break;
                case "LEAVE":
                    Debug.Log($"Player {msg.playerId} 님이 퇴장했어요!");
                    if (!_players.TryGetValue(msg.playerId, out var player)) return;
                    Destroy(player.gameObject); 
                    _players.Remove(msg.playerId);
                    break; 
                case "ENTER":

                    break;
                case "ATTACK":
                    break;
                case "CHAT":
                    ReceiveChat(msg);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ReceiveChat(GameMessageDto msg)
        {
            TMP_Text newChat = Instantiate(chatPrefab, chatContainer.transform);
            newChat.text = msg.playerId;
        }

        public void SendMovePacket(Vector3 pos)
        {
            var moveMsg = new GameMessageDto
            (
                "MOVE",
                "test",
                playerId,
                Math.Round(pos.x, 3), 
                Math.Round(pos.y, 3),
                Math.Round(pos.z, 3),
                "test"
            );
            SendPacket(moveMsg);
        }

        public void SendChatPacket(string msg)
        {
            SendPacket(new GameMessageDto(
                "CHAT",
                "test",
                playerId,
                0,0,0,
                "test"
            ));
        }

        private async void SendPacket(GameMessageDto dto)
        {
            if (string.IsNullOrEmpty(ServerInfo.Instance.URL))
            {
                Debug.Log("서버 URL 대기 중... 패킷 전송을 보류합니다.");
                return; 
            }
            try
            {
                if (_ws == null || _ws.State != WebSocketState.Open) 
                    await ConnectToServer(ServerInfo.Instance.URL);
                
                try
                {
                    var json = JsonUtility.ToJson(dto);
                    var bytes = Encoding.UTF8.GetBytes(json);
                    var buffer = new ArraySegment<byte>(bytes);
                    await _ws.SendAsync(buffer, WebSocketMessageType.Text, true, CancellationToken.None);
                }
                catch (Exception e)
                {
                    Debug.Log("패킷 전송 실패 ㅠㅠ: " + e.Message);
                }
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }

        private async Task ReceiveMessage()
        {
            var buffer = new byte[4096];
            while (_ws is { State: WebSocketState.Open })
            {
                try
                {
                    var result = await _ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                    if (result.MessageType == WebSocketMessageType.Text)
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                        Debug.Log($"from server : {message}");
                        
                        var incomingMessage = JsonUtility.FromJson<GameMessageDto>(message);
                        _messageQueue.Enqueue(incomingMessage);
                    }
                    else if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, CancellationToken.None);
                        Debug.Log("server closed");
                    }
                }
                catch (Exception)
                {
                    break; 
                }
            }
        }
    
        private async void OnApplicationQuit()
        {
            try
            {
                if (_ws is { State: WebSocketState.Open })
                {
                    await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "quit!", CancellationToken.None);
                }
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }
        void OnDestroy()
        {
            if (ServerInfo.Instance != null)
            {
                ServerInfo.Instance.OnUrlReady -= Connect;
            }
        }
    }
    
}