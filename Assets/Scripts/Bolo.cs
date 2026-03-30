using UnityEngine;
using UnityEngine.SceneManagement;

public class Bolo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool knocked = false;

    void Update()
    {
        //Caer
        if (!knocked && transform.up.y < 0.5f)
        {
            knocked = true;
            Debug.Log("Bolo derribado");
            ScoreManager.instance.AddPoint();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            Debug.Log("bola");
        }
    }
}
