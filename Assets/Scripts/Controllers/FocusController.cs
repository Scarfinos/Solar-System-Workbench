using UnityEngine;
using Unity.XR.CoreUtils;

public class FocusController : MonoBehaviour
{
    public XROrigin xrOrigin;
    public float focusDistance = 2f;
    public float panelDistance = 1.5f;
    public PlanetInfoPanel infoPanel;

    private PlanetView currentPlanet;

    private XRFocusService focusService;
    private PlanetInfoService infoService;

    void Start()
    {
        focusService = new XRFocusService(xrOrigin, focusDistance);
        infoService = new PlanetInfoService();
    }

    public void FocusPlanet(PlanetView planet)
    {
        currentPlanet = planet;

        focusService.MoveRigToPlanet(planet);

        PlanetInfo info = infoService.GetPlanetInfo(planet);
        infoPanel.SetInfo(info);
        infoPanel.Show();

        focusService.PlacePanelInFrontOfCamera(infoPanel.transform, panelDistance);
    }
}