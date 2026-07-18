using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ConveyorBelt : MonoBehaviour
{
    public float Speed = 0f;
    public static readonly List<ConveyorBelt> AllBelts = new();

    [SerializeField] private string shaderProperty = "_Speed";

    private Renderer rend;
    private MaterialPropertyBlock block;
    private int shaderID;

    private void OnEnable()
    {
        AllBelts.Add(this);
    }

    private void OnDisable()
    {
        AllBelts.Remove(this);
    }

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();
        shaderID = Shader.PropertyToID(shaderProperty);
    }

    private void Update()
    {
        rend.GetPropertyBlock(block);
        block.SetFloat(shaderID, Speed);
        rend.SetPropertyBlock(block);
    }

    public Vector3 Direction => transform.forward;
}