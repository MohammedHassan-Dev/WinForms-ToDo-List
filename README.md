# To Do List — Windows Forms Desktop App

A clean, category-driven desktop task manager built with **C#** and **Windows Forms**, structured around layered separation and reusable UI components.

##  Screens & UI Highlights
* **Welcome Screen:** Entry view (`Start`) introducing the app with a calm, focused layout.
* **Main Menu Categories:** Quick navigation across **Personal**, **Business**, **Sport**, **Shopping**, **Work**, and **All**.
* **Filtered Task Views:** Dedicated views (such as *All List*, *Business List*, and *Personal List*) with date selection, **Add Task**, and **Save Task** actions.
* **Reusable Task Row (`UserControl`):** Individual task cards supporting completion state, dates, and inline **Edit** / **Delete** controls.

## UI Preview

| Welcome | Main Menu | All Tasks |
| :---: | :---: | :---: |
| ![Welcome Screen](UI-Image-Project-TodoList/Screenshot%202026-12-25%20214124.png) | ![Main Menu](UI-Image-Project-TodoList/Screenshot%202026-12-25%20214417.png) | ![All List](UI-Image-Project-TodoList/Screenshot%202026-12-25%20214648.png) |

| Business List | Personal List |
| :---: | :---: |
| ![Business List](UI-Image-Project-TodoList/Screenshot%202026-12-25%20214939.png) | ![Personal List](UI-Image-Project-TodoList/Screenshot%202026-12-29%20181557.png) |

## Project Structure
* **`To Do List`** — Windows Forms presentation layer, forms, layout helpers, and reusable `UserControl` components.
* **`ToDoList_Buisness`** — Business logic layer coordinating entities and workflows.
* **`ToDoList_DataAccess`** — Data access layer with parameterized SQL queries (`SqlParameter`) and centralized connection settings.

## Tech Stack
* **Language:** C#
* **UI:** Windows Forms (`.NET`)
* **Database Access:** ADO.NET / SQL Server

## Engineering Notes & Ownership
* Layered project separation and `UserControl` composition were planned and implemented by me to keep even a small app maintainable.
* AI was used selectively for drafting documentation and sanity-checking ideas, not as a substitute for owning the code.
* **Next Hygiene Pass:** Move the connection string out of code into configuration/environment settings and refine connection lifecycle handling (`using`).
