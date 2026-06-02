using System.Collections;
using UnityEngine;

public class Figura : MonoBehaviour
{
    [SerializeField] private float velocidadCaida = 3f;
    [SerializeField] private float duracionAparicion = 0.3f;

    private float limiteInferior = -6f;

    private void Start()
    {
        StartCoroutine(RutinaAparicion());
    }

    private void Update()
    {
        transform.Translate(Vector3.down * velocidadCaida * Time.deltaTime);

        if (transform.position.y < limiteInferior)
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator RutinaAparicion()
    {
        Vector3 escalaFinal = transform.localScale;
        transform.localScale = Vector3.zero;

        float t = 0f;

        while (t < duracionAparicion)
        {
            t += Time.deltaTime;

            transform.localScale =
                Vector3.Lerp(Vector3.zero, escalaFinal, t / duracionAparicion);

            yield return null;
        }

        transform.localScale = escalaFinal;
    }
}