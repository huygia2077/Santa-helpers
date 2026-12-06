using UnityEngine;
using UnityEngine.InputSystem;

public class Calculator
{
    private static Camera mainCamera;

    public static Vector3 GetMousePos()
    {
        if (Mouse.current == null) return Vector3.zero;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        Vector2 mouseScreenPos2D = Mouse.current.position.ReadValue();
        Vector3 mouseScreenPos = new Vector3(mouseScreenPos2D.x, mouseScreenPos2D.y, -mainCamera.transform.position.z);

        Vector3 worldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        worldPos.z = 0f;

        return worldPos;
    }

    public static bool IsInsideCircle(Vector3 center, float radius, Vector3 point)
    {
        return ((Vector2)(point - center)).sqrMagnitude <= radius * radius;
    }
}
