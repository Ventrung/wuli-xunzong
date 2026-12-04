using System.Collections.Generic;
using UnityEngine;

public class BeamManager : MonoBehaviour
{
    public static BeamManager Instance;

    [Header("ต๗สิ")]
    public bool showAllBeams = true;

    public List<LightBeamController> activeBeams = new List<LightBeamController>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

    }

    void OnDrawGizmos()
    {
        if (!showAllBeams || !Application.isPlaying) return;

        Gizmos.color = Color.yellow;
        foreach (var beam in activeBeams)
        {
            for (int i = 0; i < beam.linePoints.Count - 1; i++)
            {
                Gizmos.DrawLine(beam.linePoints[i], beam.linePoints[i + 1]);
            }
        }
    }
}