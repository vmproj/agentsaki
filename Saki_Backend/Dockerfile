FROM nvcr.io/nvidia/cuda:11.8.0-cudnn8-runtime-ubuntu22.04

RUN apt update && \
    apt install -y --no-install-recommends \
    git \
    ffmpeg \
    python3 \
    python3-pip \
    && apt clean \
    && rm -rf /var/lib/apt/lists/*

ARG USER_NAME=usr
RUN useradd -m ${USER_NAME} --create-home
USER ${USER_NAME}

WORKDIR /opt/app/

COPY ./app/requirements.txt /opt/app/

RUN pip install --no-cache-dir -r requirements.txt

# Add the local user's .local/bin to the PATH
# For "uvicorn" to be available
ENV PATH="/home/${USER_NAME}/.local/bin:${PATH}"
