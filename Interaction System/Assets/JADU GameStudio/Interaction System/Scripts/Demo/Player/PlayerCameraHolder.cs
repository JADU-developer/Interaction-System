using UnityEngine;

public class PlayerCameraHolder : MonoBehaviour
{
    [SerializeField] private Transform _CameraPos;

    private void LateUpdate()
    {
        transform.position = _CameraPos.position;
    }
}
