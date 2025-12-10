using UnityEngine;

public class BallCreator : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform centerPoint;
    public float spawnInterval = 0.5f;
    
    private float timer;
    private bool spawningOn = false;   // ← switch

    void Update()
    {
        if (!spawningOn) return;
        
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;

            GameObject ball = Instantiate(ballPrefab, transform.position, Quaternion.identity);
            
            WhiteBallPusher white = ball.GetComponent<WhiteBallPusher>();
            if (white != null)
            {
                white.backPoint = centerPoint; // reutilizamos centerPoint como "backPoint" o pones otro Transform
            }

            // Asignar el centerPoint al FistPusher de la pelota
            FistPusher pusher = ball.GetComponent<FistPusher>();
            if (pusher != null)
            {
                pusher.centerPoint = centerPoint;
            }
        }
    }
    
    // Llamados desde la FSM
    public void StartSpawning()
    {
        timer = 0f;
        spawningOn = true;
    }

    public void StopSpawning()
    {
        spawningOn = false;
    }
}
