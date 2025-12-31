using UnityEngine;

public class ResizedCollider : MonoBehaviour
{
    void Start()
    {
        GetComponent<BoxCollider2D>().size = GetComponent<SpriteRenderer>().size;
    }
}
