using UnityEngine;
using System;

public class AppBootstrapper : MonoBehaviour
{
    public SolarSystemConfig config;

    public PlanetView[] planets;

    public UIWorldSpaceDateView dateView;

    TimeModel timeModel;
    PlanetSystemController controller;
    UIWorldSpaceDateController dateController;
    public TimeController timeController;

    void Start()
    {
        Debug.Log("[BOOT] Initializing application");

        timeModel = new TimeModel();

        var ephemeris = new PlanetEphemerisService();

        controller = new PlanetSystemController(
            timeModel,
            ephemeris,
            planets
        );

        dateController = new UIWorldSpaceDateController(timeModel, dateView);

        timeController.Init(timeModel);

        timeModel.SetTime(DateTime.Now);
    }
}