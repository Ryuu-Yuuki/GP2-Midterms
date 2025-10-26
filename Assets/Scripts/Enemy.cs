using UnityEngine;

public class Enemy : MonoBehaviour
{
    public PlayerController.ColorType EnemyColor { get; private set; }
    public float moveSpeed = 3f;

    private Transform playerTarget;
    private PlayerController playerController;

    void Start()
    {
        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
        {
            playerTarget = playerGO.transform;
            playerController = playerGO.GetComponent<PlayerController>();
        }
        else
        {
            Debug.LogError("Player not found! Ensure the player has the 'Player' tag.");
            enabled = false;
            return;
        }
    }

    public void Initialize(PlayerController.ColorType color, Material[] colorMaterials)
    {
        EnemyColor = color;

        if (colorMaterials.Length > (int)EnemyColor && colorMaterials[(int)EnemyColor] != null)
        {
            GetComponent<Renderer>().material = colorMaterials[(int)EnemyColor];
        }
    }


    void Update()
    {
        if (playerTarget != null)
        {
            Vector3 direction = (playerTarget.position - transform.position).normalized;
            direction.y = 0;
            transform.position += direction * moveSpeed * Time.deltaTime;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerController != null)
            {
                playerController.GameOver();
            }
            Destroy(gameObject);
        }
    }

}