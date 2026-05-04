using System;

namespace scene1
{
    public class ServerInfo
    {
        private static ServerInfo _instance;
        public static ServerInfo Instance => _instance ??= new ServerInfo();

        private ServerInfo(){}
        
        public event Action<string> OnUrlReady;
        
        private string _url;
        public string URL 
        { 
            get => _url; 
            set 
            {
                _url = value;
                // 값이 설정되면 등록된 리스너들에게 알림!
                OnUrlReady?.Invoke(_url);
            }
        }    
    }
}