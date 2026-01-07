using System.Collections;
using TMPro;
using UnityEngine;

public class UICountDown : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI countDownText;
    public float countDownTime = 3f;

    void Start()
    {
        countDownText.text = countDownTime.ToString("F0");
        StartCoroutine(CountDown());
    }
    IEnumerator CountDown()
    {
        float currentTime = countDownTime;
        while (currentTime > 0)
        {
            countDownText.text = currentTime.ToString("F0");
            yield return new WaitForSecondsRealtime(1f);
            currentTime--;
        }
        countDownText.text = "Start!";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
