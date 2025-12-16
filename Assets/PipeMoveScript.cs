using UnityEngine;

public class PipeMoveScript : PipeBase
{
    // Update is called once per frame
    void Update()
    {
        MovePipe();
        CheckDeadZone();
    }

    // IMPLEMENTATION of abstract behavior
    protected override void MovePipe()
    {
        transform.position = transform.position +
            (Vector3.left * moveSpeed) * Time.deltaTime;
    }
}
