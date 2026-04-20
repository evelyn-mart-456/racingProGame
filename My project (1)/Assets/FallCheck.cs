using UnityEngine;

public class FallCheck : MonoBehaviour
{
    public float fallLimit = -1f;

    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        Debug.Log("Game Over - Player fell!");

        GameManager.Instance.TriggerGameOver();
    }
}
