using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fill;

    public void SetHealth(int current, int max)
    {
        fill.fillAmount = (float)current / max;
    }
}