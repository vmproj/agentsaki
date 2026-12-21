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

Once the application starts, you can begin interacting with AgentSaki.

## License

The original source code developed for AgentSaki is licensed under the
[MIT License](https://opensource.org/license/mit). Third-party software,
fonts, and assets are subject to their respective license terms.
The source code license excludes the avatar, artwork, recordings, and
trained voice model.

<details>
<summary>MIT License text</summary>

```text
MIT License

Copyright (c) 2026 AgentSaki contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

</details>

## Third-Party Notices

- **Noto Sans JP** and its TextMesh Pro font assets are covered by the SIL Open
  Font License 1.1. The copyright notice and full license text are below.
  [Upstream notice](https://github.com/google/fonts/blob/main/ofl/notosansjp/OFL.txt)
- **Liberation Sans** and its TextMesh Pro font assets are covered by the SIL
  Open Font License 1.1. [Bundled copyright notice and license](Saki_Frontend/Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt)
- **TextMesh Pro** resources follow Unity's package terms. The bundled
  **EmojiOne** sprite artwork has a separate attribution notice.
  [TextMesh Pro package license](https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/license/LICENSE.html),
  [bundled EmojiOne attribution](Saki_Frontend/Assets/TextMesh%20Pro/Sprites/EmojiOne%20Attribution.txt)
- **Live2D Cubism SDK**, including Cubism Core and the official sample models,
  is installed separately under the applicable Live2D terms.
  [Live2D SDK licensing](https://www.live2d.com/en/sdk/license/)
- **Style-Bert-VITS2** is installed as the backend's speech synthesis library.
  The upstream Python package is licensed under AGPL-3.0 and includes a user
  dictionary module under LGPL-3.0.
  [Upstream license information](https://github.com/litagin02/Style-Bert-VITS2#license)
- **Voice models** are subject to their own terms. See the
  [Backend README](Saki_Backend/README.md#agentsaki-voice-model) for the
  redistribution status of the model used in the experiments and the license
  of the fallback model.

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
