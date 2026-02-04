using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PrimeiroScript : MonoBehaviour
{
    public float position;
    void Start()
    {
        position = PlayerPrefs.GetFloat("POSICAO", 1);

        position++;

        PlayerPrefs.SetFloat("POSICAO", position);
    }
    
}
 