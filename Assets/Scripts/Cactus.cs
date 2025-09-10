using UnityEngine;
using UnityEngine.SceneManagement;

public class Cactus : MonoBehaviour
{
    public Transform target;
    public float WarningRange;
    public float DeathRange;
    public bool Win;
    public float ShakeIntensity = 20f;

    private Vector3 originalPos;
    private Renderer rend;
    private Color originalColor;



    private void Start()
    {
        originalPos = transform.position;
        rend = GetComponent<Renderer>();
        if (rend != null)
        originalColor = rend.material.color;
    }

    private void Update()
    {
        if (target != null)
        {
            transform.position = originalPos;

            float distance = Vector3.Distance(target.position, transform.position);
           

            if (DeathRange > distance)
            {
                Debug.Log("You lost :<");
                TriggerCondition(Win);
                RestartScene();
            }

            else if (WarningRange > distance)
            {
                Shake();
                TurnRed();
                Debug.Log("Cactus! Don't get too close.");
            } 

            else
            {
                ResetColor();
            }


        }


    }

    private void Shake()
    {
        Vector3 newVector = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0);
        transform.position += newVector * Time.deltaTime * ShakeIntensity;
    }

    private void TriggerCondition(bool win = false)
    {
     
    }

    private void TurnRed()
    {
        if (rend != null)
            rend.material.color = Color.red;
    }

    private void ResetColor()
    {
        if (rend != null)
        rend.material.color = originalColor;
    }

    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
