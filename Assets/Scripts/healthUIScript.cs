using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;

public class healthUIScript : MonoBehaviour
{
    public Behaviour player;
    public Slider slider;
    public Image sliderfill;

    public static int health = 100;

    void Update()
    {
        if (player == null || slider == null)
            return;

        slider.value = health / 100f;

        sliderfill.color = Color.Lerp(Color.red, Color.green, slider.value);
    }
}
