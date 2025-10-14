using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed;

    public void Rotate(Vector3 target)
    {
        Vector3 direction = new Vector3(target.x, 0, target.z);
        Quaternion targetRotate = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotate, _rotationSpeed);
    }
}
