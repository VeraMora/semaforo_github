using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    //Bloque de variables
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine miCorrutina;

    //corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarRojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        yield return new WaitForSeconds(2.5f);
        //Cambio el flag para poder volcer a entrar a la condición
        flag = false;
        RotarAutomatico();
    }
    //funcion que llama a la corrutina
    public void RotarAutomatico()
    {
        //compruebo el flag
        if (flag == false)
        { //cambio el flag para evitar entradas repetidas
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());

        }
    }
    public void DetenerUnaCorrutina()
    {
        //Detiene la corrutina que le he especifivado, en este caso miCorrutina
        StopCoroutine(miCorrutina);
        //Buena practica
        miCorrutina = null;
    }
    public void CambiarRojo()
    {
        //Enciende el indice = del array de bloques, que es el rojo
        BloquesColores[0].SetActive(true);
        //Agago los indices 1 y2 del array del de bloque, que son el amarillo y el verde
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarAmarillo()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarVerde()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);
    }
}
    

     

