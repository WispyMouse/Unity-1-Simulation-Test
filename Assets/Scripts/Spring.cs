using UnityEngine;

public class Spring : MonoBehaviour
{
    public const string PLAYERTAG = "Player";

    /// <summary>
    /// When the Player touches this spring, launch them in to the air!
    /// This is how much velocity will be added upwards.
    /// </summary>
    public float SpringImpulse = 10f;

    public void OnTriggerEnter(Collider other)
    {
        // If the thing entering the trigger area isn't marked as a Player, we don't care!
        if (!other.gameObject.CompareTag(PLAYERTAG))
        {
            return;
        }

        if (other.gameObject.TryGetComponent(out PlayerInputHandler handler))
        {
            handler.CurrentVerticalMovement += SpringImpulse;
            Debug.Log($"Boing! The player used the Spring");
        }
    }
}
