using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    public Transform target;

    void Update()
    {
        transform.SetPositionAndRotation(target.position,target.rotation);
    }
}