using UnityEngine;

public class GameOverShow : MonoBehaviour, HealthObserver
{
    public void ChangeHeath(int health, bool isDead = false)
    {
        gameObject.transform.rotation = Quaternion.Euler(0, 0, health - 100);

        if (isDead)
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.black;
        }
    }
}
