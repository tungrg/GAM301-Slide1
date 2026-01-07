using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DieuKhienPhao : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform diemBan;
    public Transform hongPhao;  
    public GameObject danPhao;

    void Start()
    {
        StartCoroutine(ShootAfter3Seconds());
        
    }
    IEnumerator ShootAfter3Seconds()
    {
        yield return new WaitForSeconds(3f);
        var dan = Instantiate(danPhao, diemBan.position, diemBan.rotation);
        var huongBan = diemBan.transform.position - hongPhao.transform.position;
        dan.GetComponent<Rigidbody>().AddForce(huongBan.normalized * 500f);
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log("Update called at: " + Time.time);
        PlayerInput playerInput = GetComponent<PlayerInput>();
        Vector2 moveInput = playerInput.actions["Move"].ReadValue<Vector2>();
        float rotationSpeed = 100f;
        transform.Rotate(0, moveInput.x * rotationSpeed * Time.deltaTime, 0);
        
    }
    void FixedUpdate()
    {
        // Debug.Log("FixedUpdate called at: " + Time.time);
    }
}
