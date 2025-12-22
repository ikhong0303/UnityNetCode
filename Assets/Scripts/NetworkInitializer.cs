using UnityEngine;
using Unity.Services.Core; // 필수
using Unity.Services.Authentication; // 필수 (익명 로그인용)
using System.Threading.Tasks;

public class NetworkInitializer : MonoBehaviour
{
    async void Start()
    {
        // 1. 유니티 서비스 초기화
        await UnityServices.InitializeAsync();

        // 2. 초기화 확인 로그
        Debug.Log("Unity Services Initialized!");

        // 3. (중요) 로그인 절차 (보통 위젯은 인증된 사용자만 사용 가능)
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"Signed in with ID: {AuthenticationService.Instance.PlayerId}");
        }
    }
}