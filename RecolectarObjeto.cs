using UnityEngine;

public class RecolectarObjeto : MonoBehaviour
{

    public int objectValue = 1; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddScore(objectValue);

            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            Destroy(gameObject, 1f);
        }
    }
}