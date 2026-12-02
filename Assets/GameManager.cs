using Unity.VisualScripting.ReorderableList.Element_Adder_Menu;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject player;
    PlayerController pController;
    PlayerShooting pShooting;
    [SerializeField] WeaponPresenter presenter;
    UIManager ui;
    SpawnManager spawner;
    int waveNum = 0;
    int enemyCount = 0;

    [SerializeField] GameObject[] weapons;
    [SerializeField] GameObject[] weaponPresenters;
    int weaponIndex = 0;

    void Start(){
        pController = player.GetComponent<PlayerController>();
        pController.swapWeapons.AddListener(swapWeapons);
        pShooting = player.GetComponent<PlayerShooting>();
        foreach (GameObject w in weapons)
        {
            Gun g = w.GetComponent<Gun>();
            g.shotEvent.AddListener(WeaponFired);
            g.reloadEvent.AddListener(WeaponReloading);
        }
        ui = GetComponent<UIManager>();
        if (ui != null) ui.updateWave(1);
        spawner = GetComponent<SpawnManager>();
        if (spawner != null) spawner.WaveStarted += OnWaveStarted;
    }

    // Update is called once per frame
    void Update()
    {
        if (ui != null) {
            ui.updateAmmo(pShooting.gun.getCurAmmo(), pShooting.gun.magSize);
            ui.updateHealth(pController.getCurHealth(), pController.getMaxHealth());
            ui.updateProgress(spawner.AliveCount, spawner.EnemiesForWave(waveNum));
        }

        presenter.SetBullets(pShooting.gun.getCurAmmo() > 0);
        // update the bullet spawn point
        pShooting.gun.bulletSpawnPoint = pController.cam.ScreenToWorldPoint(presenter.firepoint.position + Vector3.forward * pShooting.gun.bullet.GetComponent<Bullet>().distanceFromPlayer);
    }

    void WeaponFired()
    {
        presenter.Fire();
    }
    
    void WeaponReloading()
    {
        presenter.Reload();
    }

    void swapWeapons(float val)
    {
        int prevWeaponIndex = weaponIndex;
        

        if(val > 0f && weaponIndex < weapons.Length - 1)
        {
            weaponIndex++;
        }else if(val < 0f && weaponIndex > 0)
        {
            weaponIndex--;
        }

        if(weaponIndex != prevWeaponIndex)
        {
            weaponPresenters[prevWeaponIndex].SetActive(false);
            weapons[prevWeaponIndex].SetActive(false);
            weaponPresenters[weaponIndex].SetActive(true);
            weapons[weaponIndex].SetActive(true);
        }

        presenter = weaponPresenters[weaponIndex].GetComponent<WeaponPresenter>();
        pShooting.gun = weapons[weaponIndex].GetComponent<Gun>();

    }
    
    // this is just to update wave count ui
    void OnWaveStarted(int wave)
    {
        waveNum++;
        if (ui != null){
            ui.updateWave(wave);
            StartCoroutine(ui.startTimer());
        }
    }

    // this is for wave count ui as well
    void OnDestroy()
    {
        if (spawner != null) spawner.WaveStarted -= OnWaveStarted;
    }
}
