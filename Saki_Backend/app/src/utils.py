import csv
import datetime
import os
import shutil
import time
from enum import Enum

from fastapi import UploadFile

MEASURE_EXEC_TIME = True

# Fixed UTC+9 offset for Japan Standard Time. Japan has no daylight saving
# time, so a fixed offset (rather than a system/zoneinfo-dependent
# timezone) is always correct and doesn't require the `tzdata` package.
JST = datetime.timezone(datetime.timedelta(hours=9), name="JST")

def save_upload_file(file: UploadFile, file_name: str):
    os.makedirs(os.path.dirname(file_name), exist_ok=True)
    with open(file_name, "wb") as buffer:
        shutil.copyfileobj(file.file, buffer)

class ConversationLogger:
    """
    Log each conversation turn (1 request to /audio) as one row in a CSV file.

    The CSV file itself is created only once, when this object is
    instantiated (in main.py this happens right after `app = FastAPI()`,
    i.e. when the server starts up), and its file name is based on that
    startup time. Every subsequent call to `log()` appends one row to the
    same file.

    Example
    -------
    conversation_logger = ConversationLogger()  # call once, at startup

    conversation_logger.log(
        user_utterance_end_time="2026-09-26 15:30:01.123",
        asr_end_time="2026-09-26 15:30:01.842",
        asr_duration=0.719,
        system_audio_start_time="2026-09-26 15:30:03.005",
        user_text="こんにちは",
        system_text="こんにちは、今日はどうしたの？",
        emotion="Happy",
    )
    """

    # CSV header / column order
    FIELDNAMES = [
        "バックエンド音声受け取り時間",
        "ASR終了時刻",
        "ASR処理時間(秒)",
        "バックエンド音声送信時間",
        "ユーザ発話テキスト",
        "システム応答テキスト",
        "システム感情",
    ]

    def __init__(self, log_dir: str = "log"):
        """
        Create a new CSV log file named after the current time.

        Parameters
        ----------
        log_dir : str
            The directory in which to create the CSV file. It will be
            created if it does not already exist.
        """
        os.makedirs(log_dir, exist_ok=True)

        # File name is fixed based on the time this logger is created
        # (i.e. server startup time), so every run of main.py gets its
        # own log file.
        startup_timestamp = datetime.datetime.now(JST).strftime("%Y%m%d_%H%M%S")
        self.csv_path = os.path.join(log_dir, f"conversation_log_{startup_timestamp}.csv")

        # utf-8-sig so that the Japanese headers display correctly when
        # opened directly in Excel.
        with open(self.csv_path, mode="w", newline="", encoding="utf-8-sig") as f:
            writer = csv.DictWriter(f, fieldnames=self.FIELDNAMES)
            writer.writeheader()

        print(f"[ConversationLogger] Logging to {self.csv_path}")

    def log(
        self,
        user_utterance_end_time: str,
        asr_end_time: str,
        asr_duration: float,
        system_audio_start_time: str,
        user_text: str,
        system_text: str,
        emotion: str,
    ):
        """Append one row (one conversation turn) to the CSV file."""
        row = {
            "バックエンド音声受け取り時間": user_utterance_end_time,
            "ASR終了時刻": asr_end_time,
            "ASR処理時間(秒)": f"{asr_duration:.3f}",
            "バックエンド音声送信時間": system_audio_start_time,
            "ユーザ発話テキスト": user_text,
            "システム応答テキスト": system_text,
            "システム感情": emotion,
        }
        with open(self.csv_path, mode="a", newline="", encoding="utf-8-sig") as f:
            writer = csv.DictWriter(f, fieldnames=self.FIELDNAMES)
            writer.writerow(row)


# Options for Saki's emotion
class Emotion(str, Enum):
    neutral = "Neutral"
    angry = "Angry"
    disgust = "Disgust"
    fear = "Fear"
    happy = "Happy"
    sad = "Sad"
    surprise = "Surprise"

class exec_timer:
    """
    A context manager to measure the execution time of various code.

    Example
    -------
    for i in range(9):
        with exec_timer(f"sum{i}"):
            # if i == 8: # When exeption is raised, this context manager reraise it. 
            #     raise RuntimeError

            s = 0
            for j in range(10**i):
                s += j
    """
    def __init__(self, label):
        """
        constructor

        Parameters
        ----------
        label : str
        A label printed with measured time.
        """
        self.label = label

    def __enter__(self):
        if not MEASURE_EXEC_TIME:
            return
        
        self.start = time.time()

    def __exit__(self, exc_type, exc_value, traceback):
        if not MEASURE_EXEC_TIME:
            return True

        if exc_type is not None: # When exeption is raised, this context manager reraise it.
            return False
        
        self.end = time.time()
        print(f"[exec time][{self.label}]: {self.end - self.start:.3}s") # Print the measured time to standard output.

        return True

def exec_time(f):
    """
    A decoretor to measure the execution time of function f.
    Whenever f is called, It prints a measured time.

    Parameters
    ----------
    f : function
    A function to be measured.

    Example
    -------
    @exec_time
    def sum(n):
        s = 0
        for i in range(n):
            s += i

    for i in range(9):
        sum(10**i)
    """
    def wrapped(*args, **kargs):
        with exec_timer(f"func {f.__name__}"):
            v = f(*args, **kargs)
            return v    
    return wrapped