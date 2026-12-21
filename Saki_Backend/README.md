# AgentSaki Backend

## License

The independently developed backend source code is licensed under
[AGPL-3.0](LICENSE). Third-party components and models remain subject to
their respective licenses. The source code, dependency specifications,
and container build/run files for the AgentSaki backend are available
in [this directory](./).

The GPU speech recognition pipeline uses [SenseVoiceSmall](https://huggingface.co/FunAudioLLM/SenseVoiceSmall)
under the [FunASR model license](https://github.com/modelscope/FunASR/blob/main/MODEL_LICENSE).
Japanese speech synthesis uses [Japanese DeBERTa v2](https://huggingface.co/ku-nlp/deberta-v2-large-japanese-char-wwm)
under [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/).
These models are obtained separately and are not relicensed under AGPL-3.0.
See the [Third-Party Notices](../README.md#third-party-notices) for attribution
and the applicable licenses.

## Requirements

- Docker (>= 20.10.21)
- Docker Compose (>= v2.13.0)

## Usage

### 1. Add Environment Variables

Add environment variables using .env file.

```bash
cd ./Saki_Backend

echo OPENAI_API_KEY="sk-xxxxx" > .env
echo GCP_PROJECT_ID="GCP_PROJECT_ID" >> .env
echo GCP_LOCATION="GCP_LOCATION" >> .env
echo GEMINI_MODEL_NAME="gemini-3.5-flash-lite" >> .env
echo GOOGLE_APPLICATION_CREDENTIALS="/opt/app/.env.gcp-credentials.json" >> .env
```

Set `GOOGLE_APPLICATION_CREDENTIALS` to the credential JSON path inside the container.
The example uses `app/.env.gcp-credentials.json` on the host. Keep the credential file out of Git.

### 2. Configure Experiment Settings

The persona prompt and emotional expression settings can be configured in the following file:

`app/src/experiment_config.json`

#### Persona Prompt

Set `persona_prompt` to one of the following filenames. Both files are in [`app/`](app/).

| Value | Description |
| --- | --- |
| [`saki_prompt.txt`](app/saki_prompt.txt) | Uses the full persona prompt, including Saki's profile and emotional expression instructions. |
| [`saki_prompt_emoonly.txt`](app/saki_prompt_emoonly.txt) | Uses only the emotional expression instructions, omitting Saki's profile and other persona information. |

#### Emotional Expression

Set `emotion_expression` to enable or disable emotional expression.

| Value | Description |
| --- | --- |
| `true` | Enables emotional expression. |
| `false` | Disables emotional expression. |

These two settings can be configured independently according to the desired experimental condition.

#### Gemini Model

The current backend uses `gemini-3.5-flash-lite` by default and explicitly sets
`thinking_level="minimal"` in [`app/src/dialogue_ex.py`](app/src/dialogue_ex.py).
If you override `GEMINI_MODEL_NAME`, select a model that accepts this setting.

The initial repository revision left `thinking_level` unset. Google documents
`MINIMAL` as the default for Gemini 3.5 Flash-Lite. The experiments explicitly used `thinking_level="minimal"`, as confirmed by the developer.
[Gemini 3.5 Flash-Lite documentation](https://docs.cloud.google.com/gemini/platform/models/guides/gemini-3-5-flash-lite)

### 3. Launch Container

Launch containers using docker and docker compose.

```bash
docker compose up
```

If you don't have a GPU, you can launch a more optimized environment using the following command:

```bash
docker compose -f docker-compose.cpu.yml up
```

### 4. Check API & docs

Access localhost on your PC browser to check the operation.

- [localhost:8000](http://localhost:8000)

Also check the OpenAPI documentation by Swagger, which comes standard with FastAPI.

- [localhost:8000/docs](http://localhost:8000/docs)

### 5. Exit Container

Press Ctrl + C to exit the container.

## AgentSaki Voice Model

AgentSaki uses [Style-Bert-VITS2](https://github.com/litagin02/Style-Bert-VITS2)
for speech synthesis. The experiments used `Saki-all20`, a voice model
fine-tuned on recordings made for this project. Training used the
Style-Bert-VITS2 WebUI (`App.bat`) and the standard
[Style-Bert-VITS2 2.0 JP-Extra base weights](https://huggingface.co/litagin/Style-Bert-VITS2-2.0-base-JP-Extra),
which are distributed under AGPL-3.0 and were adapted from the
[Bert-VITS2 Japanese-Extra checkpoint](https://huggingface.co/Stardust-minus/Bert-VITS2-Japanese-Extra).
Fine-tuning was performed in September 2024.

The [Saki-all20 release](https://github.com/vmproj/agentsaki/releases/tag/tts-model-v1) provides the trained model files and the AGPL-3.0 license text. See the
[Third-Party Notices](../README.md#third-party-notices) for the inference
library's license. The upstream training and inference source code is
available in the [Style-Bert-VITS2 repository](https://github.com/litagin02/Style-Bert-VITS2).
The release includes the model configuration and style vectors.

Download the three model files from the release and place them under
`app/model_assets/Saki-all20/` before starting the backend.

```text
app/model_assets/Saki-all20/
├── config.json
├── Saki-all20.safetensors
└── style_vectors.npy
```

If the directory is absent, the backend downloads the
[JVNV fallback model](https://huggingface.co/litagin/style_bert_vits2_jvnv),
which is distributed under CC BY-SA 4.0. The fallback uses its default speaking style for all emotions.
