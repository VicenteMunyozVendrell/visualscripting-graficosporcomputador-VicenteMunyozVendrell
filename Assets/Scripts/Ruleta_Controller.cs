using UnityEngine;

public class SetShaderSpeed : MonoBehaviour
{
    public Renderer targetRenderer;
    public float speed = 2f;

    void Awake()
    {
        targetRenderer = GetComponent<Renderer>();  
    }
    void Update()
    {
        targetRenderer.material.SetFloat("_Speed", speed);
    }
}
