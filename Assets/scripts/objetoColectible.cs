using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class objetoColectible : MonoBehaviour
{
    [SerializeField] private AudioClip colectar;
    private GameManager gameManager;

    private void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            if (gameManager != null)
            {
                gameManager.addObjeto();
            }
            ControladorSonido.Instance.EjecutarSonido(colectar);
            Destroy(gameObject);
        }
    }
}
