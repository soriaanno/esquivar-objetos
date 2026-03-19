using System.Threading;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float minIntervalo = 0.5f;
    public float maxIntervalo = 3f;
    private float proximoIntervalo;
    private float timer = 0f;
    private float posicionXObstaculos;
    public float limiteX= 8.45f;
    private float posicionYObstaculos = 10f;
    public GameObject [] prefabObstaculo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        proximoIntervalo= Random.Range(minIntervalo, maxIntervalo);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= proximoIntervalo)
        {
            posicionXObstaculos = Random.Range(-limiteX, limiteX);
            Vector3 posicionObstaculos= new Vector3(posicionXObstaculos, posicionYObstaculos, 0f);
            int randomIndex = Random.Range(0, prefabObstaculo.Length);
            Instantiate(prefabObstaculo[randomIndex], posicionObstaculos, Quaternion.identity);
            timer= 0f;
            proximoIntervalo= Random.Range(minIntervalo, maxIntervalo);
        }
    }
}
//mejoras
//añadir mas obstaculos
//dificultad progresiva (aumentar velocidad de caida y cantidad obstaculos)
//añadir puntuacion
//altura
