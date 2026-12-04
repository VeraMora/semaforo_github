using UnityEngine;

public class abrir_panel : MonoBehaviour
{
    //Bloque de variables
    public bool estaEncendido = false;//= significa asignación (minuscula)
    public GameObject panelOpciones;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Me aseguro de que las variables empizzan en el estado que deverian.
        estaEncendido = false;
        panelOpciones.SetActive(false);
    }

    public void Funcion_Abrir_Paneles()
    {
        if(estaEncendido == false) //==significa comparación
        {
            estaEncendido = true; // Cambio el valor del booleano a true
            Debug.Log("onomatopeya abierto");
            //encender panel
            panelOpciones.SetActive(true);
        }
        else // entra cuando no se cumple la condicion del if
        {
            estaEncendido = false;
            Debug.Log("parangarinicutirinicuaro cerrado");
            //apagar panel
            panelOpciones.SetActive(false);
        }
    }

}
