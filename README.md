# 📚 Manga Lookup

**Discover manga by title, cover artwork, and useful details — all from a Windows desktop app.**

Manga Lookup is a C# Windows Forms project being developed as a manga discovery and personal catalog tool. It is intended to help users find manga titles quickly, inspect their information and cover artwork, and organize titles in a personal library.

> **Project status:** In development. The current work includes an AniList GraphQL API integration prototype. The full search interface and local library features are planned work and should not be considered complete yet.

<p>
  <img alt="C#" src="https://img.shields.io/badge/C%23-Windows%20Forms-512BD4?logo=dotnet&logoColor=white" />
  <img alt="API" src="https://img.shields.io/badge/API-AniList%20GraphQL-02A9FF" />
  <img alt="Status" src="https://img.shields.io/badge/status-in%20development-orange" />
  <img alt="Platform" src="https://img.shields.io/badge/platform-Windows-0078D4?logo=windows&logoColor=white" />
</p>

---

## ✨ Project Goals

- 🔎 **Find manga:** Search a manga catalog by title.
- 🖼️ **Browse covers:** Show cover artwork alongside search results to make titles easier to recognize.
- 📝 **View details:** Retrieve available information such as alternative titles, genres, and ratings.
- 📚 **Personal library:** Add manga to a local collection and manage saved entries.
- 🏷️ **Track progress:** Organize saved titles with statuses such as *Reading*, *Completed*, *Paused*, and *Dropped*.

**This is a lookup and catalog application, not a manga-reading platform.** It is not intended to host or display manga chapters.

## 🚧 Development Status

| Component | Status |
|---|---|
| Windows Forms project setup | In progress |
| AniList GraphQL connection prototype | In progress / testing |
| Manga title search interface | Planned |
| Cover-image display in the UI | Planned |
| Manga details view | Planned |
| Local JSON library storage | Planned |
| Add, edit, and remove library entries | Planned |
| Reading-status management | Planned |
| Sorting and filtering | Planned |

## 🧰 Tech Stack

- **Language:** C#
- **Desktop framework:** Windows Forms
- **Development environment:** Visual Studio
- **External data source:** [AniList GraphQL API](https://docs.anilist.co/)
- **HTTP requests:** `HttpClient`
- **JSON processing:** `System.Text.Json`
- **Planned local storage:** JSON file

## 🌐 Manga Data API

The current API prototype sends GraphQL requests to AniList:

```text
https://graphql.anilist.co
