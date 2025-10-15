using UnityEngine;
using System.Collections.Generic; 

public class blalala : MonoBehaviour
{        
    List<string> animals = new List<string>
        { "скелет", "гобля" };
    void Start()
    {
        foreach (string animal in animals) 
        {
            Debug.Log("Враг обнаружен, " + animal);
        }
    }
}