using UnityEngine;

public class BirdBase : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public bool birdisAlive = true;

    protected virtual void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
    }

    protected virtual void Flap()
    {
        if (birdisAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }
    }

    protected virtual void Die()
    {
        birdisAlive = false;
    }
}
