# Publishing Shardline to itch.io

The release command builds the Android APK in Unity batch mode and uploads it with itch.io's
`butler` client. Addressables are built with the player, so the uploaded APK contains the Main and
Gameplay screens.

## One-time setup

1. The itch.io project target is `horseman7/shardline`.
2. Authenticate this computer without storing credentials in the repository:

   ```powershell
   butler login
   ```

3. Keep the Android signing keystore and its passwords outside Git. Before public releases, assign
   that custom keystore in Unity Player Settings so every update is signed with the same key.

## Build and upload

Close the Unity Editor, then run from the project root:

```powershell
.\Tools\Release-Itch.ps1
```

To test only the Unity build without uploading:

```powershell
.\Tools\Release-Itch.ps1 -BuildOnly
```

The APK is written to `Builds/Android/Shardline-<version>.apk`, and Unity's full build log is written
to `Logs/AndroidReleaseBuild.log`. Both directories are ignored by Git.

For CI, provide itch.io authentication as a protected secret rather than committing it. The same
script can then run on a Windows runner that has Unity 6000.3.26f1, Android Build Support and
butler installed.
