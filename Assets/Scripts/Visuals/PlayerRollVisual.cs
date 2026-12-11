using UnityEngine;

// Rolls the player's ball visual in the direction it moves.
// The player root keeps frozen rotation; only this visual child turns.
public class PlayerRollVisual : MonoBehaviour
{
    public float radius = 0.45f;

    private Vector3 lastPosition;

    void Start()
    {
        lastPosition = transform.position;
    }

    void LateUpdate()
    {
        Vector3 delta = transform.position - lastPosition;
        lastPosition = transform.position;
        delta.y = 0f;

        float distance = delta.magnitude;
        if (distance < 0.00001f)
            return;

        Vector3 axis = Vector3.Cross(Vector3.up, delta / distance);
        transform.Rotate(axis, distance / radius * Mathf.Rad2Deg, Space.World);
    }
}
