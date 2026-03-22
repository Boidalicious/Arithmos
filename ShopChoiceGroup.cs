using UnityEngine;

public class ShopChoiceGroup : MonoBehaviour
{
    [SerializeField] private GameObject[] choices = new GameObject[3];

    private bool choiceMade;

    public void SelectChoice(GameObject selectedChoice)
    {
        if (choiceMade)
        {
            return;
        }

        choiceMade = true;

        for (int i = 0; i < choices.Length; i++)
        {
            GameObject choice = choices[i];
            if (choice == null || choice == selectedChoice)
            {
                continue;
            }

            Destroy(choice);
        }
    }

    public void HideUnselectedChoices(GameObject selectedChoice)
    {
        for (int i = 0; i < choices.Length; i++)
        {
            GameObject choice = choices[i];
            if (choice == null || choice == selectedChoice)
            {
                continue;
            }

            SpriteRenderer renderer = choice.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }

            Collider2D collider = choice.GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = false;
            }
        }
    }
}
