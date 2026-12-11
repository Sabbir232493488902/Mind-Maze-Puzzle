using UnityEngine;

// Starts on a wide view of the whole maze, glides down behind the player when
// the game starts, then follows smoothly. Hold the map key to look at the whole maze.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 followOffset = new Vector3(0f, 12f, -8f);
    public float smoothTime = 0.25f;
    public float transitionTime = 1.2f;
    public KeyCode mapKey = KeyCode.Tab;

    private Vector3 overviewPosition;
    private Quaternion overviewRotation;
    private Vector3 followPosition;
    private Vector3 velocity;
    private bool following;
    private float blend;

    void Awake()
    {
        overviewPosition = transform.position;
        overviewRotation = transform.rotation;
    }

    public void BeginFollow(bool instant)
    {
        if (target == null) return;

        following = true;
        followPosition = target.position + followOffset;
        blend = instant ? 1f : 0f;
    }

    void LateUpdate()
    {
        if (!following || target == null) return;

        float goal = Input.GetKey(mapKey) ? 0f : 1f;
        blend = Mathf.MoveTowards(blend, goal, Time.unscaledDeltaTime / transitionTime);
        float t = Mathf.SmoothStep(0f, 1f, blend);

        followPosition = Vector3.SmoothDamp(followPosition, target.position + followOffset, ref velocity, smoothTime);
        Quaternion followRotation = Quaternion.LookRotation(-followOffset.normalized, Vector3.up);

        transform.position = Vector3.Lerp(overviewPosition, followPosition, t);
        transform.rotation = Quaternion.Slerp(overviewRotation, followRotation, t);
    }
}
