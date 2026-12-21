namespace Enum
{
    public enum Emotion
    {
        Neutral,
        Angry,
        Disgust,
        Fear,
        Happy,
        Sad,
        Surprise
    }

    public static class EmotionsExt
    {
        public static string ToStringFromEmotions(Emotion emotion)
        {
            return emotion switch
            {
                Emotion.Neutral => "Neutral",
                Emotion.Angry => "Angry",
                Emotion.Disgust => "Disgust",
                Emotion.Fear => "Fear",
                Emotion.Happy => "Happy",
                Emotion.Sad => "Sad",
                Emotion.Surprise => "Surprise",
                _ => "Unknown"
            };
        }

        public static Emotion ToEmotionFromString(string str)
        {
            return str switch
            {
                "Neutral" => Emotion.Neutral,
                "Angry" => Emotion.Angry,
                "Disgust" => Emotion.Disgust,
                "Fear" => Emotion.Fear,
                "Happy" => Emotion.Happy,
                "Sad" => Emotion.Sad,
                "Surprise" => Emotion.Surprise,
                _ => Emotion.Neutral
            };
        }
    }
}