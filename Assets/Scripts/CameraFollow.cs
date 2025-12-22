using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Target;
    public Vector3 Offset = new Vector3(0, 15, -10); // 박스헤드 특유의 위에서 보는 각도
    public float SmoothSpeed = 5f;

    public void SetTarget(Transform targetTransform)
    {
        Target = targetTransform;
    }

    void LateUpdate()
    {
        if (Target == null) return;

        // 목표 위치 계산 및 부드러운 이동 (Lerp)
        Vector3 desiredPos = Target.position + Offset;
        Vector3 smoothedPos = Vector3.Lerp(transform.position, desiredPos, SmoothSpeed * Time.deltaTime);

        transform.position = smoothedPos;
        transform.LookAt(Target); // 항상 플레이어를 주시
    }
}