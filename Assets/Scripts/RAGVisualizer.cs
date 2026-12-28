using UnityEngine; 
public class RAGVisualizer : MonoBehaviour 
{ 
public Transform[] cars;   // P1..P5 
public Transform[] boxes;  // R1..R4 
public int[] holds = { 0, 1, 2, 3, -1 }; // box held, -1 = none 
public int[] wants = { 1, 2, 3, 0, 0 };  // box wanted, -1 = none 
int[] startHolds, startWants; 
void Awake() 
{ 
startHolds = (int[])holds.Clone(); 
startWants = (int[])wants.Clone(); 
} 
void Start() => Redraw(); 
public void Release(int car, bool removed) 
{ 
holds[car] = -1;
if (removed) wants[car] = -1; 
Redraw();}
public void ResetGraph() 
{ 
startHolds.CopyTo(holds, 0); 
startWants.CopyTo(wants, 0); 
Redraw();}
public bool HasCycle() 
{ 
for(int start = 0; start < cars.Length; start++) 
{ 
int car = start; 
for (int step = 0; step < cars.Length; step++) 
{
if (wants[car] < 0) break; 
car = System.Array.IndexOf(holds, wants[car]); 
if (car < 0) break; 
if (car == start) return true;}}
return false;}
void Redraw() 
{ 
foreach (Transform child in transform) Destroy(child.gameObject); 
for (int i = 0; i < cars.Length; i++) 
{ 
if (holds[i] >= 0) Arrow(boxes[holds[i]], cars[i], Color.red, 
0.4f); 
if (wants[i] >= 0) Arrow(cars[i], boxes[wants[i]], Color.yellow, 
0.3f);}} 
void Arrow(Transform from, Transform to, Color color, float height) 
{ 
var line = new GameObject("Arrow").AddComponent<LineRenderer>(); 
line.transform.SetParent(transform, false); 
line.useWorldSpace = false; 
line.material = new Material(Shader.Find("Universal Render Pipeline/Unlit")); 
line.material.color = color; 
float s = transform.lossyScale.x; 
Vector3 a = line.transform.InverseTransformPoint(from.position + 
Vector3.up * height * s); 
Vector3 b = line.transform.InverseTransformPoint(to.position + 
Vector3.up * height * s); 
line.positionCount = 4; 
line.SetPositions(new[] { a, Vector3.Lerp(a, b, 0.8f), 
Vector3.Lerp(a, b, 0.801f), b }); 
line.widthCurve = new AnimationCurve( 
new Keyframe(0f, 0.015f), new Keyframe(0.66f, 0.015f), 
new Keyframe(0.67f, 0.05f), new Keyframe(1f, 0f)); 
line.widthMultiplier = s;}}