using UnityEngine;
using DrunkenWrestlers2.Gameplay;

public class TPose : MonoBehaviour {
    public float force = 200f;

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

        if (!Input.GetKeyDown(KeyCode.G)) {
            return;
        }

        Player me = GameplayManager.LocalPlayer;
        Rigidbody rightHand = me.Bodyparts[7].Body;

        if (me == null || !me.Alive) {
            return;
        }

        // Camera look direction, flat on the ground
        Vector3 dir = Vector3.up;
        MoveToward(rightHand, dir, 100f, 10f, 80f);
        
    }
}