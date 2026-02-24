using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Detects horizontal AR planes and places the game world on tap.
/// Disables plane detection after placement to save performance.
/// </summary>
[RequireComponent(typeof(ARRaycastManager))]
public class ARPlacementManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ARRaycastManager  raycastManager;
    [SerializeField] private ARPlaneManager    planeManager;
    [SerializeField] private GameObject        gameWorldPrefab;
    [SerializeField] private GameObject        placementIndicator; // optional reticle

    private bool                   placed = false;
    private List<ARRaycastHit>     hits   = new List<ARRaycastHit>();
    private GameObject             spawnedWorld;

    // ══════════════════════════════════════════════════════════════════════

    void Awake()
    {
        // Auto-find components on XR Origin if not assigned in Inspector
        if (raycastManager == null)
            raycastManager = GetComponent<ARRaycastManager>();
        if (planeManager == null)
            planeManager = GetComponent<ARPlaneManager>();
    }

    void Update()
    {
        // Guard: wait until GameManager is ready
        if (GameManager.Instance == null) return;

        // Only accept placement input during Start state
        if (placed || GameManager.Instance.CurrentState != GameState.Start) return;

        UpdateIndicator();

        // Touch input (device)
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            TryPlace(Input.GetTouch(0).position);

        // Mouse click (Editor testing)
        if (Input.GetMouseButtonDown(0))
            TryPlace(Input.mousePosition);
    }

    // ── Private ────────────────────────────────────────────────────────────

    private void UpdateIndicator()
    {
        if (placementIndicator == null) return;
        if (raycastManager == null) return;

        if (raycastManager.Raycast(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f),
                                   hits, TrackableType.PlaneWithinPolygon))
        {
            placementIndicator.SetActive(true);
            placementIndicator.transform.SetPositionAndRotation(
                hits[0].pose.position, hits[0].pose.rotation);
        }
        else
        {
            placementIndicator.SetActive(false);
        }
    }

    private void TryPlace(Vector2 screenPos)
    {
        if (gameWorldPrefab == null)
        {
            Debug.LogError("[ARPlacementManager] Game World Prefab is not assigned in the Inspector!");
            return;
        }

        if (raycastManager == null) return;

        // In Editor there are no AR planes, so place at a default position for testing
#if UNITY_EDITOR
        Vector3 editorPos = new Vector3(0, 0, 2f); // 2m in front of camera
        spawnedWorld = Instantiate(gameWorldPrefab, editorPos, Quaternion.identity);
#else
        if (!raycastManager.Raycast(screenPos, hits, TrackableType.PlaneWithinPolygon)) return;
        var pose = hits[0].pose;
        spawnedWorld = Instantiate(gameWorldPrefab, pose.position, pose.rotation);
#endif

        // Stop scanning for new planes — performance optimization
        if (planeManager != null)
        {
            planeManager.enabled = false;
            foreach (var plane in planeManager.trackables)
                plane.gameObject.SetActive(false);
        }

        if (placementIndicator != null) placementIndicator.SetActive(false);

        placed = true;
        GameManager.Instance.StartGame();
    }

    /// <summary>Reset placement so the player can restart from the menu.</summary>
    public void Reset()
    {
        // Safely destroy the world if it exists
        if (spawnedWorld != null)
        {
            Destroy(spawnedWorld);
            spawnedWorld = null;
        }

        // Re-enable plane detection for next placement
        if (planeManager != null)
            planeManager.enabled = true;

        placed = false;
    }
}