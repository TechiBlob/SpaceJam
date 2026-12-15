using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;

public class distanceUIScript : MonoBehaviour
{
    public CinemachineDollyCart dollyCart;
    public Slider slider;
    public static float currentPos = 0;

    void Update()
    {
        if (dollyCart == null || slider == null || dollyCart.m_Path == null)
            return;

        float pathLength = dollyCart.m_Path.PathLength;

        if (pathLength <= 0f)
            return;

        currentPos = dollyCart.m_Position;

        slider.value = currentPos / pathLength;
    }
}
