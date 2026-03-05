using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ScalingInteraction : MonoBehaviour
{
    public  XRSimpleInteractable buttonPlus;
    public  XRSimpleInteractable buttonMinus;
    public ScaleController controller;

    void OnEnable()
    {
        buttonPlus.selectEntered.AddListener(OnPressingButtonPlus);
        buttonMinus.selectEntered.AddListener(OnPressingButtonMinus);
    }

    void OnDisable()
    {
        buttonMinus.selectEntered.RemoveListener(OnPressingButtonMinus);
        buttonPlus.selectEntered.RemoveListener(OnPressingButtonPlus);
    }

    void OnPressingButtonPlus(SelectEnterEventArgs args)
    {
        Debug.Log("[INPUT] Scale requested (+)");
        controller.SetScaleUp();
    }

    void OnPressingButtonMinus(SelectEnterEventArgs args)
    {
        Debug.Log("[INPUT] Scale requested (-)");
        controller.ScaleDown();
    }
}