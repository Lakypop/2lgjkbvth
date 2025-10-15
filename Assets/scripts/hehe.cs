using UnityEngine;

public class hehe : MonoBehaviour

{
     private bool isCounting = false;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && !isCounting)
        {
            StartCountdown();
        }
    }
    
    void StartCountdown()
    {
        isCounting = true;
        Debug.Log("Старт");
        for (int i = 5; i >= 1; i--)
        {
            Debug.Log(i);
        }
        Debug.Log("Конец");
        isCounting = false;
    }
}

