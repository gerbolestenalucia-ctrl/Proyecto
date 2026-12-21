using System.Collections;
using UnityEngine;
using UnityEngine.UI; // Necesario para controlar el componente Image
using UnityEngine.SceneManagement;

public class CamaraController : MonoBehaviour
{
    public RectTransform fondoRect; // Arrastra aquí tu imagen de fondo
    public Image imagenFondo; // Arrastra aquí el mismo objeto de fondo (para cambiar su dibujo)
    public Sprite nuevoFondo; // Arrastra aquí la nueva imagen (Sprite) desde tu carpeta Assets
    
    public GameObject contenedorBotones;
    public Vector2 posicionDestino;
    public Vector3 escalaDestino = new Vector3(3f, 3f, 1f);
    public float velocidad = 2f;
    
    [Header("Tiempos de transición")]
    public float tiempoAcercamiento = 1.5f;
    public float tiempoEsperaEnNina = 1.5f;
    public string nombreEscena = "SampleScene";

    private bool hacerZoom = false;

    void Update()
    {
        if (hacerZoom && fondoRect != null)
        {
            fondoRect.anchoredPosition = Vector2.Lerp(fondoRect.anchoredPosition, posicionDestino, Time.deltaTime * velocidad);
            fondoRect.localScale = Vector3.Lerp(fondoRect.localScale, escalaDestino, Time.deltaTime * velocidad);
        }
    }

    public void IniciarAcercamiento()
    {
        if (!hacerZoom)
        {
            StartCoroutine(SecuenciaInicio());
        }
    }

    private IEnumerator SecuenciaInicio()
    {
        if (contenedorBotones != null)
            contenedorBotones.SetActive(false);

        hacerZoom = true;

        // 1. Espera mientras la cámara se acerca a la niña
        yield return new WaitForSeconds(tiempoAcercamiento);

        // 2. Cambia la imagen de fondo al llegar a la niña
        if (imagenFondo != null && nuevoFondo != null)
        {
            imagenFondo.sprite = nuevoFondo;
        }

        // 3. Se queda parado un rato mostrando la nueva imagen
        yield return new WaitForSeconds(tiempoEsperaEnNina);

        // 4. Carga la escena del juego
        SceneManager.LoadScene(nombreEscena);
    }
}
