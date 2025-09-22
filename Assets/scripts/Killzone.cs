using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Killzone : MonoBehaviour
{
    [SerializeField] private AudioClip morir;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            ControladorSonido.Instance.EjecutarSonido(morir);
        }
    }
}
