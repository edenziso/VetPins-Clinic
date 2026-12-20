# VetPins Clinic

**A 3D practice lab for veterinary anatomy exams** · Product case study by [@edenziso](https://github.com/edenziso)

[Play in your browser](https://vetpins-clinic-8d73c.web.app/) · [Read the product case study](docs/PRODUCT.md) · [Follow one question through the code](docs/CODE.md)

[![VetPins Pin Test showing a pinned anatomical structure alongside four answer choices](docs/images/pin-test.png)](https://vetpins-clinic-8d73c.web.app/)

## Why I built VetPins

Recognizing a bone in a labeled diagram is different from naming a small landmark on a rotated specimen. After a wrong answer, a student also needs to know what to revisit before the exam.

I connected each practice attempt to a review plan so that a missed question gives the student a starting point for the next session.

## Try it in two minutes

1. Choose **Start → Study**. Drag to rotate a specimen and scroll to zoom.
2. Open **Pin Test**. Identify the structure at the tip of the pin, check your answer and read the feedback.
3. Check **My Progress** to see what needs another attempt. For a harder test, **Exam Mode** mixes ten typed questions in ten minutes.

[See the clinic menu](docs/images/clinic.png)

## Product decisions

| Decision | Why it matters | Cost or constraint |
| --- | --- | --- |
| Let students start immediately | A classmate can try the game from a link | Progress stays in that browser |
| Mix species and topics in the exam | A category picker can give away part of the answer | Students use Study for focused exploration |
| Accept equivalent names and preserve anatomical qualifiers | A valid synonym earns credit. A missing muscle head can change the answer | Accepted names need review as the bank grows |
| Keep ambiguous targets out of quizzes | A plausible-looking pin can still teach the wrong label | Seven muscle targets remain on hold |

## Evidence and next steps

The original technical audit covered 238 targets. A [repeat Unity check](docs/audits/PinTest233.csv) covered all **233 active targets**. See [scale and source notes](docs/sources/Scale.md). In a separate [source review of 85 questions](docs/audits/PinEvidence85.csv), 78 remained eligible for new mixed sessions and 7 were held. These checks cover software behavior and source mapping. Independent anatomy review and student learning outcomes are still pending.

[How I would measure retention](docs/PRODUCT.md#how-i-would-measure-learning) · [Review logic](Assets/Scripts/Learning/Coach.cs) · [Answer matching](Assets/Scripts/Learning/AnswerNames.cs)

## Built with

Unity and C# for the 3D experience, WebGL for browser delivery and Firebase Hosting for distribution. The project includes 17 model packs loaded on demand.

[Engineering guide](docs/DEVELOPMENT.md) · [Model credits](docs/sources/ModelCredits.md) · [Atlas sources](docs/sources/AtlasCredits.md) · [Additional credits](docs/sources/SystemCredits.md)
