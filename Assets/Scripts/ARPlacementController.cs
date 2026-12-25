using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARRaycastManager))]
public class ARPlacementController : MonoBehaviour
{
    public GameObject objectToPlace;

    public GameObject hint;

    [SerializeField] private TextMeshProUGUI placementHint;

    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private ARRaycastManager raycastManager;
    private GameObject spawnedObject;

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();

#if UNITY_EDITOR
        if (placementHint != null)
        {
            placementHint.text = "Hold right-click to look at the floor.\nLeft-click a detected surface to place the city.";
        }
#endif
    }

    void Update()
    {
        if (spawnedObject != null || objectToPlace == null)
            return;

        Vector2 position;
        var touch = Touchscreen.current?.primaryTouch;
        if (touch != null && touch.press.wasPressedThisFrame)
        {
            position = touch.position.ReadValue();
        }
#if UNITY_EDITOR
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            position = Mouse.current.position.ReadValue();
        }
#endif
        else
        {
            return;
        }

        if (!raycastManager.Raycast(position, hits, TrackableType.PlaneWithinPolygon))
            return;

        Pose hitPose = hits[0].pose;
        spawnedObject = Instantiate(objectToPlace, hitPose.position, hitPose.rotation);
        spawnedObject.transform.localScale = Vector3.one * 0.2f;
        if (hint != null) hint.SetActive(false);
        if (placementHint != null)
            placementHint.gameObject.SetActive(false);
    }
}
