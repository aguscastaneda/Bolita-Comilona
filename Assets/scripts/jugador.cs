using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class jugador : MonoBehaviour
{
    public float velocidad = 15f;
    public float rotacionVelocidad = 100f;

    private Rigidbody rb;
    private Transform camaraTransform;
    private CharacterController controlador;
    private GameObject camara;

    void Start()
    {
        controlador = GetComponent<CharacterController>();
        camara = GameObject.FindGameObjectWithTag("MainCamera");
        rb = GetComponent<Rigidbody>();
        camaraTransform = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Movimiento();

    }
    void Movimiento()
    {
        float movimientoHorizontal = Input.GetAxis("Horizontal");
        float movimientoVertical = Input.GetAxis("Vertical");
        Vector3 movimiento = new Vector3(movimientoHorizontal, 0, movimientoVertical);
        movimiento = camaraTransform.TransformDirection(movimiento);
        movimiento.y = 0;
        rb.velocity = movimiento * velocidad;


        float rotacionY = Input.GetAxis("Mouse X");
        transform.Rotate(new Vector3(0, rotacionY * Time.deltaTime * rotacionVelocidad, 0));

    }

}
