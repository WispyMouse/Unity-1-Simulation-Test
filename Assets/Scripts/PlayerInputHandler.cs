using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A simple player input handler made for a Unity demo.
/// Listens for player input, and uses the attached CharacterController to move around.
/// </summary>
public class PlayerInputHandler : MonoBehaviour
{
    /// <summary>
    /// When the character controller is grounded, we need to apply a bit of gentle gravity to ensure
    /// that this thinks it is grounded.
    /// This is a constant; if you're reading this, hello! You get a small bonus lesson for later;
    /// a "const float" value is a float (Floating Point Number) that will always be this value, and never change.
    /// Many variables can be "CONST", and in this case this was made const rather than editable to
    /// reduce confusion while working in the editor.
    /// </summary>
    const float GROUNDEDGRAVITYFORCE = -2f;

    /// <summary>
    /// The CharacterController to move around.
    /// You should specify the target here.
    /// Because this is a public variable, it is "exposed" in the Editor.
    /// </summary>
    public CharacterController AttachedCharacterController;

    /// <summary>
    /// This is also a public exposed variable, and you can change this number in the Editor.
    /// This is how many meters per second the character will move if the player is trying to move.
    /// Try making the character faster or slower!
    /// </summary>
    public float MetersMovedPerSecond = 5f;

    /// <summary>
    /// The player's jump starts with this much force. You can change this number as you wish.
    /// </summary>
    public float JumpImpulse = 5f;

    /// <summary>
    /// How many meters the player falls when they aren't on the ground per second.
    /// </summary>
    public float GravityForce = -5f;

    /// <summary>
    /// If the vertical movement is going upwards, make sure we don't change more than this many meters a second.
    /// The JumpImpulse may still have speeds over this, and they'll take an amount of time to bleed.
    /// </summary>
    public float MaximumUpwardSpeed = 6f;

    /// <summary>
    /// When the vertical movement is going downwards, make sure we don't fall faster than this many meters a second.
    /// By having a high GravityForce but low MaximumDownwardSpeed, we can have more graceful falling.
    /// </summary>
    public float MaximumDownwardSpeed = 6f;

    /// <summary>
    /// What is the player's current upward or downward movement?
    /// This is a "property" instead of a "field", so you can't see it in the Editor.
    /// </summary>
    public float CurrentVerticalMovement { get; set; }

    /// <summary>
    /// This is the "move" action defined in the InputSystem_Actions object.
    /// You don't need to assign this value yourself, it will automatically set it.
    /// In Unity it is often helpful to get a reference and then re-use it.
    /// </summary>
    private InputAction _moveAction { get; set; }
    private InputAction _jumpAction { get; set; }

    private Vector3 lastMoveInput { get; set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Here we set from the ActionMap. If you want to do any of your own scripting, you can add new
        // actions to the InputSystem_Actions and "FindAction" by their exact name.
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");


        AttachedCharacterController.minMoveDistance = 0f;
    }

    void Update()
    {
        // Here we are reading the current player input
        // It will arrive as a "Vector2", which is an object that holds two floats.
        // want them to move "Forward" and "Back", which is in the Z axis, rather than up or down.
        Vector2 moveActionInputVector = _moveAction.ReadValue<Vector2>();

        // We can take the Y from moveActionInputVector, and put it in the Z coordinate
        // This is a Vector3, holding X Y and Z
        Vector3 xzActionInputVector = new Vector3(moveActionInputVector.x, 0, moveActionInputVector.y);

        // You should only make one Move() action per frame, so store the vector results in a variable to use later
        // We're moving in the "Update" function, so we should use "Time.deltaTime" to determine how far to move
        // If we don't include Time.deltaTime, then the game will act differently based on framerate
        // Let's also multiply in the MetersMovedPerSecond, so you can have an adjustable movement speed
        Vector3 totalVector = xzActionInputVector * MetersMovedPerSecond;

        // Store this last move so that we can read from it in FixedUpdate
        lastMoveInput = totalVector;

        if (AttachedCharacterController.isGrounded && _jumpAction.WasPerformedThisFrame())
        {
            // If we're on the ground and the player calls for a jump, set our vertical movement up with a burst of upwards speed
            // This is a "Impulse" force, so we don't need to multiply Time.deltaTime in to it. It's added all at once.
            CurrentVerticalMovement = JumpImpulse;
        }
    }

    private void FixedUpdate()
    {
        if (!AttachedCharacterController.isGrounded)
        {
            // If the attached character is NOT grounded, then we should fall
            // Multiply the Time.fixedDeltaTime in with the FallingSpeed so that the gravity is not framerate dependent
            CurrentVerticalMovement += Time.fixedDeltaTime * GravityForce;
        }
        else if (CurrentVerticalMovement <= 0)
        {
            // If the player is grounded, and isn't trying to jump, apply a consistent gravity force to keep us on the ground
            CurrentVerticalMovement = GROUNDEDGRAVITYFORCE;
        }

        Vector3 totalVector = lastMoveInput * Time.fixedDeltaTime;
        float verticalMovement = Mathf.Clamp(CurrentVerticalMovement, MaximumDownwardSpeed, MaximumUpwardSpeed) * Time.fixedDeltaTime;
        totalVector += Vector3.up * verticalMovement;

        // We should only issue one "Move" command per update
        AttachedCharacterController.Move(totalVector);
    }
}
