using UnityEngine;

public class Danger : MonoBehaviour
{
    public const string PLAYERTAG = "Player";

    public void OnTriggerEnter(Collider other)
    {
        // If the thing entering the trigger area isn't marked as a Player, we don't care!
        if (!other.gameObject.CompareTag(PLAYERTAG))
        {
            return;
        }

        Destroy(other.gameObject);
        Debug.Log($"The player was destroyed by danger!");
    }
}
