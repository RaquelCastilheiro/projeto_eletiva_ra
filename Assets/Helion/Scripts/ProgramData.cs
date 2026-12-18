using UnityEngine;
namespace Helion {
[System.Serializable] public struct Assignment { public string title,goal; public int[] visits; }
public class ProgramData:ScriptableObject {
 public Assignment[] missions;
 public string[] topics,notes;
 public float[] speeds;
 public float walkSpacing=.36f;
 public float autoTurn=7;
}}
