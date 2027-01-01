using UnityEngine;

/// <summary>Keeps the camera on the player.</summary>
public class CameraFollow : MonoBehaviour
{
    public new Transform camera;
    public Transform player;

    // After the player has moved in this frame, so the camera is never one frame behind.
    void LateUpdate()
    {
        camera.position = new Vector3(player.position.x, player.position.y, camera.position.z);
    }
}
