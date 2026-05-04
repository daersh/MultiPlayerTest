using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;
using UnityEngine;

namespace scene1
{
    public class RemoteConfigLoader : MonoBehaviour
    {
        public struct userAttributes {}
        public struct appAttributes {}

        async Task InitializeRemoteConfigAsync()
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }
        }

        async Task Start()
        {
            if (Utilities.CheckForInternetConnection())
            {
                await InitializeRemoteConfigAsync();
                RemoteConfigService.Instance.FetchCompleted += ApplyRemoteSettings;
                RemoteConfigService.Instance.FetchConfigs(new userAttributes(), new appAttributes());
            }
            else
            {
                Debug.LogError("인터넷이 연결되어 있지 않아 서버 IP를 가져올 수 없습니다.");
            }
        }

        void ApplyRemoteSettings(ConfigResponse configResponse)
        {
            Debug.Log("RemoteConfigService.Instance.appConfig fetched: " + RemoteConfigService.Instance.appConfig.config.ToString());
            var serverIp = RemoteConfigService.Instance.appConfig.GetString("SERVER_URL");
            
            if (!string.IsNullOrEmpty(serverIp))
            {
                Debug.Log($"[성공] 숨겨둔 서버 IP를 가져왔습니다: {serverIp}");
                var info = ServerInfo.Instance;
                info.URL = serverIp;
            }
            else
            {
                Debug.LogWarning("SERVER_IP 값을 찾을 수 없거나 비어있습니다. 유니티 대시보드 설정을 확인해주세요.");
            }
        }
    }
}