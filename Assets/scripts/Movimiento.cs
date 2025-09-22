using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class    MovimientoCamara : MonoBehaviour
{
    [SerializeField]
    private Transform pivot;
    [SerializeField]
    private float velocidadCamara = 100;
    [SerializeField]
    private float sensibilidad = 150;

    private float mouseX;
    private float mouseY;
    private float rotacionY = 0;
    private float rotacionX = 0;

    private void Start()
    {
        Vector3 rot = transform.localRotation.eulerAngles;
        rotacionY = rot.y;
        rotacionX = rot.x;
    }

    private void Update()
    {
        mouseX = Input.GetAxis("Mouse X");
        mouseY = Input.GetAxis("Mouse Y");

        rotacionY += mouseX * sensibilidad * Time.deltaTime;
        rotacionX -= mouseY * sensibilidad * Time.deltaTime;

        rotacionX = Mathf.Clamp(rotacionX, -60, 60);
        transform.rotation = Quaternion.Euler(rotacionX, rotacionY, 0);
    }

    private void LateUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, pivot.position, velocidadCamara * Time.deltaTime);
    }
}