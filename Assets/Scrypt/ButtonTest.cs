using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonTest : MonoBehaviour
{
    public float num1;
    public float num2;
    float resultado;
    // Start is called before the first frame update


    // Update is called once per frame
    void Update()
    {
    
    }

    public void mate(){
       resultado = num1 +num2;
        Debug.Log("El resultado es " + resultado);
    }
}
