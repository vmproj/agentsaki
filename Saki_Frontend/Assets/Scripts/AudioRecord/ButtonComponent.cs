using System.IO;
using Interfaces;
using UniRx;
using UnityEngine;

namespace AudioRecord
{
    public class ButtonComponent : MonoBehaviour, IAudioRecordSubject
    {
        // TODO: Implement ButtonComponent
        public Subject<Stream> AudioRecordSubject { get; set; }
    }
}