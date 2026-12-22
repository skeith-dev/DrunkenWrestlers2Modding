using UnityEngine;
using DrunkenWrestlers2.Gameplay;

public static class AxisVisualizer {

    public static float axisLength = 1f;

    public static void drawRigidbodyAxis(Rigidbody rigidbody) {

        Vector3 origin = rigidbody.transform.position;

        Debug.DrawRay(origin, rigidbody.transform.right * axisLength, Color.red);
        Debug.DrawRay(origin, rigidbody.transform.up * axisLength, Color.green);
        Debug.DrawRay(origin, rigidbody.transform.forward * axisLength, Color.blue);

    }

}
