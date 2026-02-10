using UnityEngine;

[CreateAssetMenu(menuName = "Bowling/BallData")]
public class BallData : ScriptableObject
{
    public string ballName;
    public float mass;
    public int baseScore;

    [Header("Physics")]
    public bool canBounce;

    public GameObject ballPrefab;
}
