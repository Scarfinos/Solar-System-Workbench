using System;
using TMPro;
using UnityEngine;

public class UIWorldSpaceDateView : MonoBehaviour
{
    public TMP_Text date;

    public void SetDate(DateTime time)
    {
        date.text = time.ToString("yyyy-MM-dd");
    }
}