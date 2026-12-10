using System.Runtime.ConstrainedExecution;
using UnityEngine;

/// <summary>
/// Utility class for helping the camera follow the player.
/// </summary>
public class CameraFollowsTarget : MonoBehaviour
{
    /// <summary>
    /// The Camera to move around.
    /// </summary>
    public Camera CameraToMove;

    /// <summary>
    /// Assign this to make the camera follow something.
    /// </summary>
    public Transform TargetToFollow;

    /// <summary>
    /// In this third person game, we want the camera to follow the player around.
    /// Every LateUpdate, we take the TargetToFollow's position and add this offset.
    /// </summary>
    public Vector3 CameraOffset = new Vector3(0, 10, -10);

    /// <summary>
    /// While the Camera is trying to move to the targeted offset, it moves this many meters per second
    /// </summary>
    public float CameraFollowSpeed = 80f;

    private void Awake()
    {
        if (TargetToFollow != null)
        {
            CameraToMove.transform.position = TargetToFollow.position + CameraOffset;
        }
    }

    private void LateUpdate()
    {
        // This is the "LateUpdate", as opposed to "Update"
        // When working with cameras, it's often best to move the camera in LateUpdate,
        // so that we know every character is done moving around for now

        // If there is no target for some reason, end this function early
        // This nullcheck helps us in case we Destroy a GameObject that we may be following
        if (this.TargetToFollow == null)
        {
            // Return ends the function early, nothing below it will run
            return;
        }

        // Every GameObject has a Transform, and you can get or set a Transform's position
        // We'll take the TargetToFollow and add our CameraOffset
        Vector3 targetedPosition = TargetToFollow.position + CameraOffset;
        CameraToMove.transform.position = Vector3.MoveTowards(CameraToMove.transform.position, targetedPosition, CameraFollowSpeed * Time.deltaTime);

        // Now to rotate the camera, so that it is facing the player
        CameraToMove.transform.LookAt(TargetToFollow, Vector3.up);
    }
}
