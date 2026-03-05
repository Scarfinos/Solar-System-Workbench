using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class HandleInteraction : MonoBehaviour
{
    public XRGrabInteractable grab;
    public HandleSystemController controller;
    private Vector3 startPos;

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnDisable()
    {
        grab.selectExited.RemoveListener(OnRelease);
        grab.selectEntered.RemoveListener(OnGrab);
    }

    void OnGrab(SelectEnterEventArgs args) {
        Debug.Log("[XR] Table grabbed");
        startPos = args.interactableObject.transform.position;
    }
     
    void OnRelease(SelectExitEventArgs args) {
        Debug.Log("[XR] Table released");
        Vector3 endPos  = args.interactableObject.transform.position;
        controller.UpdateSystemPosition(startPos, endPos);
    } 
}