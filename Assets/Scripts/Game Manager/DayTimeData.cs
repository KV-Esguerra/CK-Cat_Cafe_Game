using UnityEngine;

[CreateAssetMenu(fileName = "DayTimeData", menuName = "Data/Day Time")]
public class DayTimeData : ScriptableObject
{
    [SerializeField] int _Day;
    public int Day { get =>  _Day; set => _Day = value; }
    [SerializeField] float _Time;
    public float Time { get => _Time; set => _Time = value; }
}
