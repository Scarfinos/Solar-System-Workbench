using UnityEngine;

public class SolarSystemView : MonoBehaviour
{
    public void SetPosition(Vector3 pos)
    {
        transform.position = pos;
    }

    public void SetScale(float value)
    {
        transform.localScale = Vector3.one * value;
    }
}