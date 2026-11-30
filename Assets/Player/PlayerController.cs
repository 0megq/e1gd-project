using System.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float jumpPow;
    [SerializeField] float sens;
    [SerializeField] GameObject[] weapons;
    [SerializeField] GameObject[] weaponPresenters;

    int curWeaponIndex = 0;
    public GameObject curWeapon;
    public GameObject curPresenter;
    public UnityEvent swapWeapons;
    
    private Rigidbody rb;
    private Vector3 move;
    private bool onGround;
    public Camera cam;
    private float xRot = 0f;
    private float yRot = 0f;
    private float mouseX = 0f;
    private float mouseY = 0f;

    private float health = 0f;
    [SerializeField] private float maxHealth = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        cam = Camera.main;
        rb = GetComponent<Rigidbody>();

        health = maxHealth;

        curPresenter = GameObject.FindGameObjectWithTag("Presenter");
        curWeapon = GameObject.FindGameObjectWithTag("Weapon");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate(){
        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -90f, 90f);
        yRot += mouseX;

        cam.transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);
        transform.localRotation = Quaternion.Euler(0f, yRot, 0f);

        // set the new horizontal velocity while keeping the vertical component
        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0) + move.x * speed * transform.right + move.y * speed * transform.forward;       
    }

    void OnLook(InputValue val){
        mouseX = val.Get<Vector2>().x * sens;
        mouseY = val.Get<Vector2>().y * sens;
    }

    void OnQuit(){
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    void OnMove(InputValue val){
        move = val.Get<Vector2>();
    }

    void OnJump(){
        if(onGround){
            rb.AddForce(Vector3.up * jumpPow, ForceMode.Impulse);
        }
    }

    void OnSwapWeapon(InputValue val)
    {
        int prevIndex = curWeaponIndex;
        float scroll = val.Get<float>();
        if(scroll > 0f && curWeaponIndex > 0)
        {
            curWeaponIndex--;
        }else if(scroll < 0f && curWeaponIndex < weapons.Length-1)
        {
           curWeaponIndex++;
        }

        if(prevIndex != curWeaponIndex){
            Destroy(curPresenter);
            Destroy(curWeapon);

            curPresenter = Instantiate(weaponPresenters[curWeaponIndex], transform);
            curWeapon = Instantiate(weapons[curWeaponIndex], Camera.main.transform);

            swapWeapons.Invoke();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            onGround = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            onGround = false;
        }
    }

    public void ReceiveDamage(float amount)
    {
        health = Mathf.Clamp(0, health - amount, maxHealth);

        if (health <= 0)
        {
            Debug.Log("rip :(");
        }
    }

    public float getCurHealth(){
        return health;
    }

    public float getMaxHealth(){
        return maxHealth;
    }
}
