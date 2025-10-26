using UnityEngine;

public class Bullet : MonoBehaviour
{
    private PlayerController.ColorType bulletColor;
    public float speed = 20f;
    public float lifeTime = 5f;

    public void Initialize(PlayerController.ColorType color, Material[] colorMats)
    {
        bulletColor = color;

        Material material = colorMats[(int)color];

        Renderer rend = GetComponent<Renderer>();
        if (rend != null && material != null)
        {
            rend.material = material;
        }

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        Enemy enemy = other.GetComponent<Enemy>();

        if (enemy != null)
        {
            if (enemy.EnemyColor == bulletColor)
            {
                Debug.Log($"Hit! Destroying matching enemy ({enemy.EnemyColor}) and bullet.");
                Destroy(enemy.gameObject);
                Destroy(gameObject);
            }
            else
            {
                Debug.Log($"Hit! Colors did not match. Destroying bullet only.");
                Destroy(gameObject);
            }
        }
    }
}