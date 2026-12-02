using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public Gun gun;

    void OnShoot()
    {
        gun.shootHeld = true;
    }

    void OnShootRelease()
    {
        gun.shootHeld = false;
    }

    void OnReload()
    {
        gun.reloadPressed = true;
    }
    void Update()
    {
        gun.UpdateState();

        gun.reloadPressed = false;
    }
}
