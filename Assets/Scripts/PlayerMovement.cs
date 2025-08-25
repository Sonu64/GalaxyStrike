using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float controlSpeed = 50.0f;

    // Caching component
    Vector2 movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        
    }

    // Update is called once per frame
    void Update() {
        float zOffSet = -(movement.x * controlSpeed * Time.deltaTime);
        float yOffSet = movement.y * controlSpeed * Time.deltaTime;
        // Time.fixedDeltatime for Rigid Body attached components
        transform.localPosition = new Vector3(0f, transform.localPosition.y+yOffSet, transform.localPosition.z+zOffSet);
    }

    // Function created by Action Map
    public void OnMove(InputValue value) {
        movement = value.Get<Vector2>();
        Debug.Log(movement);
    }
}
