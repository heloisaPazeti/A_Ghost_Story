using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    InputAction moveAction;

    void Start() {

        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
    }

    void Update() {

        Vector2 movement = moveAction.ReadValue<Vector2>();
        transform.Translate(movement * speed * Time.deltaTime);
    }
    
}
