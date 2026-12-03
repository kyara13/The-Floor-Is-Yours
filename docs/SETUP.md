# Setup guide (Windows / macOS)

## 1. Accounts (required by the hackathon)
- [ ] PICO developer account
- [ ] Join the PICO Developer Discord (watch it for the official tutorials, PICO CLI info and AI credits)
- [ ] Registered on the Devpost hackathon page

## 2. Install tools
1. **Unity Hub** → install **Unity 2022.3 LTS** (2022.3.15f1 or newer).
   Tick **Android Build Support** + **OpenJDK** + **Android SDK & NDK Tools**.
2. **Git** and **Git LFS** → then run once: `git lfs install`
3. **PICO emulator** (from the PICO developer site).
4. **Claude Code** (+ the PICO CLI, as explained in the hackathon resources/Discord).

## 3. Create the Unity project and connect it to this repo
Unity Hub won't create a project inside a non-empty folder, so:

1. Unity Hub → **New project** → template **3D (URP)** → name `pico-space-program` → Create.
2. Close Unity.
3. Copy **all files from this starter pack** (README, LICENSE, .gitignore, .gitattributes, CLAUDE.md, docs/, Assets/_Project/) into that project folder. Merge folders when asked.
4. In a terminal inside the project folder:
   ```bash
   git init
   git lfs install
   git add .
   git commit -m "Initial Unity project + repo setup"
   git branch -M main
   git remote add origin https://github.com/<your-user>/pico-space-program.git
   git push -u origin main
   ```

## 4. Configure Unity for PICO
1. **File → Build Settings → Android → Switch Platform.**
2. Download the **PICO Unity Integration SDK** from the PICO developer site and add it via
   **Window → Package Manager → + → Add package from disk/tarball** (follow PICO's current docs for the exact step).
3. **Package Manager → Unity Registry →** install **XR Interaction Toolkit** (+ import its *Starter Assets* sample).
4. **Edit → Project Settings → XR Plug-in Management → Android tab →** enable **PICO**.
5. **Player Settings (Android):** Scripting Backend **IL2CPP**, Target Architecture **ARM64**, Minimum API level as PICO's docs say.
6. Create `Assets/_Project/Scenes/Main.unity` and add it to Build Settings.

## 5. Hello-world test ✅
A scene with an XR Origin and a cube you can grab. Build the APK, install it in the emulator, grab the cube.
When that works, setup is done.
