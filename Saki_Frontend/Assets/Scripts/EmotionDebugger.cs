using System;
using Enum;
using UnityEngine;
using UnityEngine.UI;

public class EmotionDebugger: MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private EmotionPlayController emotionPlayController;
    
    public void Start()
    {
        Array emotions = System.Enum.GetValues(typeof(Emotion));
        
        switch (emotions.Length)
        {
            case 0:
                return;
            case 1:
                break;
            default:
            {
                for (int i = 1; i < emotions.Length; i++)
                {
                    var newButton = Instantiate(button, button.transform.parent);
                    Emotion emotion = (Emotion) emotions.GetValue(i);
                    newButton.onClick.AddListener(() => emotionPlayController.PlayEmotion(emotion));
                    newButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().SetText(emotion.ToString());
                }
                break;
            }
        }

        button.onClick.AddListener(() => emotionPlayController.PlayEmotion((Emotion) emotions.GetValue(0)));
        button.GetComponentInChildren<TMPro.TextMeshProUGUI>().SetText(emotions.GetValue(0).ToString());
    }
}