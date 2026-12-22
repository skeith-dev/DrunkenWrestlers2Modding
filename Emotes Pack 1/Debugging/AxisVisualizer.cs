using UnityEngine;
using DrunkenWrestlers2.Gameplay;

public class AxisVisualizer : MonoBehaviour {

    public int bodypartIndex = 0;
    public float axisLength = 0.5f;
    public float axisWidth = 0.015f;

    private LineRenderer xAxis;
    private LineRenderer yAxis;
    private LineRenderer zAxis;

    private Material axisMaterial;

    private void Start() {

        axisMaterial = new Material(
            Shader.Find("Sprites/Default")
        );

        xAxis = CreateAxis("X Axis", Color.red);
        yAxis = CreateAxis("Y Axis", Color.green);
        zAxis = CreateAxis("Z Axis", Color.blue);

    }

    private LineRenderer CreateAxis(string name, Color color) {

        GameObject axisObject = new GameObject(name);
        axisObject.transform.SetParent(transform);

        LineRenderer axis = axisObject.AddComponent<LineRenderer>();

        axis.useWorldSpace = true;
        axis.positionCount = 2;

        axis.startWidth = axisWidth;
        axis.endWidth = axisWidth;

        axis.sharedMaterial = axisMaterial;

        axis.startColor = color;
        axis.endColor = color;

        axis.enabled = false;

        return axis;

    }

    private void LateUpdate() {

        Player me = GameplayManager.LocalPlayer;

        if (me == null || !me.Alive) {
            SetAxesVisible(false);
            return;
        }

        Rigidbody body = me.Bodyparts[bodypartIndex].Body;

        if (body == null) {
            SetAxesVisible(false);
            return;
        }

        Transform bodyTransform = body.transform;
        Vector3 origin = bodyTransform.position;

        DrawAxis(xAxis, origin, bodyTransform.right);
        DrawAxis(yAxis, origin, bodyTransform.up);
        DrawAxis(zAxis, origin, bodyTransform.forward);

        SetAxesVisible(true);

    }

    private void DrawAxis(
        LineRenderer axis,
        Vector3 origin,
        Vector3 direction
    ) {

        axis.SetPosition(0, origin);
        axis.SetPosition(1, origin + direction * axisLength);

    }

    private void SetAxesVisible(bool visible) {

        xAxis.enabled = visible;
        yAxis.enabled = visible;
        zAxis.enabled = visible;

    }

    private void OnDestroy() {

        if (axisMaterial != null) {
            Destroy(axisMaterial);
        }

    }

}
