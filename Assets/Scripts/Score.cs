using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerScore;
    [SerializeField] private Transform playerTransform;

    void Update()
    {
        playerScore.text = "Score : " + playerTransform.position.z.ToString("0");
    }
}
