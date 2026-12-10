using UnityEngine;

public class GoalPost : MonoBehaviour
{
    public const string PLAYERTAG = "Player";

    public Material WinningMaterial;
    public MeshRenderer GoalPostMeshRenderer;

    public bool GoalPostReached { get; set; } = false;

    public void OnTriggerEnter(Collider other)
    {
        // If we've already reached the goalpost, we don't care!
        if (GoalPostReached)
        {
            return;
        }

        // If the thing entering the trigger area isn't marked as a Player, we don't care!
        if (!other.gameObject.CompareTag(PLAYERTAG))
        {
            return;
        }

        GoalPostReached = true;
        GoalPostMeshRenderer.material = WinningMaterial;
        Debug.Log($"The player reached the GoalPost!");
    }
}
