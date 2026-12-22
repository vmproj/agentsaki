# AgentSaki

<img src=SAKI_SystemUI.jpg width="600">

AgentSaki is a spoken dialogue agent consisting of a Unity-based frontend and a Python-based backend.

- **Frontend:** Voice activity detection, avatar animation, and user interface.
- **Backend:** Speech recognition, dialogue generation, and speech synthesis.


## Repository Structure

| Directory | Description |
| --- | --- |
| [Saki_Frontend](./Saki_Frontend) | Unity frontend |
| [Saki_Backend](./Saki_Backend) | Python backend |


## Prerequisites

Before setting up AgentSaki, install the following tools:

- [Git](https://git-scm.com/)
- [Docker and Docker Compose](https://www.docker.com/products/docker-desktop/)
- [Unity Hub](https://unity.com/download)

For the required Unity version and additional dependencies, refer to the README in each directory.


## Setup

### 1. Clone This Repository

Clone this repository to your local machine.

```bash
git clone https://github.com/vmproj/agentsaki.git
```

### 2. Set Up the Frontend and Backend

Follow the setup instructions in the respective README files:

- [Frontend Setup](./Saki_Frontend/README.md)
- [Backend Setup](./Saki_Backend/README.md)


## Run AgentSaki

### 1. Start the Backend

Start the backend server by following the instructions in the [Backend README](./Saki_Backend/README.md).

Make sure that the backend server is running before proceeding to the next step.

### 2. Launch the Frontend

Launch `SakiDialogue.exe` after building the frontend according to the instructions in the [Frontend README](./Saki_Frontend/README.md).

**Important:** The frontend does not automatically reconnect if it is launched before the backend is running. If this happens, start the backend, wait until it is ready, and then close and relaunch the frontend.

Once the application starts, you can begin interacting with AgentSaki.

## License

The independently developed frontend source code is licensed under the
[MIT License](Saki_Frontend/LICENSE). The independently developed backend
source code is licensed under the [GNU Affero General Public License v3.0](Saki_Backend/LICENSE)
(AGPL-3.0).

The Saki-all20 voice model is distributed separately under AGPL-3.0.
Third-party software, fonts, and assets remain subject to their respective
license terms and are not relicensed under MIT or AGPL-3.0 merely by being
included in this repository. The source code licenses do not grant rights to
the avatar, artwork (including backgrounds and screenshots), or recordings
included in this repository. No license to those assets is implied by
the source code licenses.

## Third-Party Notices

- **Noto Sans JP** and its TextMesh Pro font assets are covered by the SIL Open
  Font License 1.1. The copyright notice and full license text are below.
  [Upstream notice](https://github.com/google/fonts/blob/main/ofl/notosansjp/OFL.txt)
- **Liberation Sans** and its TextMesh Pro font assets are covered by the SIL
  Open Font License 1.1. [Bundled copyright notice and license](Saki_Frontend/Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt)
- **TextMesh Pro** (version 3.0.6) resources are subject to the Unity
  Companion License for Unity-dependent projects. The bundled fonts and
  **EmojiOne** sprite artwork remain subject to their separate terms.
  [Copyright notice and Unity Companion License](Saki_Frontend/ThirdPartyLicenses/TextMeshPro-LICENSE.txt),
  [TextMesh Pro package license](https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/license/LICENSE.html),
  [bundled EmojiOne attribution](Saki_Frontend/Assets/TextMesh%20Pro/Sprites/EmojiOne%20Attribution.txt)
- **Live2D Cubism SDK**, including Cubism Core and the official sample models,
  is installed separately under the applicable Live2D terms.
  [Live2D SDK licensing](https://www.live2d.com/en/sdk/license/)
- **Style-Bert-VITS2** is installed as the backend's speech synthesis library.
  The upstream Python package is licensed under AGPL-3.0 and includes a user
  dictionary module under LGPL-3.0.
  [Upstream license information](https://github.com/litagin02/Style-Bert-VITS2#license)
- **SenseVoiceSmall** (`FunAudioLLM/SenseVoiceSmall`) is used for automatic
  speech recognition and is downloaded separately from Hugging Face.
  The model is provided by FunAudioLLM and is subject to the
  FunASR Model Open Source License Agreement (Alibaba Group).
  The FunASR software itself is licensed under the MIT License.
  [Model](https://huggingface.co/FunAudioLLM/SenseVoiceSmall) |
  [Model license](https://github.com/modelscope/FunASR/blob/main/MODEL_LICENSE) |
  [FunASR software license](https://github.com/modelscope/FunASR/blob/main/LICENSE)
- **Japanese DeBERTa v2** (`ku-nlp/deberta-v2-large-japanese-char-wwm`)
  is downloaded separately for Japanese speech synthesis. It is provided by
  the Language Media Processing Laboratory at Kyoto University and is
  licensed under CC BY-SA 4.0.
  [Model](https://huggingface.co/ku-nlp/deberta-v2-large-japanese-char-wwm) |
  [License](https://creativecommons.org/licenses/by-sa/4.0/)
- **Voice models** are subject to their own terms.
  The Saki-all20 model is distributed under AGPL-3.0.
  See the [Backend README](Saki_Backend/README.md#agentsaki-voice-model)
  for model availability and the license of the fallback model.

<details>
<summary>Noto Sans JP copyright and SIL Open Font License 1.1</summary>

Copyright 2014-2021 Adobe (http://www.adobe.com/), with Reserved Font Name 'Source'

This Font Software is licensed under the SIL Open Font License, Version 1.1.
This license is copied below, and is also available with a FAQ at:
https://scripts.sil.org/OFL

-----------------------------------------------------------
SIL OPEN FONT LICENSE Version 1.1 - 26 February 2007
-----------------------------------------------------------

PREAMBLE
The goals of the Open Font License (OFL) are to stimulate worldwide development of collaborative font projects, to support the font creation efforts of academic and linguistic communities, and to provide a free and open framework in which fonts may be shared and improved in partnership with others.

The OFL allows the licensed fonts to be used, studied, modified and redistributed freely as long as they are not sold by themselves. The fonts, including any derivative works, can be bundled, embedded, redistributed and/or sold with any software provided that any reserved names are not used by derivative works. The fonts and derivatives, however, cannot be released under any other type of license. The requirement for fonts to remain under this license does not apply to any document created using the fonts or their derivatives.

DEFINITIONS
"Font Software" refers to the set of files released by the Copyright Holder(s) under this license and clearly marked as such. This may include source files, build scripts and documentation.

"Reserved Font Name" refers to any names specified as such after the copyright statement(s).

"Original Version" refers to the collection of Font Software components as distributed by the Copyright Holder(s).

"Modified Version" refers to any derivative made by adding to, deleting, or substituting -- in part or in whole -- any of the components of the Original Version, by changing formats or by porting the Font Software to a new environment.

"Author" refers to any designer, engineer, programmer, technical writer or other person who contributed to the Font Software.

PERMISSION & CONDITIONS
Permission is hereby granted, free of charge, to any person obtaining a copy of the Font Software, to use, study, copy, merge, embed, modify, redistribute, and sell modified and unmodified copies of the Font Software, subject to the following conditions:

1) Neither the Font Software nor any of its individual components, in Original or Modified Versions, may be sold by itself.

2) Original or Modified Versions of the Font Software may be bundled, redistributed and/or sold with any software, provided that each copy contains the above copyright notice and this license. These can be included either as stand-alone text files, human-readable headers or in the appropriate machine-readable metadata fields within text or binary files as long as those fields can be easily viewed by the user.

3) No Modified Version of the Font Software may use the Reserved Font Name(s) unless explicit written permission is granted by the corresponding Copyright Holder. This restriction only applies to the primary font name as presented to the users.

4) The name(s) of the Copyright Holder(s) or the Author(s) of the Font Software shall not be used to promote, endorse or advertise any Modified Version, except to acknowledge the contribution(s) of the Copyright Holder(s) and the Author(s) or with their explicit written permission.

5) The Font Software, modified or unmodified, in part or in whole, must be distributed entirely under this license, and must not be distributed under any other license. The requirement for fonts to remain under this license does not apply to any document created using the Font Software.

TERMINATION
This license becomes null and void if any of the above conditions are not met.

DISCLAIMER
THE FONT SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO ANY WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT OF COPYRIGHT, PATENT, TRADEMARK, OR OTHER RIGHT. IN NO EVENT SHALL THE COPYRIGHT HOLDER BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, INCLUDING ANY GENERAL, SPECIAL, INDIRECT, INCIDENTAL, OR CONSEQUENTIAL DAMAGES, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF THE USE OR INABILITY TO USE THE FONT SOFTWARE OR FROM OTHER DEALINGS IN THE FONT SOFTWARE.

</details>
