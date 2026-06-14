using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    public Camera mainCamera;

    void Update()
    {
        AimToMouse();
    }

    void AimToMouse()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        float rayDistance;

        if (groundPlane.Raycast(ray, out rayDistance))
        {
            Vector3 targetPoint = ray.GetPoint(rayDistance);

            Vector3 direction = targetPoint - transform.position;
            direction.y = 0f;

            if (direction.magnitude > 0.1f)
            {
                transform.forward = direction.normalized;
            }
        }
    }
}