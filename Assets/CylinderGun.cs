using UnityEngine;

public class CylinderGun : MonoBehaviour
{
    public Transform muzzlePoint;
    public GameObject bulletPrefab;
    public float bulletSpeed = 20f;

    private AudioSource audioSource; // reference to play sounds

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (muzzlePoint != null && bulletPrefab != null)
        {
            // Spawn bullet
            GameObject bullet = Instantiate(bulletPrefab, muzzlePoint.position, muzzlePoint.rotation);

            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = muzzlePoint.forward * bulletSpeed;
            }

            Destroy(bullet, 5f);

            // Play sound effect
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }
}
