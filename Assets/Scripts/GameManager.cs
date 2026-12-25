using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI statusText;
    public Button scanButton;
    public Button towButton;
    public Button backOutButton;

    [Header("3D Objects")]
    public GameObject carP1;
    public CityAnimator cityAnimator;

    private bool isScanned = false;
    private bool isDeadlockResolved = false;

    void Start()
    {
        towButton.interactable = false;
        backOutButton.interactable = false;
        statusText.text = "Status: Unsafe (Deadlock)";
        statusText.color = Color.red;

        scanButton.onClick.AddListener(OnScanClicked);
        towButton.onClick.AddListener(OnTowClicked);
        backOutButton.onClick.AddListener(OnBackOutClicked);
    }

    void OnScanClicked()
    {
        if (isDeadlockResolved) return;
        isScanned = true;
        statusText.text = "Status: DEADLOCK DETECTED";
        statusText.color = Color.yellow;
        towButton.interactable = true;
        backOutButton.interactable = true;
        scanButton.interactable = false;
        cityAnimator.StartDeadlock();
    }

    void OnTowClicked()
    {
        if (!isScanned || isDeadlockResolved) return;
        carP1.SetActive(false);
        ResolveDeadlock("Process Terminated");
    }

    void OnBackOutClicked()
    {
        if (!isScanned || isDeadlockResolved) return;
        cityAnimator.BackOutCar(carP1.transform);
        ResolveDeadlock("Resource Preempted");
    }

    void ResolveDeadlock(string method)
    {
        isDeadlockResolved = true;
        statusText.text = "Status: SAFE\n" + method;
        statusText.color = Color.green;
        towButton.interactable = false;
        backOutButton.interactable = false;
        cityAnimator.StopDeadlock();
    }
}
