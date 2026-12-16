using UnityEngine;
using DrunkenWrestlers2.Gameplay;

public class TPose : MonoBehaviour {

    private void MoveToward(Rigidbody body, Vector3 target, float stiffness, float damping, float maxAcceleration) {

        if(body == null || body.isKinematic) {
            return;
        }

        Vector3 displacement = target - body.position;
        Vector3 acceleration = displacement * stiffness - body.velocity * damping;

        body.AddForce(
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
        Rigidbody head = me.Bodyparts[0].Body;
        Rigidbody rightHand = me.Bodyparts[7].Body;

        if (me == null || !me.Alive) {
            return;
        }

		Vector3 target = head.position + head.transform.forward * 1f;

        MoveToward(rightHand, target, 1000f, 10f, 400f);
        
    }
}