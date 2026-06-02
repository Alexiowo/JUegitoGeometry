using System.Collections;
using UnityEngine;
using TMPro;

public class GestorJuego : MonoBehaviour
{
    public static GestorJuego instancia;

    [Header("Referencias")]
    [SerializeField] private GeneradorFiguras generador;
    [SerializeField] private TextMeshProUGUI textoMensaje;
    [SerializeField] private TextMeshProUGUI textoVidas;
    [SerializeField] private GameObject panelGameOver;

    [Header("Configuracion")]
    [SerializeField] private int vidasIniciales = 3;

    private int vidas;
    private bool juegoActivo = false;

    private void Awake()
    {
        instancia = this;
    }

    private void Start()
    {
        vidas = vidasIniciales;
        juegoActivo = false;

        textoMensaje.text = "";
        textoVidas.text = "";

        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        StartCoroutine(RutinaCuentaRegresiva());
    }

    public void PerderVida()
    {
        if (!juegoActivo) return;

        vidas--;

        if (vidas <= 0)
        {
            vidas = 0;
            ActualizarVidas();
            GameOver();
            return;
        }

        ActualizarVidas();
    }

    private void ActualizarVidas()
    {
        textoVidas.text = "Vidas: " + vidas;
    }

    private void GameOver()
    {
        juegoActivo = false;

        if (generador != null)
            generador.Detener();

        textoMensaje.text = "";

        if (panelGameOver != null)
            panelGameOver.SetActive(true);
    }

    private IEnumerator RutinaCuentaRegresiva()
    {
        textoMensaje.text = "3";
        yield return new WaitForSeconds(1f);

        textoMensaje.text = "2";
        yield return new WaitForSeconds(1f);

        textoMensaje.text = "1";
        yield return new WaitForSeconds(1f);

        textoMensaje.text = "¡YA!";
        yield return new WaitForSeconds(1f);

        textoMensaje.text = "";

        ActualizarVidas(); // aquí recién aparece Vidas: 3

        juegoActivo = true;
        generador.Iniciar();
    }
}