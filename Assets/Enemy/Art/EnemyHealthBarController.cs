using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBarController : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public void SetHealth(float currentHealth, float maxHealth)
    {
        slider.value = Mathf.Clamp(currentHealth / maxHealth, slider.minValue, slider.maxValue);
    }
}
