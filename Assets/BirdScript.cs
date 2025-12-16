using UnityEngine;

public class BirdScript : BirdBase
{
    public LogicScript logic;

    protected override void Start()
    {
        base.Start();
        gameObject.name = "birb";
        logic = GameObject.FindGameObjectWithTag("Logic")
                          .GetComponent<LogicScript>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdisAlive)
        {
            Flap();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Die();
        logic.gameOver();
    }
}
