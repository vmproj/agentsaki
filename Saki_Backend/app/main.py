import datetime
import os
import time
from typing import Annotated, List

import openai
from dotenv import load_dotenv
from fastapi import FastAPI, File, Form, UploadFile, status
from fastapi.responses import FileResponse, HTMLResponse, JSONResponse
from pydantic import BaseModel, Json, ValidationError
from src.dialogue_ex import generate_response
from src.speech_to_text_sensevoice import speech_to_text
from src.text_to_speech import text_to_speech
from src.utils import JST, ConversationLogger, Emotion, exec_timer, save_upload_file

load_dotenv()
openai.api_key = os.environ.get("OPENAI_API_KEY")


def _now_str() -> str:
    """Return the current time in Japan Standard Time (JST) as a
    human-readable string with milliseconds."""
    return datetime.datetime.now(JST).strftime("%Y-%m-%d %H:%M:%S.%f")[:-3]


app = FastAPI()

# Directory of this file (main.py), so the log folder is always created
# next to main.py no matter where the server is launched from.
BASE_DIR = os.path.dirname(os.path.abspath(__file__))
LOG_DIR = os.path.join(BASE_DIR, "log")

# Created once, at server startup. The CSV log file this creates is named
# after the current time (see ConversationLogger in src/utils.py).
conversation_logger = ConversationLogger(log_dir=LOG_DIR)

# A type definition for response of /audio(POST)
class TalkResponse(BaseModel):
    user_audio_url: str     # The path of audio file contianing user's voice
    transcription: str      # The transcription of user's voice
    system_response: str    # The response text of system
    system_audio_url: str   # The path of audio file containing Saki's response voice
    emotion: Emotion        # The emotion of Saki about response text
    response_time: float    # The elapsed time in API response

@app.get("/", response_class=HTMLResponse)
async def index():
    with open("./static/index.html", "r") as file:
        html_content = file.read()
    return HTMLResponse(content=html_content, status_code=200)

# A type definition for request of /audio(POST)
class History(BaseModel):
    role: str
    content: str

class HistoryList(BaseModel):
    history: List[History]


@app.post("/audio")
async def upload_audio(
    user_audio_file: UploadFile = File(...),
    history: Annotated[Json, Form()] = "[]"
) -> TalkResponse:
    """
    Upload a user's voice and a conversation history to get talk responses.
    Input parameters are sent as Form data.

    Parameters
    ----------
    user_audio_file : UploadFile
        The audio file containing user's input voice.
    history : Annotated[list[dict[str, str]], Form()]
        The history of conversation.
        Each dict is of the form below:
        {
            "role": "system" | "user" | "assistant",
            "content": inital prompt | user's input text | system's response text
        }

    Returns
    -------
    response: TalkResponse
        The json contains the talk response and some additional information.
    """

    # Return 422 (Unprocessable Entity) if history is not List[History]
    try:
        HistoryList(history=history)
    except ValidationError as e:
        return JSONResponse(status_code=status.HTTP_422_UNPROCESSABLE_ENTITY, content={})   

    start_time = time.time()

    # The audio upload having finished is the first point at which the
    # server can tell the user's utterance has ended.
    user_utterance_end_time = _now_str()

    user_audio_path = f"audio/users/{user_audio_file.filename}"
    print(f"{user_audio_path=}")

    # Save the uploaded audio file
    save_upload_file(user_audio_file, user_audio_path)

    # Recognize the audio file using OpenAI's Speech-to-Text API

    # This code has been temporarily commented to test text_to_speech().
    with exec_timer("speech_to_text"):
        asr_start_time = time.time()
        transcription = speech_to_text(user_audio_path)
        asr_end_timestamp = time.time()
        asr_duration = asr_end_timestamp - asr_start_time
        asr_end_time = _now_str()
        print(f"{transcription=}")
        # If transcription is empty string, return 422
        if transcription == "":
            return JSONResponse(status_code=status.HTTP_422_UNPROCESSABLE_ENTITY, content={})

    # Make a system response based on the user's transcription
    # Should be implement multiple turn conversation
    with exec_timer("generate_response"):
        system_response, emotion = generate_response(transcription, history)
        print(f"{system_response=}")
        print(f"emotion={str(emotion.value)}")

    # Save the system response as an audio file

    # This code has been temporarily changed to test text_to_speech().
    # These variables are assigned in temporary values.
    system_audio_path = f"audio/system/{user_audio_file.filename}"
    with exec_timer("text_to_speech"):
        text_to_speech(system_response, system_audio_path, emotion)

    # The actual audio playback happens client-side, so the server can only
    # approximate "playback start" with the moment the audio file becomes
    # ready to be served.
    system_audio_start_time = _now_str()

    # Calculate the response time
    end_time = time.time()
    response_time = end_time - start_time
    print(f"{response_time=:.3}s")

    # Record this conversation turn to the CSV log.
    conversation_logger.log(
        user_utterance_end_time=user_utterance_end_time,
        asr_end_time=asr_end_time,
        asr_duration=asr_duration,
        system_audio_start_time=system_audio_start_time,
        user_text=transcription,
        system_text=system_response,
        emotion=str(emotion.value),
    )

    return {
        "user_audio_url": user_audio_path,
        "transcription": transcription,
        "system_response": system_response,
        "system_audio_url": system_audio_path,
        "emotion": emotion,
        "response_time": response_time,
    }


@app.get("/audio/users/{filename}")
async def get_users_audio(filename: str):
    user_audio_path = f"audio/users/{filename}"
    return FileResponse(user_audio_path, media_type="audio/mpeg", status_code=200)


@app.get("/audio/system/{filename}")
async def get_system_audio(filename: str):
    system_audio_path = f"audio/system/{filename}"
    return FileResponse(system_audio_path, media_type="audio/mpeg", status_code=200)