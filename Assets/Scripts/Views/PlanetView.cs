using UnityEngine;

public class PlanetView : MonoBehaviour
{
    public PlanetData.Planet planet;

    public void SetPosition(Vector3 pos)
    {
        transform.localPosition = pos;
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public PlanetData.Planet GetPlanet()
    {
        return planet;
    }
}