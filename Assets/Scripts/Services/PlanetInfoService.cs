
public class PlanetInfoService
{
    public PlanetInfoService()
    {
    }

    public PlanetInfo GetPlanetInfo(PlanetView planet)
    {
        PlanetData.Planet p = planet.GetPlanet();

        string name = p.ToString();

        float distance = planet.GetPosition().magnitude;
        string distanceText = "Distance from sun: " + distance.ToString("F2") + " AU";

        return new PlanetInfo(name, distanceText);
    }
}