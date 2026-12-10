using UnityEngine;

public class camerafollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 2, -10);

    private void LateUpdate()
    {
        transform.position = target.position + offset;
    }
}
