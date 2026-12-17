using UnityEngine;

public class UnitHealth : MonoBehaviour
{
    [Header("Team & Health")]
    public int team = 0; // 0 = Player, 1 = Enemy
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Health Bar")]
    public Transform healthBarFill; // Drag the green bar sprite here

    private Vector3 initialBarScale;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBarFill != null)
        {
            initialBarScale = healthBarFill.localScale;
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Shrink the green bar based on remaining HP
        if (healthBarFill != null)
        {
            float healthPercent = (float)currentHealth / maxHealth;
            healthBarFill.localScale = new Vector3(
                initialBarScale.x * healthPercent,
                initialBarScale.y,
                initialBarScale.z
            );
        }

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}