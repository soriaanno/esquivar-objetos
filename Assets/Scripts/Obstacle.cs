using UnityEngine;

public class Obstacle : MonoBehaviour

{
    public float velocidadCaida;
    private float minY = -5f;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(velocidadCaida*Time.deltaTime* Vector3.down);
        if(transform.position.y < minY) Destroy(gameObject);
    }
}
