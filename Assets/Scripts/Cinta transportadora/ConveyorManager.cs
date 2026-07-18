using UnityEngine;
using UnityEngine.UI;

public class ConveyorManager : MonoBehaviour
{
    [SerializeField] private Slider speedSlider;

    [SerializeField]
    [Tooltip("Velocidad a la que las cintas alcanzan el valor del slider.")]
    private float acceleration = 4f;

    private float targetSpeed;
    private float currentSpeed;

    private void Start()
    {
        speedSlider.minValue = -2f;
        speedSlider.maxValue = 2f;
        speedSlider.value = 0f;

        targetSpeed = 0f;
        currentSpeed = 0f;

        speedSlider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void Update()
    {
        // Suaviza el cambio de velocidad
        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            acceleration * Time.deltaTime);

        // Actualiza todas las cintas
        foreach (ConveyorBelt belt in ConveyorBelt.AllBelts)
        {
            belt.Speed = currentSpeed;
        }
    }

    private void OnSliderValueChanged(float value)
    {
        targetSpeed = value;
    }
}