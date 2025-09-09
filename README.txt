How to use:
```
// Example: Earth around Sun
OrbitCalculator earth = new OrbitCalculator(
    a: 1.496e11,      // 1 AU in meters
    e: 0.0167,        // eccentricity
    i: 0.00005,       // inclination (rad)
    Omega: 0.0,       // ascending node
    omega: 102.9372 * Mathf.Deg2Rad, // argument of periapsis
    M0: 0.0,          // mean anomaly at epoch
    Mc: 1.989e30,     // mass of Sun in kg
    t0: 0.0           // reference epoch
);

// Get position at 1 day (in seconds)
Vector3 pos = earth.GetPositionAtTime(86400.0);
Debug.Log("Earth pos: " + pos);
```