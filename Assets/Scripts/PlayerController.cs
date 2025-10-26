using UnityEngine;
using System.Collections;
using System.Linq;

public class PlayerController : MonoBehaviour
{
    public enum ColorType { Red, Blue, Green, MaxColors }

    [Header("Color Setup")]
    public Material[] colorMaterials; 
    public ColorType currentColor = ColorType.Red;

    [Header("Cannon Components & Settings")]
    public Transform cannonBarrel; 
    public GameObject bulletPrefab;
    public float rotationSpeed = 15f;

    [Header("Shooting & Targeting")]
    public float targetingRange = 15f;
    public float fireRate = 1f; 

    [Header("UI Reference")]
    public GameObject gameOverPanel;



    private Renderer[] playerRenderers;
    private float nextFireTime = 0f;
    private Transform currentTarget = null;
    private int enemyLayerMask;
    private static bool isGameOver = false;


    void Start()
    {
       
        playerRenderers = GetComponentsInChildren<Renderer>();

  
        enemyLayerMask = 1 << LayerMask.NameToLayer("Enemy");

  
        SetPlayerColor(currentColor);
        isGameOver = false;
        Time.timeScale = 1; 
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false); 
        }
    }

    void Update()
    {
        if (isGameOver) return;


        if (Input.GetMouseButtonDown(0))
        {
            SwitchColor();
        }

        FindNearestEnemy();

        if (currentTarget != null)
        {

            RotateTowardsTarget(currentTarget.position);

            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    void FindNearestEnemy()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, targetingRange, enemyLayerMask);

        currentTarget = null;
        float shortestDistance = Mathf.Infinity;

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Enemy"))
            {
                float distance = Vector3.Distance(transform.position, hitCollider.transform.position);

                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    currentTarget = hitCollider.transform;
                }
            }
        }
    }

    void RotateTowardsTarget(Vector3 targetPosition)
    {
        if (cannonBarrel == null)
        {
            Debug.LogError("Cannon Barrel transform is not assigned in the PlayerController Inspector!");
            return;
        }

        Vector3 direction = targetPosition - cannonBarrel.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);

            cannonBarrel.rotation = Quaternion.Slerp(
                cannonBarrel.rotation,
                lookRotation,
                Time.deltaTime * rotationSpeed
            );
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || cannonBarrel == null) return;
        GameObject bulletGO = Instantiate(bulletPrefab, cannonBarrel.position, cannonBarrel.rotation);

        Bullet bulletScript = bulletGO.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.Initialize(currentColor, colorMaterials);
        }
    }

    void SwitchColor()
    {
        int nextColorIndex = ((int)currentColor + 1) % (int)ColorType.MaxColors;
        currentColor = (ColorType)nextColorIndex;
        SetPlayerColor(currentColor);
    }

    void SetPlayerColor(ColorType color)
    {
        int index = (int)color;
        if (index < colorMaterials.Length && colorMaterials[index] != null)
        {
            Material mat = colorMaterials[index];
            foreach (Renderer r in playerRenderers)
            {
                r.material = mat;
            }
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        Debug.Log("GAME OVER! An enemy reached the player.");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        Time.timeScale = 0;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, targetingRange);
    }
}