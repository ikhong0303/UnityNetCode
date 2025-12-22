using Unity.Netcode.Components;
using UnityEngine;

// 기초반 학생들이 이해하기 쉽게: "내 캐릭터의 이동 권한을 나(클라이언트)에게 가져오는 스크립트"
[DisallowMultipleComponent]
public class ClientNetworkTransform : NetworkTransform
{
    // 서버 권한(Server Authoritative) 여부를 묻는 함수에서 false를 반환하여
    // 클라이언트 권한(Client Authoritative)으로 변경합니다.
    protected override bool OnIsServerAuthoritative()
    {
        return false;
    }
}