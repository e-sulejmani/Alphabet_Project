using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int hearts = 3;

    [Header("Heart UI")]
    public Image[] heartImages;

    void Start()
    {
        UpdateHealthUI();
    }

    public void LoseHeart()
    {
        if (hearts <= 0)
            return;

        hearts--;

        UpdateHealthUI();

        if (hearts <= 0)
        {
            // Add player death logic here
        }
    }

    void UpdateHealthUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                heartImages[i].enabled = i < hearts;
            }
        }
    }
}