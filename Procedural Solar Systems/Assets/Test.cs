using UnityEngine;

public class Test : MonoBehaviour
{
    [Header("Orbital Parameters (double precision)")]

    [Tooltip("Semi-major axis of the orbit (in AU or Unity units).")]
    public double semiMajorAxis = 1.0; // Earth = 1 AU

    [Tooltip("How stretched the orbit is (0 = circle, closer to 1 = very elongated).")]
    public double eccentricity = 0.0167;

    [Tooltip("Tilt of the orbit relative to the reference plane, in degrees.")]
    public double inclination = 0.0;

    [Tooltip("Longitude of the ascending node, in degrees.")]
    public double ascendingNode = 0.0;

    [Tooltip("Argument of periapsis, in degrees.")]
    public double argumentOfPeriapsis = 0.0;

    [Tooltip("Mean anomaly at epoch, in degrees.")]
    public double meanAnomalyAtEpoch = 0.0;

    [Tooltip("Mass of the central body being orbited, in kilograms.")]
    public double centralMass = 1.989e30;

    [Tooltip("Reference epoch time in seconds.")]
    public double epochTime = 0.0;

    private OrbitCalculator earth;

    public Transform parentBody;


    void Update()
    {
        // Initialize calculator with double precision values
        earth = new OrbitCalculator(
            semiMajorAxis,
            eccentricity,
            inclination,
            ascendingNode,
            argumentOfPeriapsis,
            meanAnomalyAtEpoch,
            centralMass,
            epochTime
        );
        // Get position at current Time.time
        Vector3 pos = earth.GetPositionAtTime(UniversalValues.time, parentBody.position);

        // Draw line from parent to moon
        Debug.DrawLine(parentBody.position, pos, Color.green);

        // Draw projection on XZ plane relative to parent
        Vector3 posXZ = new Vector3(pos.x, parentBody.position.y, pos.z);
        Debug.DrawLine(parentBody.position, posXZ, Color.blue);

        // Draw vertical line from XZ plane to actual position
        Debug.DrawLine(posXZ, pos, Color.yellow);

    }
}
