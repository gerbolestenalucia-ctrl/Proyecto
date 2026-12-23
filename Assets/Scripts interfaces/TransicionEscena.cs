using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransicionEscena : MonoBehaviour
{
    public CanvasGroup disolverCanvasGroup;
    public float tiempoDisolver;


    // Start is called before the first frame update
    void Start()
    {
        DisolverEntrada();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void DisolverEntrada()
    {
        LeanTween.alphaCanvas(disolverCanvasGroup, 0f, tiempoDisolver).setOnComplete(() =>
        {
            disolverCanvasGroup.blocksRaycasts = false;
            disolverCanvasGroup.interactable = false;
        });
    }
}
