using UnityEngine;

public class EnemyFactory : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public GameObject CreateEnemy(string enemyType)
    {
        GameObject newEnemy = Instantiate(enemyPrefab, new Vector2(Random.Range(-2f, 2f), Random.Range(-4f, 4f)), Quaternion.identity);
        SpriteRenderer spriteRenderer = newEnemy.GetComponent<SpriteRenderer>();

        switch (enemyType)
        {
            case "Goblin":
                spriteRenderer.sprite = Resources.Load<Sprite>("Sprites/Goblin");
                newEnemy.AddComponent<Goblin>();
                break;
            case "Orc":
                spriteRenderer.sprite = Resources.Load<Sprite>("Sprites/Orc");
                newEnemy.AddComponent<Orc>();
                break;
            default: Debug.Log("Unknown Enemy!"); break;
        }

        return newEnemy;
    }
}
