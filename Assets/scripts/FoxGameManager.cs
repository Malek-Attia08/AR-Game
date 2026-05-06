// using UnityEngine;
// using TMPro;

// public class FoxGameManager : MonoBehaviour
// {
//     public GameObject foodPrefab;
//     public TextMeshProUGUI scoreText;
//     private int score = 0;
//     private GameObject currentFood; // Tracks the active sphere
//     public GameObject startButton;

//     public TextMeshProUGUI timerText;
//     public GameObject gameOverText;
    
//     private float timeRemaining = 30f;
//     private bool isGameRunning = false;
//     private AudioSource backgroundMusic;


//     void Update()
//     {
//         if (isGameRunning)
//         {
//             if (timeRemaining > 0)
//             {
//                 timeRemaining -= Time.deltaTime;
//                 DisplayTime(timeRemaining);
//             }
//             else
//             {
//                 EndGame();
//             }
//         }
//     }

//     // Called by your "Start Game" Button
//     // public void StartGame()
//     // {
//     //     score = 0;
//     //     if (scoreText != null) scoreText.text = "Score : 0";
//     //     SpawnFood();
//     //     if(startButton!= null)
//     //     {
//     //         startButton.SetActive(false); // Hides the button once the game begins
//     //     }
//     // }

    


//     public void StartGame()
//     {
//         score = 0;
//         timeRemaining = 30f;
//         isGameRunning = true;
        
//         if (scoreText != null) scoreText.text = "Score : 0";
//         if (gameOverText != null) gameOverText.SetActive(false);
        
//         SpawnFood();
        
//         if(startButton != null) startButton.SetActive(false);
//     }

//     void DisplayTime(float timeToDisplay)
//     {
//         float minutes = Mathf.FloorToInt(timeToDisplay / 60); 
//         float seconds = Mathf.FloorToInt(timeToDisplay % 60);
//         timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
//     }

//     public void OnEatButtonPressed()
// {
//     GameObject fox = GameObject.FindWithTag("Player");
    
//     // We search for food by tag since we destroyed the reference
//     GameObject food = GameObject.FindWithTag("Food");

//     if (fox != null && food != null)
//     {
//         float distance = Vector3.Distance(fox.transform.position, food.transform.position);
        
//         // 0.25f is a good "sweet spot" for AR collisions
//         if (distance < 0.25f) 
//         {
//             // 1. Tell fox to animate
//             fox.GetComponent<foxController>().PlayEatAnimation();
            
//             // 2. Cleanup and Score
//             Destroy(food);
//             AddScore();
            
//             // 3. Wait 1 second then spawn new food
//             Invoke("SpawnFood", 1.0f); 
//         }
//     }
// }

//     void EndGame()
// {
//     isGameRunning = false;
//     timeRemaining = 0;
//     timerText.text = "00:00"; // Clean up the timer display
    
//     if (gameOverText != null) gameOverText.SetActive(true);
    
//     GameObject fox = GameObject.FindWithTag("Player");
//     if (fox != null) 
//     {
//         // 1. Stop movement
//         fox.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        
//         // 2. Play the Jump Animation
//         fox.GetComponent<foxController>().PlayJumpAnimation();
        
//         // 3. Disable controls so player can't move after game over
//         fox.GetComponent<foxController>().enabled = false; 
//     }
    
//     if(startButton != null) startButton.SetActive(true);
// }

//     public void SpawnFood()
// {
//     GameObject fox = GameObject.FindWithTag("Player");
    
//     // Use a fresh search for food to prevent double-spawning
//     if (fox != null && GameObject.FindWithTag("Food") == null)
//     {
//         // keeps it in a 45-degree cone in front of the fox so it stays on screen
//         float randomDist = Random.Range(0.3f, 0.5f);
//         Vector3 spawnPos = fox.transform.position + (fox.transform.forward * randomDist);
        
//         // Ensure it stays on the plane height
//         spawnPos.y = fox.transform.position.y;

//         currentFood = Instantiate(foodPrefab, spawnPos, Quaternion.identity);
//         currentFood.tag = "Food";
//         currentFood.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        
//         // Add a Sphere Collider if the prefab doesn't have one
//         if (currentFood.GetComponent<Collider>() == null) {
//             currentFood.AddComponent<SphereCollider>().isTrigger = true;
//         }
//     }
// }
//     public void AddScore()
//     {
//         score++;
//         if (scoreText != null) scoreText.text = "Score : " + score;
//     }
// }







using UnityEngine;
using TMPro;

public class FoxGameManager : MonoBehaviour
{
    public GameObject foodPrefab;
    public TextMeshProUGUI scoreText;
    private int score = 0;
    private GameObject currentFood; // Tracks the active sphere
    public GameObject startButton;

    public TextMeshProUGUI timerText;
    public GameObject gameOverText;
    
    private float timeRemaining = 30f;
    private bool isGameRunning = false;
    private AudioSource backgroundMusic;

    // ADDED: Initialize the AudioSource component
    void Awake()
    {
        backgroundMusic = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isGameRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);
            }
            else
            {
                EndGame();
            }
        }
    }

    public void StartGame()
    {
        score = 0;
        timeRemaining = 30f;
        isGameRunning = true;
        
        if (scoreText != null) scoreText.text = "Score : 0";
        if (gameOverText != null) gameOverText.SetActive(false);

        // ADDED: Start the music when the button is pressed
        if (backgroundMusic != null)
        {
            backgroundMusic.Play();
        }
        
        SpawnFood();
        
        if(startButton != null) startButton.SetActive(false);
    }



    void DisplayTime(float timeToDisplay)
    {
        float minutes = Mathf.FloorToInt(timeToDisplay / 60); 
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void OnEatButtonPressed()
    {
        GameObject fox = GameObject.FindWithTag("Player");
        GameObject food = GameObject.FindWithTag("Food");

        if (fox != null && food != null)
        {
            float distance = Vector3.Distance(fox.transform.position, food.transform.position);
            
            if (distance < 0.25f) 
            {
                fox.GetComponent<foxController>().PlayEatAnimation();
                Destroy(food);
                AddScore();
                Invoke("SpawnFood", 1.0f); 
            }
        }
    }

    void EndGame()

    {

        isGameRunning = false;

        timeRemaining = 0;

        timerText.text = "00:00"; // Clean up the timer display

       

        // ADDED: Stop the music when the game ends

        if (backgroundMusic != null)

        {

            backgroundMusic.Stop();

        }



        if (gameOverText != null) gameOverText.SetActive(true);

       

        GameObject fox = GameObject.FindWithTag("Player");

        if (fox != null)

        {

            fox.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;

            fox.GetComponent<foxController>().PlayJumpAnimation();

            fox.GetComponent<foxController>().enabled = false;

        }

       

        if(startButton != null) startButton.SetActive(true);

    }



    public void SpawnFood()
    {
        GameObject fox = GameObject.FindWithTag("Player");
        
        if (fox != null && GameObject.FindWithTag("Food") == null)
        {
            float randomDist = Random.Range(0.3f, 0.5f);
            Vector3 spawnPos = fox.transform.position + (fox.transform.forward * randomDist);
            
            spawnPos.y = fox.transform.position.y;

            currentFood = Instantiate(foodPrefab, spawnPos, Quaternion.identity);
            currentFood.tag = "Food";
            currentFood.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            
            if (currentFood.GetComponent<Collider>() == null) {
                currentFood.AddComponent<SphereCollider>().isTrigger = true;
            }
        }
    }

    public void AddScore()
    {
        score++;
        if (scoreText != null) scoreText.text = "Score : " + score;
    }
}