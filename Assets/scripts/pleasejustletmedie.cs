using UnityEngine;

public class pleasejustletmedie : MonoBehaviour
{
    private int hp = 100;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q)) hp = Mathf.Max(0, hp - 10);
        if (Input.GetKeyDown(KeyCode.H)) hp = Mathf.Min(100, hp + 10);
    }
}