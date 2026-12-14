using UnityEngine;
using DrunkenWrestlers2.Gameplay;

public class JumpTest : MonoBehaviour
{
    public float force = 200f;

    private void Update()
    {
        Player me = GameplayManager.LocalPlayer;
        if (me == null || !me.Alive || !Input.GetKeyDown(KeyCode.G))
            return;

        // Camera look direction, flat on the ground
        Vector3 dir = Vector3.up;

        me.Bodyparts[12].Body.AddForce(dir * force, ForceMode.VelocityChange);
        me.Bodyparts[15].Body.AddForce(dir * force, ForceMode.VelocityChange);
    }
}