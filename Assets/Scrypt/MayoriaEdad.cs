using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MayoriaEdad : MonoBehaviour
{
    public TMP_InputField Input_IngresoEdad;
    public TexMeshProUGUI txt_Resultado;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ShowLegalAge(){
    txt_Resultado = Input_IngresoEdad.text;
    }
}
