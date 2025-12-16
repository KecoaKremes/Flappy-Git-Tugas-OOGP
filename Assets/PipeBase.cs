using UnityEngine;

public abstract class PipeBase : MonoBehaviour
{
    public float moveSpeed = 10;
    public float deadZone = -45;

    // ABSTRACT: what a pipe must do (not how)
    protected abstract void MovePipe();

    // COMMON behavior shared by all pipes
    protected void CheckDeadZone()
    {
        if (transform.position.x < deadZone)
        {
            Debug.Log("Pipe Deleted");
            Destroy(gameObject);
        }
    }
}
