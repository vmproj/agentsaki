using Cysharp.Threading.Tasks;
using System;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;


/// <summary>
/// 音声をストリーミング再生するためのヘルパークラス
/// </summary>
public class AudioLoader : MonoBehaviour
{
    /// <summary>
    /// 音声ファイルをAudioClipとしてダウンロードする
    /// </summary>
    /// <param name="uri">音声ファイルのURI</param>
    /// <param name="streaming">ストリーミング再生するかどうか</param>
    /// <returns>AudioClipを返すUniTask</returns>
    public static async UniTask<AudioClip> DownloadAudioClip(Uri uri, bool streaming)
    {
        // UnityWebRequestを使って音声ファイルをダウンロードする
        UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(uri, GetAudioType(uri));
        // ストリーミング再生するかどうかを設定する
        ((DownloadHandlerAudioClip)request.downloadHandler).streamAudio = streaming;

        // ダウンロードを開始する
        await request.SendWebRequest();

        // ダウンロードした音声ファイルをAudioClipとして返す
        if (request.result == UnityWebRequest.Result.Success) return DownloadHandlerAudioClip.GetContent(request);
        
        // エラーが発生した場合はnullを返す
        Debug.LogError(request.error);
        return null;
    }

    /// <summary>
    /// 音声ファイルの拡張子からAudioTypeを取得する
    /// </summary>
    /// <param name="uri">音声ファイルのURI</param>
    /// <returns>音声ファイルのAudioType</returns>
    private static AudioType GetAudioType(Uri uri)
    {
        // 拡張子によってAudioTypeを切り替える
        return Path.GetExtension(uri.ToString()).ToLower() switch
        {
            ".mp3" => AudioType.MPEG,
            ".ogg" => AudioType.OGGVORBIS,
            ".wav" => AudioType.WAV,
            _ => AudioType.UNKNOWN
        };
    }
}