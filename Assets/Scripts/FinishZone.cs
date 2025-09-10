using UnityEngine;

public class FinishZone : MonoBehaviour
{
    public Transform player; 
    public float FinishRange = 1f; 
    public GameObject WinUI; 

    private void Start()
    {
        if (WinUI != null)
            WinUI.SetActive(false); 
    }

    private void Update()
    {
        if (player == null || WinUI == null) return;

        float distance = Vector3.Distance(player.position, transform.position);

        if (distance < FinishRange)
        {
            WinUI.SetActive(true);
        }
    }
}
