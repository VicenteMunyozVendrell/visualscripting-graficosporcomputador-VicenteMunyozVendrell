using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class WorldSpaceGradientBounds : MonoBehaviour
{
    private static readonly int BoundsMinX =
        Shader.PropertyToID("_BoundsMinX");

    private static readonly int BoundsMaxX =
        Shader.PropertyToID("_BoundsMaxX");

    private static readonly int BoundsMinY =
        Shader.PropertyToID("_BoundsMinY");

    private static readonly int BoundsMaxY =
        Shader.PropertyToID("_BoundsMaxY");

    private Renderer targetRenderer;
    private MaterialPropertyBlock propertyBlock;

    private void OnEnable()
    {
        targetRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();

        UpdateBounds();
    }

    private void LateUpdate()
    {
        UpdateBounds();
    }

    private void UpdateBounds()
    {
        if (targetRenderer == null)
            return;

        Bounds bounds = targetRenderer.bounds;

        targetRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetFloat(BoundsMinX, bounds.min.x);
        propertyBlock.SetFloat(BoundsMaxX, bounds.max.x);

        propertyBlock.SetFloat(BoundsMinY, bounds.min.y);
        propertyBlock.SetFloat(BoundsMaxY, bounds.max.y);

        targetRenderer.SetPropertyBlock(propertyBlock);
    }
}