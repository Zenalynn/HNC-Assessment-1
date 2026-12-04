using UnityEngine;

public class BallScript : MonoBehaviour
{
    [SerializeField] Vector2 startSpeed = new Vector2(15, 15);
    [SerializeField] float topBoundary = 4.0f;
    [SerializeField] float bottomBoundary = -4.0f;
    [SerializeField] float leftBoundary = -8.0f;
    [SerializeField] float rightBoundary = 8.0f;
    [SerializeField] AudioClip hitSound;
    [SerializeField] AudioClip scoreSound;

    ///////////////////////////////////////////////////////////////////////////
    // TODO: Here, declare variables that will be used to store:
    [SerializeField] int PlayerOneScore = 0;// player 1's score
    [SerializeField] int PlayerTwoScore = 0;// player 2's score
    Rigidbody2D BallBody; // reference to the ball's RigidBody
    AudioSource BallAudio; // reference to the ball's AudioSource
    AudioClip BallHitSound;
    AudioClip BallScoreSound;

    // refer to the class diagram for details
    ///////////////////////////////////////////////////////////////////////////


    private void OnGUI()
    {
        Texture ballSprite = GetComponent<SpriteRenderer>().sprite.texture;

        ///////////////////////////////////////////////////////////////////////////
        // TODO: Use iteration to draw one 'ballSprite' as many times
        // as player1 has points.
        ///////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////
        // TODO: Use iteration to draw one 'ballSprite' as many times
        // as player2 has points.
        //////////// ///////////////////////////////////////////////////////////////
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        BallAudio.PlayOneShot(hitSound);

        ///////////////////////////////////////////////////////////////////////////
        // TODO: Play 'hitsound' through the soundSource. DONE
        ///////////////////////////////////////////////////////////////////////////
    }

    private void SpawnBall(int DirectionMult)
    {
        BallBody.transform.position = new Vector2(0, 0);
        BallBody.linearVelocity = startSpeed * DirectionMult;


    }
    // Start is called before the first frame update
    void Start()
    {
        ///////////////////////////////////////////////////////////////////////////
        // TODO:
        
        BallBody = GetComponent<Rigidbody2D>();//   Gets RigidBody2D component for assignment.
        BallAudio = GetComponent<AudioSource>();//  gets audio component for assignment. 
        SpawnBall(1);//   Call the 'SpawnBall' function that you will need to write, **WITH A PARAMETER** so it moves right
        ///////////////////////////////////////////////////////////////////////////
    }

    ///////////////////////////////////////////////////////////////////////////
    // TODO: Create a method called 'SpawnBall' **WITH A PARAMETER**
    // The parameter should be an integer which we expect to contain +1 or -1
    // The code in the method should not actually spawn a new ball, but instead
    // should position the existing ball at 0,0,0.
    // Also, assign a velocity to the rigidBody, based on the parameter supplied.
    // ---Refer to the class diagram for details
    ///////////////////////////////////////////////////////////////////////////


    // Update is called once per frame
    void Update()
    {
        ///////////////////////////////////////////////////////////////////////////
        // TODO: Use if statements to:
        // 1 make the ball start moving downward when it hits the top boundary
        // 2 make the ball start moving upward when it hits the bottom boundary
        // 3 gain points, play 'scoreSound', and call the SpawnBall method, when
        //   hitting left or right boundary.  (Pass 1 or -1 as the argument)
        // 4 Destroy the rigidbody if either player scores 5 or more.
        ///////////////////////////////////////////////////////////////////////////
    }
}
