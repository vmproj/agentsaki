using System;
using System.Collections.Generic;
using System.Linq;
using Config;
using Enum;
using Unity.Logging;
using UnityEngine;
using UnityEngine.Serialization;
using Util;

public class EmotionPlayController : MonoBehaviour
{
    [SerializeField] private SerializableDictionary<Emotion, AnimationClip> emotionToMotion = new();

    [SerializeField] private Animator animator;
    [SerializeField] private AnimationClip defaultClip;
    [SerializeField] private ConfigScriptableObject config;
    
    public void PlayEmotion(Emotion emotion)
    {
        if (animator == null) throw new ArgumentNullException(nameof(animator), "Animator is not set");
        if (defaultClip == null) Log.Warning("Default Clip is not set");
        
        AnimationClip clip = defaultClip;
        foreach (KeyValuePair<Emotion, AnimationClip> kvp in emotionToMotion.Where(kvp => kvp.Key == emotion))
        {
            clip = kvp.Value;
        }

        if (clip == null) throw new ArgumentException("Matching Animation Clip is not found.");
        animator.CrossFadeInFixedTime(clip.name, (float) config.EmotionTransitionTime, layer: 0);
        // animator.SetTrigger(clip.name);
    }
}