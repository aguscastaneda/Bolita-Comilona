using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text objetosRecolectadosText;
    private int objetosRecolectadosNumber;

    public TMP_Text objetosRecolectadosTextTotales;
    private int objetosRecolectadosNumberTotales;

    void Start()
    {
        objetosRecolectadosNumberTotales = FindObjectsOfType<objetoColectible>().Length;
        objetosRecolectadosTextTotales.text = objetosRecolectadosNumberTotales.ToString();
        objetosRecolectadosText.text = objetosRecolectadosNumber.ToString();
    }

    void Update()
    {
        if (FindObjectsOfType<objetoColectible>().Length <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void addObjeto()
    {
        objetosRecolectadosNumber++;
        objetosRecolectadosText.text = objetosRecolectadosNumber.ToString();
    }
}