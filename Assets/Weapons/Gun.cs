using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class Gun : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float reloadTime = 1f;
    public float fireRate = 0.15f;
    public int magSize = 20;

    public GameObject bullet;
    public Vector3 bulletSpawnPoint;
    public ParticleSystem particleSystem;

    protected int currentAmmo;
    public bool isReloading = false;
    protected float nextTimeToFire = 0f;

    public UnityEvent shotEvent;
    public UnityEvent reloadEvent;
    void Start()
    {
        currentAmmo = magSize;
    }

    public void Shoot()
    {
        // Don't shoot if reloading
        if (isReloading) return;
        if (Time.time < nextTimeToFire) return;

        // reload if needed
        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        // decrease ammo
        currentAmmo--;
        
        // Fire the gun
        shotEvent.Invoke();
        if (particleSystem != null) particleSystem.Play();

        // restart firecount timer
        nextTimeToFire = Time.time + fireRate;

        

        // spawn bullet
        GameObject bulletObject = Instantiate(bullet, bulletSpawnPoint, Camera.main.transform.rotation * Quaternion.Euler(bullet.GetComponent<Bullet>().rot));
        
    }

    public IEnumerator Reload()
    {
        isReloading = true;
        reloadEvent.Invoke();

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = magSize;
        isReloading = false;
    }

    public void TryReload()
    {
        if (isReloading) return;
        if (currentAmmo == magSize) return;

        StartCoroutine(Reload());
    }

    public int getCurAmmo(){
        return currentAmmo;
    }
}
