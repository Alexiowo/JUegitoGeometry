using System.Collections;
using UnityEngine;

public class Jugador : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 8f;
    [SerializeField] private float limiteX = 7f;

    [Header("Dano y escudo")]
    [SerializeField] private int parpadeos = 4;
    [SerializeField] private float intervaloParpadeo = 0.1f;
    [SerializeField] private float duracionEscudo = 4f;
    [SerializeField] private Color colorEscudo = Color.magenta;

    private SpriteRenderer sr;
    private Color colorNormal;
    private bool escudoActivo = false;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        colorNormal = sr.color;
    }

    private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");

        Vector3 pos = transform.position;
        pos.x += h * velocidad * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -limiteX, limiteX);

        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Poder"))
        {
            Destroy(otro.gameObject);
            StartCoroutine(RutinaEscudo(duracionEscudo));
        }
        else if (otro.CompareTag("Obstaculo"))
        {
            Destroy(otro.gameObject);

            if (escudoActivo) return;

            GestorJuego.instancia.PerderVida();
            StartCoroutine(RutinaDestello());
        }
    }

    private IEnumerator RutinaDestello()
    {
        for (int i = 0; i < parpadeos; i++)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(intervaloParpadeo);

            sr.color = colorNormal;
            yield return new WaitForSeconds(intervaloParpadeo);
        }

        sr.color = colorNormal;
    }
    private IEnumerator RutinaEscudo(float duracion)
    {
        escudoActivo = true;

        sr.color = new Color(1f, 0f, 1f); // Fucsia

        yield return new WaitForSeconds(duracion);

        sr.color = colorNormal;
        escudoActivo = false;
    }
}