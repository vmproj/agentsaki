"""This file contains code related to dialogue generation.

実験用

References:
- https://googleapis.github.io/python-genai/

"""

import json
import os
from pathlib import Path

from dotenv import load_dotenv
from google import genai
from google.genai import types
from src.utils import Emotion

# .env ファイルから環境変数を読み込む
# (GOOGLE_APPLICATION_CREDENTIALS, GCP_PROJECT_ID, GCP_LOCATION, GEMINI_MODEL_NAME)
# GOOGLE_APPLICATION_CREDENTIALS はコード内で明示的に参照しなくても、
# google-genai ライブラリが内部で自動的に読み込んで認証に使う。
# このファイルは src/ 配下にあり、.env はプロジェクトルート(main.pyと同じ階層)にあるため、
# 1つ上の階層を指定して確実に読み込む。
dotenv_path = Path(__file__).resolve().parent.parent / ".env"
load_dotenv(dotenv_path=dotenv_path)

client = genai.Client(
    vertexai=True,
    project=os.environ["GCP_PROJECT_ID"],
    location=os.environ["GCP_LOCATION"],
)

# 使用するモデル名
MODEL_NAME = os.environ.get("GEMINI_MODEL_NAME", "gemini-3.5-flash-lite")

# The dict of {valid emotion tags: emotions corresponding to tags}
EMOTION_TAGS = {
    "(Happy)"   :   Emotion.happy,
    "(Neutral)" :   Emotion.neutral,
    "(Angry)"   :   Emotion.angry,
    "(Sad)"     :   Emotion.sad
}
# When gemini's response doesn't contain a valid emotion tag, DEFAULT_EMOTION is used.
DEFAULT_EMOTION = Emotion.neutral

# 実験設定を読み込む
CONFIG_PATH = Path("src/experiment_config.json")

with CONFIG_PATH.open("r", encoding="utf-8") as f:
    EXPERIMENT_CONFIG = json.load(f)

# Persona prompt
PERSONA_PROMPT_PATH = Path(EXPERIMENT_CONFIG["persona_prompt"])
SAKI_PERSONA = PERSONA_PROMPT_PATH.read_text(encoding="utf-8")

# Emotion expression ON/OFF
EMOTION_EXPRESSION = EXPERIMENT_CONFIG["emotion_expression"]


def _to_gemini_contents(history: list[dict[str, str]]) -> list[types.Content]:
    """Convert OpenAI-style history (system/user/assistant) into Gemini's Content list.

    Note: Gemini has no "system" role in `contents`; system messages are passed
    separately via `system_instruction`, so they are skipped here.
    """
    role_map = {"user": "user", "assistant": "model"}
    contents: list[types.Content] = []
    for turn in history:
        role = turn.get("role")
        if role not in role_map:
            continue
        contents.append(
            types.Content(
                role=role_map[role],
                parts=[types.Part.from_text(text=turn["content"])],
            )
        )
    return contents


def generate_response(user_input: str, history: list[dict[str, str]]) -> tuple[str, Emotion]:
    """Generate a response based on the user input.

    Parameters
    ----------
    user_input : str
        The user's input text.
    history : list[dict[str, str]]
        The history of conversation.
        Each dict is of the form below:
        {
            "role": "system" | "user" | "assistant",
            "content": inital prompt | user's input text | system's response text
        }

    Returns
    -------
    str
        The system's response text.
    Emotion
        The system's response Emotion.
    """

    # 対話履歴をGemini用のcontentsに変換(system役はsystem_instructionに分離)
    contents = _to_gemini_contents(history)
    contents.append(
        types.Content(role="user", parts=[types.Part.from_text(text=user_input)])
    )
    print("model = ", MODEL_NAME)
    # 応答の取得
    response = client.models.generate_content(
        model=MODEL_NAME,
        contents=contents,
        config=types.GenerateContentConfig(
            system_instruction=SAKI_PERSONA,
            thinking_config=types.ThinkingConfig(thinking_level="minimal"), #3.1用推論速度を優先
            # 最大のトークン
            max_output_tokens=300,
            # 乱雑さ
            temperature=1.1,
        ),
    )
    message_with_emotion: str = response.text

    # If message_with_emotion contains an emotion tag at last, separate it into message and tag.
    # In that case, saki_emotion will be the emotion corresponding to the emotion tag.
    # Otherwise, DEFAULT_EMOTION is used as saki_emotion,
    # and since it does not seem to have an emotion tag,
    # the entire message_with_emotion is used as saki_message.
    generated_emotion = DEFAULT_EMOTION
    saki_message = message_with_emotion

    for tag, emotion in EMOTION_TAGS.items():
        if message_with_emotion.endswith(tag):
            saki_message = message_with_emotion.removesuffix(tag)
            generated_emotion = emotion
            break

    # Emotion OFFの場合は、実際に表出する感情をNeutralに固定    
    if EMOTION_EXPRESSION:
        saki_emotion = generated_emotion
    else:
        saki_emotion = Emotion.neutral

    print(
        f"generated_emotion={generated_emotion},"
        f"output_emotion={saki_emotion},"
        f"emotion_expression={EMOTION_EXPRESSION}"
    )

    return saki_message, saki_emotion