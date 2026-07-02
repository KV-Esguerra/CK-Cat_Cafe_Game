using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] DayTimeData _dayTime;
    [SerializeField] public float DayLength;
    [SerializeField] public bool isDayPassing;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!isDayPassing) return;

        _dayTime.Time += Time.fixedDeltaTime;

        if (_dayTime.Time > DayLength)
        {
            _dayTime.Time = 0;
            _dayTime.Day++;
            isDayPassing = false;
        }
    }
}
