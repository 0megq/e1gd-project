using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class Gun : MonoBehaviour
{
    // constants and properties

    public float reloadTime = 1f;
    // must be less than the fire rate. This is how long the gun will recoil before it can reload or go back to idle
    public float recoilTime = 0.1f;
    // this is how long after a shot that another shot can be fired.
    public float fireRate = 0.15f;

    public int magSize = 20;

    public GameObject bullet;
    public ParticleSystem particleSystem;

    // changing variables
    protected int currentAmmo;
    protected float lastFireTime = 0f;
    protected float reloadStartTime = 0f;
    public bool reloadPressed = false;
    public bool shootHeld = false;

    enum State
    {
        Idle,
        Fire,
        Reload
    }
    private State state;

    Vector3 screenFirepoint;

    public AudioSource audioSource;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    public WeaponPresenter presenter;

    void Start()
    {
        currentAmmo = magSize;
        screenFirepoint = presenter.firepoint.position + Vector3.forward * bullet.GetComponent<Bullet>().distanceFromPlayer;
    }

    public void UpdateState()
    {
        float nextFireTime = lastFireTime + fireRate;
        switch(state)
        {
            case State.Idle:
                // player input + gun ready + has ammo = pew pew!!
                if (shootHeld && Time.time >= nextFireTime && currentAmmo > 0) StartShoot();

                // either autoreload, or less than max ammo and player manually reloads
                if (currentAmmo <= 0 || (reloadPressed && currentAmmo != magSize)) StartReload();
                break;
            case State.Fire:
                float recoilDoneTime = lastFireTime + recoilTime;
                if (Time.time >= recoilDoneTime) // recoil done
                {
                    if (currentAmmo > 0) StartIdle();
                    else StartReload(); // auto-start reloading
                }
                break;
            case State.Reload:
                if (shootHeld && Time.time >= nextFireTime && currentAmmo > 0) { // player interrupts reload
                    StartShoot();
                } else if (Time.time >= reloadStartTime + reloadTime) { // successful reload
                    currentAmmo = magSize;
                    StartIdle();
                }
                break;
        }
    }

    public void StartIdle()
    {
        state = State.Idle;
        presenter.animator.PlayInFixedTime("idle", 0, 0.0f);
    }

    public void StartShoot()
    {
        // enter state
        state = State.Fire;

        // play animation
        presenter.animator.Play("fire", 0, 0.0f);
        // play sfx
        if (audioSource != null) audioSource.PlayOneShot(shootSound);
        // play vfx
        if (particleSystem != null) particleSystem.Play();

        // decrease ammo
        currentAmmo--;
        // restart firecount timer
        lastFireTime = Time.time;

        // spawn bullet
        Vector3 bulletSpawnPoint = Camera.main.ScreenToWorldPoint(screenFirepoint);
        GameObject bulletObject = Instantiate(bullet, bulletSpawnPoint, Camera.main.transform.rotation * Quaternion.Euler(bullet.GetComponent<Bullet>().rot));
    }

    public void StartReload()
    {
        state = State.Reload;
        presenter.animator.PlayInFixedTime("reload", 0, 0.0f);
        if (audioSource != null) audioSource.PlayOneShot(reloadSound);

        // setup delay
        reloadStartTime = Time.time;
    }

    public int getCurAmmo(){
        return currentAmmo;
    }
}
