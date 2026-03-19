using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float move;
    public float velocidad;
    private float limitX= 8.45f;
    public int vidas; 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //movimiento del bicho en horizontal

        float move = Input.GetAxis("Horizontal")*velocidad*Time.deltaTime;
        transform.Translate(move,0f,0f);

        //LIMITACION
        Vector3 posicion= transform.position;
        posicion.x = Mathf.Clamp(transform.position.x, -limitX, limitX);
        transform.position = posicion;

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Obstacle"))
        {
            Destroy(collision.gameObject);

        }
        if (vidas <= 0){
            Debug.Log("Game Over");
            Time.timeScale = 0f;
        }
        else Debug.Log($"Vidas restantes: {vidas}");
    }
}

