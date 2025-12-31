using UnityEngine;

public class Clock : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            FindAnyObjectByType<GameManager>().AddTime(10f);
            gameObject.SetActive(false);
        }
    }
}
