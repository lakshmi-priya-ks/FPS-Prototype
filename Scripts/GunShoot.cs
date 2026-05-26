using UnityEngine;

public class GunShoot : MonoBehaviour
{
    public Camera fpsCam;

    public float range = 100f;

    public int damage = 25;

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;

        if (Physics.Raycast(
            fpsCam.transform.position,
            fpsCam.transform.forward,
            out hit,
            range))
        {
            Debug.Log("Hit " + hit.transform.name);

            EnemyHealth enemy =
                hit.transform.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}