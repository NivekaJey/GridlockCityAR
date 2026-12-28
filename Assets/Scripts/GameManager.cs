using UnityEngine; 
using UnityEngine.UI; 
using TMPro; 
public class GameManager : MonoBehaviour 
{ 
public TextMeshProUGUI statusText; 
public Button scanButton, towButton, backOutButton, resetButton; 
public GameObject carP1; 
public CityAnimator cityAnimator; 
public RAGVisualizer graph; 
bool backedOut;
void Start() 
{ 
scanButton.onClick.AddListener(Scan); 
towButton.onClick.AddListener(Tow); 
backOutButton.onClick.AddListener(BackOut); 
resetButton.onClick.AddListener(ResetCity); 
Ready();}
void Ready() 
{ 
SetStatus("Status: not scanned yet", Color.white); 
scanButton.interactable = true; 
towButton.interactable = backOutButton.interactable = false;}
void Scan() 
{ 
bool deadlock = graph.HasCycle(); 
SetStatus(deadlock ? "DEADLOCK: cycle found" : "SAFE: no cycle", 
deadlock ? Color.red : Color.green); 
towButton.interactable = backOutButton.interactable = deadlock; 
scanButton.interactable = false; 
if (deadlock) cityAnimator.StartDeadlock();} 
void Tow() 
{ 
carP1.SetActive(false); 
graph.Release(0, true); 
Resolve("P1 terminated (tow truck)");} 
void BackOut() 
{ 
backedOut = true; 
cityAnimator.MoveCar(0, new Vector3(0, 0, -0.5f)); 
graph.Release(0, false); 
Resolve("P1 preempted (backed out)");} 
void Resolve(string method) 
{
cityAnimator.StopDeadlock(); 
SetStatus("SAFE\n" + method, Color.green); 
towButton.interactable = backOutButton.interactable = false;} 
void ResetCity() 
{ 
carP1.SetActive(true); 
if (backedOut) cityAnimator.MoveCar(0, new Vector3(0, 0, 0.5f)); 
backedOut = false; 
cityAnimator.StopDeadlock(); 
graph.ResetGraph(); 
Ready();} 
void SetStatus(string text, Color color) 
{ 
statusText.text = text; 
statusText.color = color;}}