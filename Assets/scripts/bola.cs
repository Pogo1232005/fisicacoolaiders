using UnityEngine;

public class bola : MonoBehaviour
{

    public float fuerza = 10f;
    public int puntosTrayectoria = 30;
    public float tiempoEntrePuntos = 0.1f;

    private Rigidbody rb;
    private LineRenderer line;
    private Vector3 posicionInicial;
    private bool lanzada = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        posicionInicial = transform.position;
        line = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!lanzada)//trayectoria de la bola 
        {
            DibujarTrayectoria();
        }
        // se acciona con el espacio 
        if (Input.GetKeyDown(KeyCode.Space) && !lanzada)
        {
            rb.AddForce(transform.forward * fuerza, ForceMode.Impulse);
            lanzada = true;
            line.positionCount = 0; // ocultar línea al lanzar
        }

        if (transform.position.y < -2f)
        {
            Reiniciar();
        }
        float rotacion = Input.GetAxis("Horizontal") * 100f * Time.deltaTime;
        transform.Rotate(0, rotacion, 0);
    }


    void DibujarTrayectoria() // dibuja la terayectoria de la bola 
    {
        line.positionCount = puntosTrayectoria;

        Vector3 posicion = transform.position;
        Vector3 direccion = transform.forward;

        for (int i = 0; i < puntosTrayectoria; i++)
        {
            float t = i * tiempoEntrePuntos;

            Vector3 punto = posicion + direccion * fuerza * t;

            line.SetPosition(i, punto);
        }
    }

    void Reiniciar()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = posicionInicial;
        lanzada = false;
    }
}

