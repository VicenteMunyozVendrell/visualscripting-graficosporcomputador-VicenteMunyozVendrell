using UnityEngine;

public class ConveyorObject : MonoBehaviour
{
    private ConveyorBelt currentBelt;

    private void Update()
    {
        if (currentBelt == null)
            return;

        transform.Translate(
            currentBelt.Direction * currentBelt.Speed * Time.deltaTime,
            Space.World);
    }

    private void OnCollisionEnter(Collision collision)
    {
        currentBelt = collision.collider.GetComponent<ConveyorBelt>();
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.GetComponent<ConveyorBelt>() == currentBelt)
            currentBelt = null;
    }
}