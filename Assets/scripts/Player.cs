using UnityEngine;

public class Player : MonoBehaviour
{
    private bool isWaiting = true;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {

            Debug.Log("Прыжок!");
            isWaiting = true;
        }
        else if (isWaiting)
        {

            Debug.Log("Ожидание...");
            isWaiting = false;
        }
    }
}
