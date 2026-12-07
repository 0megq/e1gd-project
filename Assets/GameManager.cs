using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject player;
    PlayerController pController;
    PlayerShooting pShooting;
    UIManager ui;
    SpawnManager spawner;
    int waveNum = 0;
    // int enemyCount = 0;

    [SerializeField] GameObject[] weapons;
    int weaponIndex = 0;

    bool megaUnlock = false;

    void Start(){
        Time.timeScale = 1f;
        pController = player.GetComponent<PlayerController>();
        pController.swapWeapons.AddListener(swapWeapons);
        pShooting = player.GetComponent<PlayerShooting>();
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

        if(player.GetComponent<PlayerController>().health <= 0)
        {
            Time.timeScale = 0f;

            if(ui != null)
            {
                StartCoroutine(ui.lose());
            }
        }

        Debug.Log(pShooting.gun.bullet.GetComponent<Bullet>().damage);
    }

    void swapWeapons(float val)
    {
        int prevWeaponIndex = weaponIndex;
        

        if(megaUnlock && val < 0f && weaponIndex < weapons.Length - 1)
        {
            weaponIndex++;
        }else if(val > 0f && weaponIndex > 0)
        {
            weaponIndex--;
        }

        if(weaponIndex != prevWeaponIndex)
        {
            weapons[prevWeaponIndex].SetActive(false);
            weapons[weaponIndex].SetActive(true);
            pShooting.gun = weapons[weaponIndex].GetComponent<Gun>();
            pShooting.gun.StartIdle();
            pShooting.gun.UpdateState();
        }
    }
    
    // this is just to update wave count ui
    void OnWaveStarted(int wave)
    {
        waveNum++;
        

        if (ui != null){
            ui.updateWave(wave);
            StartCoroutine(ui.startTimer());
        }

        if(waveNum > 5){
            megaUnlock = true;
        }
    }

    // this is for wave count ui as well
    void OnDestroy()
    {
        if (spawner != null) spawner.WaveStarted -= OnWaveStarted;
    }
}
