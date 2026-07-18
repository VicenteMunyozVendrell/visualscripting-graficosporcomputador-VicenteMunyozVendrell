using UnityEngine;

public class DesplazamientoPorCinta : MonoBehaviour
{
    public float Speed = 0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * Speed *  Time.deltaTime);
    }
}
