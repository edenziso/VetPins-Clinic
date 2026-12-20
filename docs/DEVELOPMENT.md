# VetPins development guide

[Project overview](../README.md) · [Product decisions](PRODUCT.md)

## Build and run locally

Use Unity **6000.7.0f1** with WebGL Build Support, Python 3.9+, Node.js 22+ and npm. Run commands in the repository root.

1. Install dependencies and validate the data.

   ```sh
   npm ci
   npm test
   ```

2. Open the project in Unity, switch the build target to WebGL and choose **VetPins → Build WebGL**. This regenerates the Lab scene and writes to `../cloud-build`. Alternatively, set `UNITY` to the editor executable and run the following with the editor closed.

   ```sh
   "$UNITY" -batchmode -nographics -quit -buildTarget WebGL -projectPath "$PWD" -executeMethod BuildLab.Build -logFile -
   ```

3. Package the web player and serve it over HTTP.

   ```sh
   npm run package
   npm start
   ```

   Open [localhost:8798](http://localhost:8798). Check that Start leads directly to the menu, a model loads in Study and Pin Test grades an answer. Use a clean checkout for releases to avoid stale hashed files.

## Repository map

[Trace one question from selection to review](CODE.md). The web directory groups the browser interface, build scripts, model packs and test harnesses.

| Path | Contents |
| --- | --- |
| [Assets](../Assets) | Unity scenes, C# scripts, interface artwork and WebGL bridge |
| [PinTest.cs](../Assets/Scripts/Learning/PinTest.cs) and [AnswerNames.cs](../Assets/Scripts/Learning/AnswerNames.cs) | Pin selection, grading, aliases and targets held for review |
| [AnswerNames.txt](../Assets/Resources/AnswerNames.txt) | Canonical terms followed by accepted alternatives, separated by pipes |
| [Coach.cs](../Assets/Scripts/Learning/Coach.cs) | Review scheduling and study recommendations |
| [Model packs](../web/models) | Binary model packs indexed by [packs.txt](../Assets/Resources/Anatomy/packs.txt) |
| [Hosting](../Hosting) | Firebase Hosting configuration, Firestore rules and public credits |
| [docs](./) | Source attribution, model registers and audit evidence |

## Content review

Run `npm test` after editing the data. It checks pack hashes and sizes, alias groups and the 85-row audit snapshot. It does not establish anatomical accuracy. After changing geometry, recheck the pin triangles, first visible hit and distractors in Unity. Keep the head, side or vertebral level when a question distinguishes those structures.

The [85-question review](audits/PinEvidence85.csv) records seven ambiguous muscle targets held out of new mixed sessions. Faculty review remains pending. This is study material, not a clinical reference.

## Accounts and deployment

The default guest build needs no Firebase account configuration. To restore the optional account flow, supply your own Firebase web app configuration in `firebase-config.json`, create an empty `accounts.enabled` file in the root, then rebuild Unity and repackage. Both files are ignored by Git. Test authentication and owner-only Firestore access with the emulator before enabling this in production. The live integration test writes to the configured backend and is not part of `npm test`.

To deploy a tested build, sign in with the Firebase CLI and set `FIREBASE_PROJECT_ID` to the intended project. Only the public folder is served.

```sh
cd Hosting
firebase deploy --only hosting --project "$FIREBASE_PROJECT_ID"
```

## Attribution and redistribution

Check the [model credits](sources/ModelCredits.md), [atlas sources](sources/AtlasCredits.md), [system credits](sources/SystemCredits.md) and [font license](../Hosting/public/Nunito-license.txt). Some assets have noncommercial or share-alike conditions. Keep attribution with the build and review the rights for each asset before redistribution.
