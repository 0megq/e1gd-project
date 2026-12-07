using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI ammoCount;
    [SerializeField] TextMeshProUGUI health;
    [SerializeField] TextMeshProUGUI waveCount;
    [SerializeField] TextMeshProUGUI waveProgress;
    [SerializeField] TextMeshProUGUI waveTimer;

    // Update is called once per frame
    void Update()
    {
        
    }

    //updates ammo count text
    public void updateAmmo(int curAmmo, int maxAmmo){
        ammoCount.text = "Ammo: " + curAmmo + "/" + maxAmmo;
    }

    //updates player health text
    public void updateHealth(float curHealth, float maxHealth){
        health.text = "Health: " + curHealth + "/" + maxHealth;
    }

    //updates wave text
    public void updateWave(int wave)
    {
        waveCount.text = "Wave: " + wave;
    }

    public void updateProgress(int enemies, int totEnemies)
    {
        waveProgress.text = "Enemies: " + enemies + "/" + totEnemies;
    }

    public IEnumerator startTimer()
    {
        waveTimer.enabled = true;

        for(int i = 5; i >= 0; i--)
        {
            waveTimer.text = "Wave Starting In: " + i;
            yield return new WaitForSeconds(1);
        }

        waveTimer.enabled = false;
    }

    public IEnumerator updateMiddleText(string text)
    {
        waveTimer.enabled = true;

        waveTimer.text = text;

        yield return new WaitForSeconds(2f);

        waveTimer.enabled = false;
    }

    public IEnumerator lose()
    {
        waveTimer.enabled = true;

        waveTimer.text = "You Died";

        yield return new WaitForSecondsRealtime(2);

        waveTimer.enabled = false;

        SceneManager.LoadScene("MainMenu");
    }
}
