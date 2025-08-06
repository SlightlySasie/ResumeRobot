using UnityEngine;
using System.Collections;
using System.Runtime.CompilerServices;

public class GameManager : MonoBehaviour
{
    //Transforms
    [SerializeField] private Transform blockPrefab;
    [SerializeField] private Transform blockHolder;
    [SerializeField] private Transform basePlatform;

    //Create text for lives left (need to take out)
    [SerializeField] private TMPro.TextMeshProUGUI livesText;

    //currentblock is not moving
    private Transform currentBlock = null;

    private Vector2 blockStartPosition = new Vector2(0f, 4f);
    private Rigidbody2D currentRigidbody;

    private float blockSpeed = 8f;
    private float blockSpeedIncrement = 0.5f;
    private int blockDirection = 1;
    private float xLimit = 5;

    private float timeBetweenRounds = 1f;

    //variable to handle the game state
    private int startingLives = 3;
    private int livesRemaining;
    private bool playing = true;

    

    void Start()
    {
        //lives thing, should take out
        livesRemaining = startingLives;
        livesText.text = $"{livesRemaining}";

        //spawn new prefab block
        SpawnNewBlock();
    }

    private void Update()
    {
        //if we have a waiting block, move it left to right
        if (currentBlock && playing)
        {
            float moveAmount = Time.deltaTime * blockSpeed *blockDirection;
            currentBlock.position += new Vector3(moveAmount, 0, 0);
            //if weve gone as faras we want, reverse direction
            if (Mathf.Abs(currentBlock.position.x)> xLimit)
            {
                currentBlock.position = new Vector3(blockDirection * xLimit, currentBlock.position.y, 0);
                blockDirection = -blockDirection;
            }

            // if we press space drop the block
            if (Input.GetKeyDown(KeyCode.Space))
            {
                //stop it moving left to right
                currentBlock = null;
                // activate the rigidbody to enable gravity to drop it down
                currentRigidbody.simulated = true;
                StartCoroutine(DelayedSpawn());
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
    }

    public void RemoveLife()
    {
        livesRemaining = Mathf.Max(livesRemaining - 1, 0);
        livesText.text = $"{livesRemaining}";
        //check for end of game
        if(livesRemaining == 0)
        {
            playing = false;
        }
    }

    private IEnumerator DelayedSpawn()
    {
        yield return new WaitForSeconds(timeBetweenRounds);
        SpawnNewBlock();
    }

    private void SpawnNewBlock()
    {
        currentBlock = Instantiate(blockPrefab, blockHolder);
        currentBlock.position = blockStartPosition;
        currentBlock.GetComponent<SpriteRenderer>().color = Random.ColorHSV();
        currentRigidbody = currentBlock.GetComponent <Rigidbody2D>();

        //increase speed
        blockSpeed += blockSpeedIncrement;
    }


}
