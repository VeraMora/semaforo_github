using UnityEngine;
using UnityEngine.SceneManagement;

public class cambiar_de_escenas : MonoBehaviour
{
    
    public void Ir_Menu()
    {
        SceneManager.LoadScene("Gameplay");
    }
}
