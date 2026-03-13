using UnityEngine;

[CreateAssetMenu(fileName = "BallData", menuName = "Pool/BallData")]
public class BallData : ScriptableObject
{
    public int ballNumber;
    public string displayName;
    public BallTypes ballType;
    public Material ballMaterial;
}
