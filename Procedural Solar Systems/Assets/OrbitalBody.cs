using UnityEngine;

public class OrbitalBody : MonoBehaviour
{
    [Header("Orbital Elements")]
    public double semiMajorAxis = 1.0;   // in AU
    [Range(0, 1)]
    public double eccentricity = 0.0;
    public double inclination = 0.0;     // degrees
    public double ascendingNode = 0.0;   // Ω, degrees
    public double argumentOfPeriapsis = 0.0; // ω, degrees
    public double meanAnomalyAtEpoch = 0.0;  // M0, degrees
    public double epochTime = 0.0;       // reference time in seconds

    [Header("Orbit Settings")]
    public OrbitalBody parentBody;          // object to orbit around
    public bool updateOrbit = true;
    public double mass = 1.0;     // in Earth masses

    // Constants
    private const double G = 6.67430e-11;

    private void Update()
    {
        if (updateOrbit)
        {
            transform.position = CalculateOrbitPosition(UniversalValues.time, parentBody != null ? parentBody.transform.position : Vector3.zero);
        }
    }

    private double GetMeanMotion()
    {
        double aMeters = semiMajorAxis * 1.495978707e11; // AU to meters
        double massKg = parentBody.mass * 5.97219e24;        // Earth masses to kg
        return System.Math.Sqrt(G * massKg / System.Math.Pow(aMeters, 3));
    }

    private double GetMeanAnomaly(double t)
    {
        double n = GetMeanMotion();
        return meanAnomalyAtEpoch * Mathf.Deg2Rad + n * (t - epochTime);
    }

    private double SolveKeplerEquation(double M, double e, int maxIter = 50, double tol = 1e-6)
    {
        double E = M;
        for (int i = 0; i < maxIter; i++)
        {
            double f = E - e * System.Math.Sin(E) - M;
            double fPrime = 1 - e * System.Math.Cos(E);
            double delta = f / fPrime;
            E -= delta;
            if (System.Math.Abs(delta) < tol) break;
        }
        return E;
    }

    private double GetTrueAnomaly(double E, double e)
    {
        double numerator = System.Math.Sqrt(1 + e) * System.Math.Sin(E / 2);
        double denominator = System.Math.Sqrt(1 - e) * System.Math.Cos(E / 2);
        return 2 * System.Math.Atan2(numerator, denominator);
    }

    private double GetRadius(double a, double e, double theta)
    {
        return a * (1 - e * e) / (1 + e * System.Math.Cos(theta));
    }

    private Vector3 CalculateOrbitPosition(double t, Vector3 parentPosition)
    {
        double M = GetMeanAnomaly(t);
        double E = SolveKeplerEquation(M, eccentricity);
        double theta = GetTrueAnomaly(E, eccentricity);
        double r = GetRadius(semiMajorAxis * 1.495978707e11, eccentricity, theta);

        // Orbital plane coordinates
        double xOrb = r * System.Math.Cos(theta);
        double yOrb = r * System.Math.Sin(theta);

        // Convert angles to radians
        double iRad = inclination * Mathf.Deg2Rad;
        double ΩRad = ascendingNode * Mathf.Deg2Rad;
        double ωRad = argumentOfPeriapsis * Mathf.Deg2Rad;

        // 3D rotation
        double cosO = System.Math.Cos(ΩRad);
        double sinO = System.Math.Sin(ΩRad);
        double cosi = System.Math.Cos(iRad);
        double sini = System.Math.Sin(iRad);
        double cosw = System.Math.Cos(ωRad);
        double sinw = System.Math.Sin(ωRad);

        double X = r * (cosO * System.Math.Cos(theta + ωRad) - sinO * System.Math.Sin(theta + ωRad) * cosi);
        double Y = r * (sini * System.Math.Sin(theta + ωRad));
        double Z = r * (sinO * System.Math.Cos(theta + ωRad) + cosO * System.Math.Sin(theta + ωRad) * cosi);

        // Convert to Unity units (optional: scale down to reasonable scene size)
        Vector3 position = new Vector3((float)X, (float)Y, (float)Z) * UniversalValues.worldScale;

        return position + parentPosition;
    }
}
