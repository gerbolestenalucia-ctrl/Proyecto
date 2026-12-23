using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicio : MonoBehaviour
{
    public GameObject menuCanvas;
    public void MenuJugar()
    {
        SceneManager.LoadScene("MenuJugar");
    }
    public void Opciones()
    {
        SceneManager.LoadScene("MenuOpciones");
    }

    public void MenuPrincipal()
    {
       SceneManager.LoadScene("MenuPrincipal");
    }

    public void IrAJugar() 
    {
        SceneManager.LoadScene("Pasillo");
    }

    public void Salir()
    {
        Application.Quit();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            menuCanvas.SetActive(!menuCanvas.activeSelf);
        }
    }
}
