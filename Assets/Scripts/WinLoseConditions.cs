using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cinemachine;
using UnityEngine.Rendering.PostProcessing;

public class WinLoseConditions : MonoBehaviour
{
    public CinemachineDollyCart dollyCart;
    public GameObject winScreen;
    public GameObject loseScreen;
    public Behaviour playerScript; 

    void Update()
    {
        if (getCompletion() == true)
        {
            playerScript.enabled = false;
            if (winScreen != null)
            {
                winScreen.SetActive(true);
            }
        }

        else
        {
            playerScript.enabled = true;
            if (winScreen != null)
            {
                winScreen.SetActive(false);
            }
        }

        if (getLoss() == true)
        {
            playerScript.enabled = false;
            if (loseScreen != null)
            {
                dollyCart.m_Speed = 0;
                loseScreen.SetActive(true);
            }
        }

        else
        {
            playerScript.enabled = true;
            if (loseScreen != null)
            {
                loseScreen.SetActive(false);
            }
        }
    }

    bool getCompletion()
    {
        float percent = 0f;

        if (dollyCart == null || dollyCart.m_Path == null)
            return false;

        if (dollyCart.m_PositionUnits == CinemachinePathBase.PositionUnits.Normalized)
        {
            percent = dollyCart.m_Position;
        }
        else
        {
            float pathLength = dollyCart.m_Path.PathLength;
            if (pathLength <= 0f) return false;

            percent = dollyCart.m_Position / pathLength;
        }

        if(percent == 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    bool getLoss()
    {
        int health = healthUIScript.health;

        if (health < 1)
        {
            return true;
        }

        else
        {
            return false;
        }
    }
}