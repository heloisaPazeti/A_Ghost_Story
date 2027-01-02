using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    InputAction moveAction;
    Rigidbody2D rb;
    Vector2 movement;

    void Start() {

        rb = GetComponent<Rigidbody2D>(); 
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
    }

    void Update() {

        movement = moveAction.ReadValue<Vector2>();

    }

    void FixedUpdate() {
	
	    if (!DialogManager.Instance.IsRunning)
		rb.linearVelocity = movement * speed;
    }
    
}
