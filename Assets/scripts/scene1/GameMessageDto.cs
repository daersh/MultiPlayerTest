
using System;

namespace scene1
{
    [Serializable]
    public class GameMessageDto
    {
        public GameMessageDto(string messageType, string roomId, string playerId, double x, double y, double z, string targetId)
        {
            this.messageType = messageType;
            this.roomId = roomId;
            this.playerId = playerId;
            this.x = x;
            this.y = y;
            this.z = z;
            this.targetId = targetId;
        }

        public string ToString()
        {
            return $"messageType: {messageType}, roomId: {roomId}, playerId: {playerId}, x: {x}, y: {y}, z: {z}, ";
        }
        public string messageType;
        public string roomId;
        public string playerId;
        public double x;
        public double y;
        public double z;
        public string targetId;
    }
}
