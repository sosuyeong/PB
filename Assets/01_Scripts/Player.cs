using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float jumpForce;
    public Rigidbody2D rb;
    
    private InputSystem_Actions _inputSystemActions;

    private void Start()
    {
        _inputSystemActions = new InputSystem_Actions();

        _inputSystemActions.Player.Jump.performed += Jump;

        _inputSystemActions.Enable();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        rb.linearVelocityY = 0f;
        
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        switch (other.tag)
        {
            case "Deadline":
                GM.instance.GameOver();
                Destroy(gameObject);
                break;
            
            case "Pipe":
                GM.instance.GameOver();
                Destroy(gameObject);
                break;

            case "ScoreTrigger":
                GM.instance.AddScore(1);
                break;
        }
    }
}
