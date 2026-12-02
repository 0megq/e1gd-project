using UnityEngine;

public class WeaponPresenter : MonoBehaviour
{
    public RectTransform firepoint;
    Animator animator;
    public PresenterType type;

    public enum PresenterType {
        Megaphone,
        Fingergun
    }
    public AudioSource audioSource;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Fire()
    {
        Debug.Log("Fired");
        // determine the animation to play based on input and the current selected weapon
        animator.SetTrigger("fire");
        if (shootSound != null) audioSource.PlayOneShot(shootSound);
    }

    public void Reload()
    {
        animator.SetTrigger("beginReload");
        if (reloadSound != null) audioSource.PlayOneShot(reloadSound);
    }
    
    public void SetBullets(bool hasBullets)
    {
        // Debug.Log(hasBullets);
        animator.SetBool("hasBullets", hasBullets);
    }
}
