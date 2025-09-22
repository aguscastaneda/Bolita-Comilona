using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamaraColision : MonoBehaviour
{
    private float minDistancia = 1.0f;
    private float maxDistancia = 4.5f;
    private float suavidad = 10;
    private float distancia;
    Vector3 direccion;

    private void Start()
    {
        direccion = transform.localPosition.normalized;
        distancia = transform.localPosition.magnitude;
    }

    void Update()
    {
        Vector3 posDeCamara = transform.parent.TransformPoint(direccion * maxDistancia);
        RaycastHit hit;

        if (Physics.Linecast(transform.parent.position, posDeCamara, out hit))
        {
            distancia = Mathf.Clamp(hit.distance * 0.85f, minDistancia, maxDistancia);
        }
        else
        {
            distancia = maxDistancia;
        }

        transform.localPosition = Vector3.Lerp(transform.localPosition, direccion * distancia, suavidad * Time.deltaTime);
    }
}