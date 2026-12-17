using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public Transform pivot;

    [Header("Ángulo fijo detrás de Kaya")]
    public float anguloVerticalFijo = 15f; // Inclina un poco la cámara hacia abajo para ver mejor el camino

    // Se deja vacío para que el PlayerInput no marque error si aún tiene conectado OnLook
    public void OnLook(InputAction.CallbackContext context)
    {
    }

    private void Start()
    {
        if (pivot != null)
        {
            pivot.localRotation = Quaternion.Euler(anguloVerticalFijo, 0f, 0f);
        }
    }
}
