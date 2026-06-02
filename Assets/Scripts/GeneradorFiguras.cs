using System.Collections;
using UnityEngine;

public class GeneradorFiguras : MonoBehaviour
{
    [Header("Prefabs de figuras")]
    [SerializeField] private GameObject[] prefabsObstaculo;
    [SerializeField] private GameObject prefabPoder;

    [Header("Zona de aparicion")]
    [SerializeField] private float xMin = -7f;
    [SerializeField] private float xMax = 7f;
    [SerializeField] private float alturaAparicion = 6f;

    [Header("Dificultad")]
    [SerializeField] private float intervaloInicial = 1.2f;
    [SerializeField] private float intervaloMinimo = 0.35f;
    [SerializeField] private float reduccionPorFigura = 0.03f;
    [SerializeField] private float probabilidadPoder = 0.1f;

    private bool generando = false;

    private void GenerarFigura()
    {
        float x = Random.Range(xMin, xMax);
        Vector3 posicion = new Vector3(x, alturaAparicion, 0f);

        GameObject prefab;

        if (Random.value < probabilidadPoder)
        {
            prefab = prefabPoder;
        }
        else
        {
            prefab = prefabsObstaculo[Random.Range(0, prefabsObstaculo.Length)];
        }

        Instantiate(prefab, posicion, Quaternion.identity);
    }

    public void Iniciar()
    {
        if (!generando)
        {
            generando = true;
            StartCoroutine(RutinaOleadas());
        }
    }

    public void Detener()
    {
        generando = false;
        StopAllCoroutines();
    }

    private IEnumerator RutinaOleadas()
    {
        float intervalo = intervaloInicial;

        while (generando)
        {
            GenerarFigura();

            yield return new WaitForSeconds(intervalo);

            intervalo = Mathf.Max(intervaloMinimo, intervalo - reduccionPorFigura);
        }
    }
}