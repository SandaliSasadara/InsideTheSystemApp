# Inside the System

An Android AR learning app that teaches **software architecture and design patterns** to undergraduate computing students. Learners place a small 3D software system on a table, walk around it, tap its parts, and step through a request while the matching C# code line is highlighted.

- **Course:** CCS2512 Computer Graphics, Individual Project
- **Student:** `K.A.S.Sasadara`, `FC231030`
- **Supervisor:** Dr. H.M.M. Caldera
- **Status:** work in progress (Progress 02 submission). **This is not a working app yet.**

## Topics

1. Layered architecture
2. MVC
3. Monolith vs microservices
4. Observer pattern
5. Choose the pattern (challenge scene)

Each topic uses one running example, an online shop where a customer places an order. The code examples are in C#.

## What is done

| Area | State |
|------|-------|
| Content design | Written for all 5 scenes: learning objectives, C# code, step-by-step tables, interactions, quiz questions. See `docs/Content_Design.pdf`. |
| App screens (Figma) | 4 screens designed: Home, Lesson, Quiz, Progress. See `docs/` and the Figma link in `docs/links.txt`. The visual style is being updated. |
| 3D models (Blender) | 5 models: three layer slabs, a database drum, a data packet. Source in `blender/assets.blend`, exports in `blender/exports/`. |
| Unity project | Created with Unity 6.3 LTS. The 5 models are imported with correct scale and colour (`Assets/Models`). |
| Scene 1 step-through | Working in the Unity editor: Next, Back and Reset move a packet through the layers, with a subtitle, a step counter and a collapsible C# code panel with line highlight. Not yet tested on a phone and not yet in AR. |
| Scene 1 idea test | An interactive web mock-up (outside this repository) was used to test how the step-through should feel. |

## What is not done yet

- AR placement on a real surface and the AR / 3D mode switch.
- Scenes 2 to 5, and the shared step engine for them (Scene 1 works in the editor).
- Scenes 2 to 5 as 3D models, animations and interactions.
- The quiz engine, saved scores and progress screen inside the app.
- Narration, onboarding, privacy policy and safety message.
- Testing on a phone, performance checks, and the user study with undergraduate students.

## Plan

1. Build Scene 1 fully in Unity (stacked layers, moving packet, Next and Back, highlighted code, quiz).
2. Add AR placement and local score storage on an Android phone.
3. Build Scenes 2 and 4 (they reuse the most from Scene 1), then Scenes 3 and 5.
4. Have the content and quiz checked by a lecturer or tutor.
5. Test on a phone, then run the study with 8 or more undergraduate students.

## Repository layout

```
Assets/Models/   Imported FBX models
blender/         Blender source file and FBX exports
docs/            Content design PDF, app screen images, Figma link
Packages/        Unity packages
ProjectSettings/ Unity project settings
```

## How to open

1. Install **Unity Hub** and the **Unity 6.3 LTS** editor (6000.3.26f1) with Android Build Support.
2. In Unity Hub choose **Add** and select this folder.
3. To edit the models, open `blender/assets.blend` in **Blender 5.3**.

## Tools

Unity 6 with AR Foundation (planned), C#, Blender, Figma, Git and GitHub.

## Known limits

- The content has **not yet been reviewed by a lecturer or tutor**. Some quiz answers are judgement calls and will be checked before any user testing.
- Code examples are prewritten and hand-checked. The app will not run real code.
- Only a few 3D assets exist so far, and nothing has been tested on a phone.

## AI use declaration

I used **Claude (Anthropic)** as a study and planning assistant for: outlining the topics and scenes, drafting the content design document (scene steps, C# examples and quiz questions). I also made four AI-generated images as visual style references only. They are not part of the app. I will check the technical content against the course notes and recommended books (for example Gamma et al., 1994; Bass et al., 2021; Lewis and Fowler, 2014) before user testing.

## Screenshots

| Home | Lesson |
|------|--------|
| ![Home](docs/home.png) | ![Lesson](docs/lesson.png) |

| Quiz | Progress |
|------|----------|
| ![Quiz](docs/quiz.png) | ![Progress](docs/progress.png) |

| Scene 1 step | Scene 1 code |
|--------------|--------------|
| ![Step](docs/scene1-step.png) | ![Code](docs/scene1-code.png) |
