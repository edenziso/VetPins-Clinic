# VetPins Clinic · Product case study

[Try the product](https://vetpins-clinic-8d73c.web.app/) · [Project overview](../README.md)

**My role** — Product definition, learning flow, interaction design decisions and release criteria. I used AI-assisted development to implement and test the Unity experience.

**Audience** — Veterinary students preparing for a practical anatomy exam. The working assumption is that students who recognize a labeled image may struggle to recall the same structure from a new angle. A student pilot still needs to test that assumption.

## From a wrong answer to a study plan

Consider a student who confuses the scapular spine with the infraspinous fossa. A score alone gives them little direction. The useful next step is to locate the ridge and compare it with the depression beside it.

VetPins lets the student examine the model from another angle. The review logic records a recognized alternative when available, moves missed structures up the list and schedules another attempt. Correct responses extend review intervals to one, three and seven days. A flag keeps an item due today.

| Student goal | Experience | Design choice |
| --- | --- | --- |
| Understand spatial relationships | Study | Let the student control the viewpoint |
| Find gaps with support | Pin Test | Offer choices, hints and immediate feedback |
| Recall a term independently | Exam Mode | Mix topics, hide choices and grade after submission |
| Decide what to revisit | My Progress | Prioritize weak items, flags and due reviews |

## A release decision about trust

A source mesh labeled as a digital extensor was mapped to a different muscle in the derived atlas. A geometry test could confirm that the pin hit the selected mesh and still miss the naming problem.

I kept seven uncertain targets out of new mixed sessions. This reduces coverage while preserving the models for inspection. The hold applies to mixed sessions. A direct lab interaction or a previously saved session can still reference those models.

To reinstate a target, obtain a species-specific reference that resolves the exact structure, have a veterinary anatomy reviewer confirm the mesh and pin, then rerun visibility and grading tests. Record the evidence alongside the [question register](audits/PinEvidence85.csv).

## How I would measure learning

**Proposed pilot** — Recruit consenting veterinary students. Give each student a baseline set of typed pins. Randomly split their missed structures into two groups balanced by species and topic. Use the personal plan for one group and a fixed review order for the other, with equal practice time. After seven days, retest both groups without hints from a different angle.

**Primary measure** — For each student and group, divide correctly recalled targets by baseline misses assigned to that group. Compare the paired rates among students who complete both sets. Report missed follow-ups separately and repeat the analysis counting missing retests as incorrect.

**Guardrails** — Review disputed grades with an instructor, track time to first question and compare follow-up completion. An apparent gain among only the most persistent students would warrant another test.

The guest build has no cross-device participant tracking. A pilot would need consent, pseudonymous study IDs and a secure collection process. These are proposed measures. No student results are claimed.

## Next investment

Prioritize expert review and a small usability pilot before expanding the question bank. If the main barrier is finding the next review item, improve navigation first. If students reach review but challenge valid answers, prioritize grading and terminology. Revisit optional sign-in when switching devices becomes a demonstrated obstacle.
