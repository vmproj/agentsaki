# AgentSaki Frontend

## Dependencies

- Unity Editor (2022.3.20f1)
- UniTask
- UniRx
- [voice-activity-detection-unity](https://github.com/mochi-neko/voice-activity-detection-unity)

All Unity package dependencies are automatically installed when you open the Unity project.


## License and Third-Party Components

The original frontend source code is licensed under the [MIT License](LICENSE). See the [Third-Party Notices](../README.md#third-party-notices) for bundled assets and external dependencies.

Install the Live2D Cubism SDK separately. Its components, including Cubism Core and the official sample models, are governed by Live2D's license terms.


## Setting Up Live2D Cubism SDK

1. Clone this repository from GitHub.

2. Download the **Live2D Cubism SDK for Unity (BiRP version)** from the official website.

   https://www.live2d.com/sdk/download/unity/

   The direct-import procedure below has been tested with **5-r.4.2**.

3. Open the `Saki_Frontend` directory as a Unity project using Unity Hub and Unity Editor 2022.3.20f1. A separate Unity project is not required.

4. In the Unity Editor, select **Assets → Import Package → Custom Package...** and select the downloaded `.unitypackage` file.

5. In the Import Unity Package window, expand `Live2D/Cubism`, uncheck the entire `Samples` folder, and click **Import**.

   ![Importing Cubism SDK 5-r.4.2 with the Samples folder unchecked](docs/images/1_sdk_import_uncheck_samples.png)

   **Important:** Do not import `Live2D/Cubism/Samples`. The samples in SDK 5-r.4.2 depend on the Unity Input System package, which is not included in this project. Importing them causes compilation errors. If you accidentally import the samples, remove `Assets/Live2D/Cubism/Samples/` and its corresponding `Assets/Live2D/Cubism/Samples.meta` file (if present).

6. Configure the Cubism Core native library in the Inspector.

   For Windows (64-bit), select the following file in the Project window:

   `Assets/Live2D/Cubism/Plugins/Windows/x86_64/Live2DCubismCore.dll`

   With SDK 5-r.4.2 and Unity 2022.3.20f1 on Windows, the plugin's platform settings may be disabled immediately after import because the SDK uses a different `.meta` file format from earlier versions. In this case, Unity may report a successful build even though the DLL is missing from the built application and the avatar does not work correctly.

   **Before correction (all platform options disabled):**

   ![Cubism Core plugin import settings before correction](docs/images/2_cubism_core_before.png)

   Set the following options for the Windows x64 DLL:

   | Setting | Value |
   | --- | --- |
   | Any Platform | Unchecked |
   | Editor | Checked |
   | Standalone | Checked |
   | Standalone platform (Windows) – x86 | Unchecked |
   | Standalone platform (Windows) – x64 | Checked |

   In the Standalone platform settings, enable only Windows x64 for this DLL. If building for another operating system, configure the corresponding native library for that target instead.

   **After correction:**

   ![Cubism Core plugin import settings with Editor, Standalone, and Windows x64 enabled](docs/images/3_cubism_core_after.png)

   Click **Apply** if any settings have been changed. This configuration must be checked and corrected before building on the tested Windows environment.

7. Close and restart the Unity Editor to ensure that Cubism Core is loaded correctly. Verify that the avatar is displayed correctly in the Unity Editor before proceeding to the build.

   During the SDK import, Unity may display the following messages before the DLL settings have been corrected and the Editor restarted:

   - `Live2D CubismCore is not loaded`
   - `This .moc3 file version is "Unknown"!!`

   These messages may be expected at this stage. Complete the DLL configuration and restart the Unity Editor. If the messages persist after restarting, recheck the plugin settings and the installed SDK before building.

Keep the locally installed Cubism SDK, including Cubism Core and the official sample models, out of the Git repository. The SDK is obtained separately under the applicable Live2D license terms.

### Note on Software Versions

The experiments were conducted using the following software versions:

- Unity Editor: 2022.3.20f1
- Live2D Cubism SDK for Unity: 5-r.2

A fresh clone of this repository has also been tested using the following environment:

- Operating system: Windows 11
- Unity Editor: 2022.3.20f1
- Live2D Cubism SDK for Unity: 5-r.4.2 (BiRP version)

In this environment, the project opened without compilation errors or entering Safe Mode before SDK installation. The direct-import procedure, avatar display, Windows x64 build, and execution of the built frontend were verified.


## How to Build

1. From the top-left menu, select **File → Build Settings...**.

   ![Opening Build Settings from the File menu](docs/images/4_file_build_settings.png)

2. Make sure that all scenes under **Scenes In Build** are checked, including `Scenes/SampleScene` and `Scenes/ConfigScene`.

   Set **Platform** to **Windows, Mac, Linux**.

   For the tested Windows x64 environment, use the following settings:

   - Target Platform: **Windows**
   - Architecture: **Intel 64-bit**

   For other targets, configure the target platform and architecture for the machine on which the built application will run.

   ![Build Settings with both scenes enabled and Windows Intel 64-bit selected](docs/images/5_build_settings.png)

3. Select [Build] or [Build And Run].

   - [Build]: Builds the application without launching it afterward.
     - [Clean Build...]: Rebuilds the application from scratch. By default, incremental builds are used, but this option deletes previously built files before starting a new build.
     - [Force skip data build]: Builds the application without taking data changes into account.
   - [Build And Run]: Builds the application and launches it immediately afterward. Start the backend and make sure it is running before using this option.

For a Windows x64 build, if the build succeeds but the avatar does not work correctly, check that `Live2DCubismCore.dll` is included in the build output and that its platform settings match step 6 above.

## How to Run

1. Start the backend server by following the instructions in the [Backend README](../Saki_Backend/README.md). Make sure that the backend is running before proceeding.
2. Launch `SakiDialogue.exe`, generated by the build procedure described above.

**Important:** The frontend does not automatically reconnect if it is launched before the backend is running. If this happens, start the backend, wait until it is ready, and then close and relaunch the frontend.

### Notes

- A macOS build created on Windows may fail to run when the build files are transferred to macOS.
  - This is often caused by file permissions or extended attributes. If this occurs, the issue can usually be resolved by following [this article](https://zenn.dev/flamers/articles/fa9a921f08679d).
