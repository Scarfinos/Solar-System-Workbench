using UnityEngine;
using Unity.XR.CoreUtils;

public class XRFocusService
{
    private XROrigin xrOrigin;
    private float focusDistance;

    public XRFocusService(XROrigin xrOrigin, float focusDistance)
    {
        this.xrOrigin = xrOrigin;
        this.focusDistance = focusDistance;
    }

    public void MoveRigToPlanet(PlanetView planet)
    {
        Vector3 planetPos = planet.GetPosition();

        Camera cam = xrOrigin.Camera;
        Vector3 cameraPos = cam.transform.position;
        Vector3 rigPos = xrOrigin.transform.position;
        Vector3 cameraOffset = cameraPos - rigPos;

        Vector3 direction = (planetPos - cameraPos).normalized;
        Vector3 targetCameraPos = planetPos - direction * focusDistance;
        Vector3 targetRigPos = targetCameraPos - cameraOffset;

        xrOrigin.transform.position = targetRigPos;

        Vector3 lookDirection = planetPos - cam.transform.position;
        lookDirection.y = 0;
        if (lookDirection.sqrMagnitude > 0.001f)
            xrOrigin.transform.rotation = Quaternion.LookRotation(lookDirection);
    }

    public void PlacePanelInFrontOfCamera(Transform panelTransform, float distanceFromCamera = 1.5f)
    {
        Camera cam = xrOrigin.Camera;
        panelTransform.position = cam.transform.position + cam.transform.forward * distanceFromCamera;
        panelTransform.rotation = Quaternion.LookRotation(cam.transform.forward);
    }
}