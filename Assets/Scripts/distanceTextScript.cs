using UnityEngine;
using TMPro;
using Cinemachine;

public class DollyPercentText : MonoBehaviour
{
    public CinemachineDollyCart dollyCart;
    public TextMeshProUGUI parsecsText;

    void Update()
    {
        if (dollyCart == null || parsecsText == null || dollyCart.m_Path == null)
            return;

        float percent = 0f;
        float pathLength = 0f;

        if (dollyCart.m_PositionUnits == CinemachinePathBase.PositionUnits.Normalized)
        {
            percent = dollyCart.m_Position;
        }
        else
        {
            pathLength = dollyCart.m_Path.PathLength;
            if (pathLength <= 0f) return;

            percent = dollyCart.m_Position / pathLength;
        }

        float remainingParsecs = (1-percent) * 100f;

        parsecsText.text = Mathf.RoundToInt(remainingParsecs)/10f + " Parsecs Away";
    }
}