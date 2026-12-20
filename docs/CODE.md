# Follow one pin through VetPins

[Play the game](https://vetpins-clinic-8d73c.web.app/) · [Product decisions](PRODUCT.md) · [Build guide](DEVELOPMENT.md)

Start with a student answering a question. These five steps explain where the important decisions happen.

| Step | What happens | Where to look |
| --- | --- | --- |
| 1. Start | The clinic opens and routes the student to practice or exam mode. | [Clinic.cs](../Assets/Scripts/UI/Clinic.cs) |
| 2. Choose a target | The mixed session excludes held targets and draws a range of topics and species. | [MixedSession.cs](../Assets/Scripts/Learning/MixedSession.cs) |
| 3. Show the pin | The question selects a model and positions the marker. | [PinTest.cs](../Assets/Scripts/Learning/PinTest.cs) · [Systems.cs](../Assets/Scripts/Anatomy/Systems.cs) |
| 4. Grade the answer | A typed response is compared with accepted names. For example, C6 is accepted for the sixth cervical vertebra. C7 identifies another level. | [AnswerNames.cs](../Assets/Scripts/Learning/AnswerNames.cs) · [Terms](../Assets/Resources/AnswerNames.txt) |
| 5. Plan the next attempt | The review plan prioritizes weak items, then flags and due questions. | [Coach.cs](../Assets/Scripts/Learning/Coach.cs) |

## Why are there so many files?

Unity attaches [VetPins](../Assets/Scripts/VetPins.cs) to the scene as one component. C# allows the component to be written across files with the same partial class name. This keeps related methods together while sharing state such as the current question and answer. The trade-off is that methods in different files can change the same state.

Unity tracks each asset with a companion .meta file. Keep the pair together when moving files so scene references survive. The folders Packages and ProjectSettings record the dependencies and editor configuration needed to reopen the project.

## Where to change things

| Goal | Folder |
| --- | --- |
| Change navigation or feedback screens | [UI](../Assets/Scripts/UI) |
| Change grading or review order | [Learning](../Assets/Scripts/Learning) |
| Inspect model loading and controls | [Anatomy](../Assets/Scripts/Anatomy) |
| Check a source or disputed label | [Audit records](audits) · [Sources](sources) |
| Package a web release | [Build tools](../web/build) · [Model packs](../web/models) |
| Check browser behavior or account rules | [Tests](../web/tests) |
| Inspect deployment settings | [Hosting](../Hosting) |

Run `npm test` from the repository root to check the data, review holds and documentation links.
