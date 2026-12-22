using UnityEngine;
using DrunkenWrestlers2.Gameplay;

public class TPose : MonoBehaviour {

    private void MoveToward(Rigidbody rigidbody, Vector3 target, float stiffness, float damping, float maxAcceleration) {

        if(rigidbody == null || rigidbody.isKinematic) {
            return;
        }

        Vector3 displacement = target - rigidbody.position;
        Vector3 acceleration = displacement * stiffness - rigidbody.velocity * damping;

        rigidbody.AddForce(
            Vector3.ClampMagnitude(
                acceleration,
                maxAcceleration
            ),
            ForceMode.Acceleration
        );

    }

    private void FixedUpdate() {

        if (!Input.GetKey(KeyCode.G)) {
            return;
        }

        Player me = GameplayManager.LocalPlayer;

        Rigidbody chest = me.Bodyparts[1].Body;
        Rigidbody leftHand = me.Bodyparts[4].Body;
        Rigidbody rightHand = me.Bodyparts[7].Body;

        if (me == null || !me.Alive) {
            return;
        }

        Vector3 leftHandTarget = chest.position + chest.transform.right * 1f;
		Vector3 rightHandTarget = chest.position - chest.transform.right * 1f;

        MoveToward(leftHand, leftHandTarget, 1000f, 10f, 400f);
        MoveToward(rightHand, rightHandTarget, 1000f, 10f, 400f);
        
    }
}