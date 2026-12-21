"""This file contains code related to speech-to-text conversion.

References:
- https://platform.openai.com/docs/api-reference/introduction
- https://huggingface.co/FunAudioLLM/SenseVoiceSmall

"""

import openai
import torch
from fastapi import HTTPException

API_SST_MODEL_NAME = "whisper-1"
GPU_SST_MODEL_NAME =  "FunAudioLLM/SenseVoiceSmall"

if torch.cuda.is_available():
    from funasr import AutoModel
    from funasr.utils.postprocess_utils import rich_transcription_postprocess

    sst_model = AutoModel(
        model=GPU_SST_MODEL_NAME,
        device="cuda:0",
        hub="hf",   
        disable_update=True,
    )

def speech_to_text_by_gpu(audio_path: str) -> str:
    """Load an audio file to text using a GPU.

    Parameters
    ----------
    audio_path : str
        The path to the audio file.

    Returns
    -------
    str
        The transcribed text.
    """
    try:
        res = sst_model.generate(
            input=audio_path,
            cache={},
            language="ja",
            use_itn=True,
            batch_size_s=60
        )
        return rich_transcription_postprocess(res[0]["text"])
    except Exception as e:
        raise HTTPException(status_code=500, detail=f"GPU SST error: {e}")


def speech_to_text_by_api(audio_path: str) -> str:
    """Load an audio file to text using OpenAI's Speech-to-Text API.

    Parameters
    ----------
    audio_path : str
        The path to the audio file.

    Returns
    -------
    str
        The transcribed text.

    Raises
    ------
    HTTPException
        API rate limit exceeded.
    HTTPException
        Other OpenAI API errors.
    """
    client = openai.OpenAI()
    try:
        with open(audio_path, "rb") as f:
            transcription = client.audio.transcriptions.create(
                file=f,
                model="whisper-1",
                language="ja",  # will improve accuracy and latency
            )
        return transcription.text
    except openai.RateLimitError:
        raise HTTPException(
            status_code=429,
            detail="API rate limit exceeded. Please check your OpenAI plan and billing details.",
        )
    except openai.OpenAIError as e:
        raise HTTPException(status_code=500, detail=f"OpenAI API error: {e}")


def speech_to_text(audio_path: str) -> str:
    """Load an audio file and transcribe it to text.

    Parameters
    ----------
    audio_path : str
        The path to the audio file.

    Returns
    -------
    str
        The transcribed text.
    """
    if torch.cuda.is_available():
        return speech_to_text_by_gpu(audio_path)
    else:
        return speech_to_text_by_api(audio_path)