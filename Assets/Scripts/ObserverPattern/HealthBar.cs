using UnityEngine;

public class HealthBar : MonoBehaviour, HealthObserver
{
    public void ChangeHeath(int health, bool isDead = false)
    {

        if (health == 100)
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.green;
        }
        else if (health <100 && health > 50)
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.yellow;
        }
        else if(health <=50 && health > 0)
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.red;
        }
        else
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.black;
        }

    }
}
