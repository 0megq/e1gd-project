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

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Fire()
    {
        Debug.Log("Fired");
        // determine the animation to play based on input and the current selected weapon
        animator.SetTrigger("fire");
    }

    public void Reload()
    {
        animator.SetTrigger("beginReload");
    }
    
    public void SetBullets(bool hasBullets)
    {
        // Debug.Log(hasBullets);
        animator.SetBool("hasBullets", hasBullets);
    }
}
