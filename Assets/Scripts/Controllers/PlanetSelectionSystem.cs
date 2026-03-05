using UnityEngine;

public class PlanetSelectionSystem : MonoBehaviour
{
    public FocusController focusController;
    private PlanetView currentPlanet = null;
    
    public void SelectPlanet(PlanetView planet)
    {
        Debug.Log("[XR] Planet Selected : " + planet.GetPlanet().ToString());
        currentPlanet = planet;
        focusController.FocusPlanet(currentPlanet);
    }

    public PlanetView getSelectedPlanet()
    {
        return currentPlanet;
    }
}