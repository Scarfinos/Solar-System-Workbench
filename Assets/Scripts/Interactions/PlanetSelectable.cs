using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PlanetSelectable : MonoBehaviour
{
    public XRSimpleInteractable planetRayInteraction;
    public PlanetView planetView;
    public PlanetSelectionSystem planetSelectionSystem;

    void OnEnable()
    {
        planetRayInteraction.selectEntered.AddListener(OnPlanetSelected);
    }

    void OnDisable()
    {
        planetRayInteraction.selectEntered.RemoveListener(OnPlanetSelected);
    }

    void OnPlanetSelected(SelectEnterEventArgs args)
    {
        Debug.Log("[INPUT] Planet Selected : " + planetView.GetPlanet().ToString());
        planetSelectionSystem.SelectPlanet(planetView);
    }
}