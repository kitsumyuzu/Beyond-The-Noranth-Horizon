using UnityEngine;

[RequireComponent(typeof(_playerMovement))]
public class Players : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int playerHealth = 100;
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private bool isFacingRight = true;

    private _playerMovement movement;

    private void Awake()
    {
        movement = GetComponent<_playerMovement>();
    }

    private void Start()
    {
        playerHealth = 100;
    }

    private void Update()
    {
        movement.ReadInput();
    }

    private void FixedUpdate()
    {
        movement.Move(walkSpeed, runSpeed, ref isFacingRight);
    }
}