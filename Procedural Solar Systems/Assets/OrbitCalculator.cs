using UnityEngine;

public class OrbitCalculator
{
    // Orbital elements (inputs you set once per planet)
    public double semiMajorAxis;   // a (in AU or Unity units)
    public double eccentricity;    // e (0 = circle)
    public double inclination;     // i (radians)
    public double ascendingNode;   // Ω (radians)
    public double argumentOfPeriapsis; // ω (radians)
    public double meanAnomalyAtEpoch;  // M0 (radians at t0)
    public double centralMass;     // Mass of central body (e.g. star)
    public double epochTime;       // t0 (reference time in seconds)

    // Gravitational constant (scaled if you want to shrink system)
    private const double G = 6.67430e-11;

    // Constructor
    public OrbitCalculator(
        double a, double e, double i, double Omega, double omega,
        double M0, double Mc, double t0)
    {
        semiMajorAxis = a * 1.495978707e+11; // 1 AU = 100 Unity meters
        eccentricity = e;
        inclination = i * Mathf.Deg2Rad;
        ascendingNode = Omega * Mathf.Deg2Rad;
        argumentOfPeriapsis = omega * Mathf.Deg2Rad;
        meanAnomalyAtEpoch = M0 * Mathf.Deg2Rad;
        centralMass = Mc * 5.97219e+24; // Earth masses to Kilogram !!!
        epochTime = t0;
    }

    // --- 1. Mean motion ---
    private double GetMeanMotion()
    {
        return System.Math.Sqrt(G * centralMass / System.Math.Pow(semiMajorAxis, 3));
    }

    // --- 2. Mean anomaly at time t ---
    private double GetMeanAnomaly(double t)
    {
        double n = GetMeanMotion();
        return meanAnomalyAtEpoch + n * (t - epochTime);
    }

    // --- 3. Solve Kepler’s equation (Newton-Raphson) ---
    private double SolveKeplerEquation(double M, double e, int maxIter = 50, double tol = 1e-6)
    {
        double E = M; // initial guess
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

    // --- 4. True anomaly ---
    private double GetTrueAnomaly(double E, double e)
    {
        double numerator = System.Math.Sqrt(1 + e) * System.Math.Sin(E / 2);
        double denominator = System.Math.Sqrt(1 - e) * System.Math.Cos(E / 2);
        return 2 * System.Math.Atan2(numerator, denominator);
    }

    // --- 5. Radius ---
    private double GetRadius(double a, double e, double theta)
    {
        return a * (1 - e * e) / (1 + e * System.Math.Cos(theta));
    }

    // --- 6 + 7. Final 3D position ---
    public Vector3 GetPositionAtTime(double t, Vector3 parentPosition = default)
    {
        // Step 1: Mean anomaly
        double M = GetMeanAnomaly(t);

        // Step 2: Solve for eccentric anomaly
        double E = SolveKeplerEquation(M, eccentricity);

        // Step 3: True anomaly
        double theta = GetTrueAnomaly(E, eccentricity);

        // Step 4: Distance from focus
        double r = GetRadius(semiMajorAxis, eccentricity, theta);

        // Step 5: Position in orbital plane
        double xOrb = r * System.Math.Cos(theta);
        double yOrb = r * System.Math.Sin(theta);

        // Step 6: Rotate into 3D space
        double cosO = System.Math.Cos(ascendingNode);
        double sinO = System.Math.Sin(ascendingNode);
        double cosi = System.Math.Cos(inclination);
        double sini = System.Math.Sin(inclination);
        double cosw = System.Math.Cos(argumentOfPeriapsis);
        double sinw = System.Math.Sin(argumentOfPeriapsis);

        double Z = r * (cosO * System.Math.Cos(theta + argumentOfPeriapsis)
                        - sinO * System.Math.Sin(theta + argumentOfPeriapsis) * cosi);
        double X = r * (sinO * System.Math.Cos(theta + argumentOfPeriapsis)
                        + cosO * System.Math.Sin(theta + argumentOfPeriapsis) * cosi);
        double Y = r * (sini * System.Math.Sin(theta + argumentOfPeriapsis));

        // Step 7: Add parent position
        Vector3 moonPosition = new Vector3((float)X, (float)Y, (float)Z) * UniversalValues.worldScale;
        return moonPosition + parentPosition;
    }

}