using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] Animator platformAnim;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GetComponent<Animator>().Play("CheckPointGotFlag");
            platformAnim.Play("PutPlatform");
        }
    }
}
