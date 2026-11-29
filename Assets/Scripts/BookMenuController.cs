using System.Collections.Generic;
using UnityEngine;

public class BookMenuController : MonoBehaviour
{
    [Tooltip("Arrastra aqu� TODOS los paneles que pueden aparecer a la derecha")]
    [SerializeField] private List<GameObject> paginasDerecha;

    public void MostrarPagina(GameObject paginaAEncender)
    {
        // Apaga todas las p�ginas registradas excepto la que acabas de pedir
        foreach (GameObject pagina in paginasDerecha)
        {
            if (pagina != null)
            {
                SoundManager.Instance.PlaySFX("click");
                pagina.SetActive(pagina == paginaAEncender);
            }
        }
    }

    public void CerrarTodasLasPaginas()
    {
        foreach (GameObject pagina in paginasDerecha)
        {
            if (pagina != null)
            {
                pagina.SetActive(false);
            }
        }
    }
    
    public static void SetMasterVolume(float value)
    {
        SoundManager.SetMasterVolume(value);
    }

    public  void SetMusicVolume(float value)
    {
        SoundManager.Instance.SetMusicVolume(value);
    }

    public  void SetSFXVolume(float value)
    {
        SoundManager.Instance.SetSFXVolume(value);
    }
}