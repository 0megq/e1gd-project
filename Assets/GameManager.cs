using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject player;
    PlayerController pController;
    PlayerShooting pShooting;
    [SerializeField] WeaponPresenter presenter;
    UIManager ui;
    SpawnManager spawner;
    int waveNum = 1;
    int enemyCount = 0;

    void Start(){
        pController = player.GetComponent<PlayerController>();
        pController.swapWeapons.AddListener(swapWeapons);
        pShooting = player.GetComponent<PlayerShooting>();
        pShooting.gun.shotEvent.AddListener(WeaponFired);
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
        }

        if(pShooting.gun != null){
            presenter.SetBullets(pShooting.gun.getCurAmmo() > 0);
            pShooting.gun.bulletSpawnPoint = pController.cam.ScreenToWorldPoint(presenter.firepoint.position + Vector3.forward * pShooting.gun.bullet.GetComponent<Bullet>().distanceFromPlayer);
        }
        // update the bullet spawn point
        
    }

    void WeaponFired()
    {
        presenter.Fire();
    }

    void swapWeapons()
    {
        pShooting.gun = pController.curWeapon.GetComponent<Gun>();
        presenter = pController.curPresenter.GetComponent<WeaponPresenter>();
    }
    
    // this is just to update wave count ui
    void OnWaveStarted(int wave)
    {
        if (ui != null) ui.updateWave(wave);
    }

    // this is for wave count ui as well
    void OnDestroy()
    {
        if (spawner != null) spawner.WaveStarted -= OnWaveStarted;
    }
}
