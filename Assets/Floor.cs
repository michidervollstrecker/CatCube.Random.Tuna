using UnityEngine;

public class Floor : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        collision.collider.transform.position = new Vector3(0, 4, 0);
    }
}
