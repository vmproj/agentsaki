"""This file contains code related to text-to-speech conversion.

Synthesize an engaging voice with Style-Bert-VITS2!

References:
- https://github.com/litagin02/Style-Bert-VITS2
- https://note.com/sirodon_256/n/n40b2b1bd5aca

"""

import os
import wave
from pathlib import Path
import json 

import torch
from huggingface_hub import hf_hub_download
from numpy import ndarray
from src.utils import Emotion
from style_bert_vits2.constants import Languages
from style_bert_vits2.nlp import bert_models
from style_bert_vits2.tts_model import TTSModel

# Load the model into this script

bert_models.load_model(Languages.JP, "ku-nlp/deberta-v2-large-japanese-char-wwm")
bert_models.load_tokenizer(Languages.JP, "ku-nlp/deberta-v2-large-japanese-char-wwm")


# If the file does not exist,
# create a folder and load the model into this app.

MODEL_NAME = "Saki-all20"

tts_assets_root = Path("model_assets")
saki_assets_root = Path.joinpath(tts_assets_root, MODEL_NAME)

TTS_MODEL_FILE = "Saki-all20.safetensors"
TTS_CONFIG_FILE = "config.json"
TTS_STYLE_FILE = "style_vectors.npy"


if saki_assets_root.exists():
    print(f"Use the model {MODEL_NAME}.")
else:
    print(f'there is no folder "model_assets/{MODEL_NAME}".')
    print("Use the model jvnv-F1-jp temporarily.")

    MODEL_NAME = "jvnv-F1-jp"
    TTS_MODEL_FILE = "jvnv-F1-jp_e160_s14000.safetensors"

    for file in [TTS_MODEL_FILE, TTS_CONFIG_FILE, TTS_STYLE_FILE]:
        hf_hub_download(
            "litagin/style_bert_vits2_jvnv",
            os.path.join(MODEL_NAME, file),
            local_dir="model_assets",
        )


# Initialize the model
# If CUDA can be used, use it

if torch.cuda.is_available():
    print("Initialize the model using CUDA.")
    device = "cuda"
else:
    print("Initialize the model using CPU.")
    device = "cpu"

tts_model = TTSModel(
    model_path=os.path.join(tts_assets_root, MODEL_NAME, TTS_MODEL_FILE),
    config_path=os.path.join(tts_assets_root, MODEL_NAME, TTS_CONFIG_FILE),
    style_vec_path=os.path.join(tts_assets_root, MODEL_NAME, TTS_STYLE_FILE),
    device=device,
)


# Process with temporary data to reduce response time

_ = tts_model.infer("あ")

# Load relationship between utils.Emotions and styles from setting file
with open("src/tts_setting.json","r") as f:
    decodedJson = json.load(f)
    emotionToStyle = decodedJson["emotionToStyle"]
    EMOTION_TO_STYLE = { Emotion[k]:v for k,v in emotionToStyle.items()}




def save_audio_file(sr: int, audio: ndarray, file_name: str):
    os.makedirs(os.path.dirname(file_name), exist_ok=True)
    with wave.open(file_name, "wb") as buffer:
        buffer.setparams(
            (
                1,  # the number of channels
                2,  # the sample width to 2 bytes
                sr,  # sampling rate
                len(audio),  # the number of frames
                "NONE",  # the compression type is
                "not compressed",  # the compression description
            )
        )
        buffer.writeframes(audio.tobytes())


def text_to_speech(
    text: str, audio_path: str, emotion: Emotion
):  # TODO: generate audio with emotion
    """Convert text to speech and save the audio file to the specified path.

    Parameters
    ----------
    text : str
        The text to be converted to speech.
    audio_path : str
        The path to save the audio file.
    emotion : Emotion
        The emotion to be used with speech synthesis.
    """

    if not MODEL_NAME == "jvnv-F1-jp":
        sr, audio = tts_model.infer(text, style=EMOTION_TO_STYLE[emotion])
    else:
        sr, audio = tts_model.infer(text)

    save_audio_file(sr, audio, audio_path)

    print(f"{audio_path=}")
