# Inside the System

An Android AR learning app that teaches **software architecture and design patterns** to undergraduate computing students. Learners place a small 3D software system on a table, walk around it, tap its parts, and step through a request while the matching C# code line is highlighted.

- **Course:** CCS2512 Computer Graphics, Individual Project
- **Student:** `K.A.S.Sasadara`, `FC231030`
- **Supervisor:** Dr. H.M.M. Caldera
- Status: work in progress. Two lessons work on an Android phone (3D lessons, tap cards, quizzes). The AR view is not working properly yet.

## What is done

| Area | State |
|------|-------|
| Lessons | Two lessons built: **Layered architecture** and **MVC**. Each has a 3D diagram, a step-by-step walkthrough with subtitles, a code panel with a highlighted line and a plain-words line, and tap-to-learn cards for each part. |
| Quiz | A quiz for each lesson, with explanations and a saved best score. |
| App flow | Home screen, lessons, quizzes and a first-launch safety and privacy note. Runs on a real Android phone. |
| Content design | All 5 scenes written (see `docs/Content_Design.pdf`). |
| Models and screens | 13 Blender models and Figma app screens. |

## Phone test (27 December)

I installed the app on an Android phone. Working: Home, the safety note, both lessons, Next, Back and Restart, tap cards, both quizzes, and the Move model button.

Not working yet: the AR camera background is black, the detected surface is not visible, placing the model is difficult, and there is no pinch to zoom or rotate yet. I added an on-screen AR status line and changed the graphics settings for the next test.

## What is not done yet

- Fixing the AR view and testing it on a phone again.
- Lessons 3 to 5 (monolith vs microservices, Observer, choose the pattern). Their content is written and their models are being made.
- The final look: a centred Home screen, a cleaner MVC diagram, a better quiz page, back buttons, sounds and animations.
- Testing with undergraduate students, and a review of the content by a lecturer.

## Screenshots (real Android phone)

| Home | MVC lesson | Quiz |
|------|-----------|------|
| ![Home](docs/phone-home.jpg) | ![MVC](docs/phone-mvc-lesson.jpg) | ![Quiz](docs/phone-quiz.jpg) |

| AR, layered architecture | AR, MVC |
|--------------------------|---------|
| ![AR layered](docs/phone-ar-layered.jpg) | ![AR MVC](docs/phone-ar-mvc.jpg) |

The AR screenshots show the black camera background that I am fixing.

