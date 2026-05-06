using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ARFloorSpawner : MonoBehaviour
{
    [SerializeField] private GameObject foxPrefab;
    private GameObject spawnedFox;
    private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        // Check for screen touch
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                // Shoot a raycast from the touch position
                if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                {
                    // Get the hit position on the floor
                    Pose hitPose = hits[0].pose;

                    if (spawnedFox == null)
                    {
                        // Spawn the fox at the floor position
                        spawnedFox = Instantiate(foxPrefab, hitPose.position, hitPose.rotation);
                    }
                    else
                    {
                        // Move the existing fox to the new touch position
                        spawnedFox.transform.position = hitPose.position;
                    }
                }
            }
        }
    }
}