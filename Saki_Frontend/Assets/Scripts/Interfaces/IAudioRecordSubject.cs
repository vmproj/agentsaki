using System;
using System.IO;
using UniRx;

namespace Interfaces
{
    public interface IAudioRecordSubject
    {
        public Subject<Stream> AudioRecordSubject { get; set; }
    }
}