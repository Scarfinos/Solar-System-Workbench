using UnityEngine;

public class ScaleController : MonoBehaviour
{
    public SolarSystemView solarSystemView;
    public float scaleMax = 5f;
    public float scaleMin = 1f;
    public float sensibilityScale = 1f;
    private float currentScale;

    void OnEnable()
    {
        currentScale = solarSystemView.transform.localScale.x;
    }

    public void SetScaleUp()
    {
        SetScale(currentScale + sensibilityScale);
    }

    public void ScaleDown()
    {
        SetScale(currentScale - sensibilityScale);
    }

    private void SetScale(float newScale) {
        float clamped = Mathf.Clamp(newScale, scaleMin, scaleMax);
        
        if (clamped != newScale) {
            Debug.Log("[WARN] Scale clamped");
        }
        
        currentScale = clamped;
        solarSystemView.SetScale(currentScale);
        Debug.Log("[XR] Scale applied: " + currentScale);
    }
}