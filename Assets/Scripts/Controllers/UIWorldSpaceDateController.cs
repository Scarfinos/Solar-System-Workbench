using System;
using UnityEngine;

public class UIWorldSpaceDateController
{
    TimeModel timeModel;
    UIWorldSpaceDateView dateView;

    public UIWorldSpaceDateController(TimeModel timeModel, UIWorldSpaceDateView dateView)
    {
        this.timeModel = timeModel;
        this.dateView = dateView;

        timeModel.OnTimeChanged += UpdateDate;
        UpdateDate(timeModel.CurrentTime);
    }

    void UpdateDate(DateTime time)
    {
        dateView.SetDate(time);
    }
}