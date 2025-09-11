using UnityEngine;  // keep ONLY this

public class TimeHandling : MonoBehaviour
{
    [Header("Time Warp Settings")]
    public float minTimeScale = 0.1f;
    public float maxTimeScale = 100f;
    public float timeStep = 2f;

    void Update()
    {

        UniversalValues.time += Time.deltaTime * UniversalValues.timeScale;

        if (UnityEngine.Input.anyKeyDown) // force old Input
            Debug.Log("Any key pressed");

        // Increase time scale
        if (UnityEngine.Input.GetKeyDown(KeyCode.Period))
        {
            UniversalValues.timeScale *= timeStep;
            UniversalValues.timeScale = Mathf.Clamp(UniversalValues.timeScale, minTimeScale, maxTimeScale);
            Debug.Log($"Time Warp Increased: {UniversalValues.timeScale}x");
        }

        // Decrease time scale
        if (UnityEngine.Input.GetKeyDown(KeyCode.Comma))
        {
            UniversalValues.timeScale /= timeStep;
            UniversalValues.timeScale = Mathf.Clamp(UniversalValues.timeScale, minTimeScale, maxTimeScale);
            Debug.Log($"Time Warp Decreased: {UniversalValues.timeScale}x");
        }

        // Reset time scale
        if (UnityEngine.Input.GetKeyDown(KeyCode.R))
        {
            UniversalValues.timeScale = 1f;
            Debug.Log("Time Warp Reset to 1x");
        }
    }
}
