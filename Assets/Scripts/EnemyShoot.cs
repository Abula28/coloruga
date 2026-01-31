using System.Collections;
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletPrefab;
    public GameObject enemy;
    public float shootInterval = 3f;

    void Start()
    {
        StartCoroutine(ShootRoutine());
    }

    IEnumerator ShootRoutine()
    {
        // Wait until enemy is inside screen
        while (!IsEnemyInsideScreen())
        {
            yield return null;
        }

        // Shoot immediately
        Shoot();

        // Then shoot every interval
        while (true)
        {
            yield return new WaitForSeconds(shootInterval);
            Shoot();
        }
    }

    bool IsEnemyInsideScreen()
    {
        return enemy.transform.position.x <= 8f;
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
