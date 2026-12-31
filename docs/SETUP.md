# Setup guide (Windows / macOS)

## 1. Accounts (required by the hackathon)
- [ ] PICO developer account
- [ ] Join the PICO Developer Discord (watch it for the official tutorials, PICO CLI info and AI credits)
- [ ] Registered on the Devpost hackathon page

## 2. Install tools
Minimum PC for the emulator: Windows 10/11 64-bit, 16 GB RAM, GTX 1060 and about 40 GB of free disk.

1. **Unity Hub** → install **Unity 6000.3.24f1** (Unity 6.3 LTS, the version in the organisers' tutorial).
   Tick **Android Build Support** with **OpenJDK** and **Android SDK & NDK Tools**.
2. **Git** and **Git LFS** → then run once: `git lfs install`
3. **PICO Emulator** for PICO OS 6, from [PICO Developer resources](https://developer.picoxr.com/resources/).

## 3. Create the Unity project inside this repo
Unity Hub won't create a project in a folder that already has files, so:

1. Clone this repo.
2. Unity Hub → **New project** → **Universal 3D** → name `temp-pico` → create it **outside** the repo.
3. Close Unity. Copy the folders `Assets`, `Packages` and `ProjectSettings` from `temp-pico` into the repo. Merge `Assets` when asked.
4. Unity Hub → **Add project from disk** → choose the repo folder → open it.

## 4. Configure Unity for PICO
1. **File → Build Profiles → Android → Switch Platform.**
2. **Window → Package Manager → + → Install package from git URL**, and paste:
   `https://github.com/Pico-Developer/PICO-Unity-SDK.git?path=/XR#main`
   Do not install the older "PICO Unity Integration SDK": it is for earlier PICO systems.
3. Install **XR Interaction Toolkit** from the Unity Registry.
4. **PICO → Portal → PICO XR → Apply All.** This is the immersive mode (PICO XR), which fits a committee room.
5. Check **Project Settings → Player → Android**: **IL2CPP**, **ARM64**, minimum **API 29**.

## 5. First test: does the emulator hear the PC microphone?
The formal speech depends on this, so we test it before building anything else.

1. Create the scene `Assets/_Project/Scenes/MicrophoneTest.unity` with **GameObject → XR → XR Origin (VR)**. Delete the old Main Camera.
2. Add **GameObject → 3D Object → Legacy → Text Mesh**. Position `0, 1.5, 3`, Character Size `0.05`, Font Size `40`, Anchor `Middle Center`.
3. On that same object, **Add Component → Microphone Test**. It adds the Audio Source by itself.
4. In Build Profiles, leave only this scene in the list. Build the APK as `mic-test.apk`.
5. Start the emulator and switch it to **Right Controller Mode** (without an active controller, an app can hang at launch).
6. Install it: `adb install -r mic-test.apk`. Open the app, allow the microphone and speak when it says so.
7. Read the result on screen, or with `adb logcat -s Unity`.

| Message | Meaning | What we do |
|---|---|---|
| `IT WORKS` | Your voice arrives and you hear it back | Use the microphone in the app |
| `SILENCE` | The app opens a microphone but gets no sound | Check the microphone settings of the emulator and Windows, then repeat |
| `NO MICROPHONE` | The emulator offers no microphone | Use plan B: speak through a web page on the PC |
| `NO PERMISSION` | The permission was not granted | Allow it and open the app again |
| `FAILED` | A microphone exists but does not start | Close other apps that use it, then repeat |
