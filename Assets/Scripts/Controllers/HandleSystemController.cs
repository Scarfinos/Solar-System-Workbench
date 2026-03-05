using UnityEngine;

public class HandleSystemController : MonoBehaviour
{
    public SolarSystemView solarSystemView;
    public float moveFactor = 1f;

    public void UpdateSystemPosition(Vector3 startPos, Vector3 endPos)
    {
        Vector3 delta = (endPos - startPos) * moveFactor;
        Vector3 newPos = solarSystemView.transform.position + delta;
        solarSystemView.SetPosition(newPos);
    }
}