<div align="center">

<img src="assets/skyra_icon_256.png" alt="SKYRA icon" width="160">

# SKYRA

**A personal assistant for Windows with a 4K glass cockpit and the Falcon Eye at its heart**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Windows 10 and 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4)
[![Licence: MIT](https://img.shields.io/badge/licence-MIT-blue)](LICENSE)
[![Website](https://img.shields.io/badge/website-vynoriq.com-0B6E99)](https://vynoriq.com/software/)

**[vynoriq.com](https://vynoriq.com/software/)** · More free software by Vynoriq

![The SKYRA cockpit](docs/images/cockpit.jpg)

</div>

## In short

- **What it does:** A voice and text assistant for Windows. It plans your day, remembers what you tell it, finds and opens files and apps, and can press buttons for you, all shown in a 4K cockpit over your desktop.
- **Why use it:** One assistant for daily PC tasks that you can run with an offline AI on your own computer, in English, Hindi or Hinglish, free and open source.
- **Price:** Free. More free tools and software at [vynoriq.com](https://vynoriq.com).


You can talk or type to SKYRA. It plans your day, remembers what you tell it, finds and opens files and apps, and can press buttons for you. Everything appears in a sharp 4K cockpit over your desktop: live processor, memory and storage, a voice matrix, alerts, and the Falcon Eye in the centre.

**Keywords:** AI voice assistant for Windows, desktop assistant, sci-fi HUD, futuristic 4K interface, sky dive mode, offline AI, local LLM, Hindi and Hinglish voice assistant, free and open source.

## What it does

- **Talk or type** in English, Hindi or Hinglish.
- **Plans your day** and reminds you.
- **Works your PC**: opens apps and files, controls media, and presses buttons in other windows when you ask.
- **Dive mode**: say "sky dive" or "deep focus" and the whole cockpit turns gold while it thinks a question through.
- **Asks first** before anything that can't be undone. It keeps a record of every action and has an emergency stop.
- **Your choice of AI**: an online service with your own key, or a model that runs offline on your own graphics card.

| Cockpit | Dive mode |
|---|---|
| ![SKYRA cockpit](docs/images/cockpit.jpg) | ![Dive mode in gold](docs/images/deep-focus.jpg) |

## Give it an AI

Simple commands such as the time, reminders and opening apps work without any AI. For open questions, choose one under **Settings, AI**:

- **Offline**: **Settings, Offline** downloads a voice, speech recognition and a model, all free. It needs an NVIDIA graphics card.
- **Online**: paste a key from Google Gemini (it has a free tier), OpenAI, OpenRouter, Groq, or any server that speaks the OpenAI format, such as Ollama or LM Studio.

Keys are encrypted for your Windows account and are sent only to the service they belong to.

## Use it

| Press | To |
|---|---|
| `Ctrl+Alt+V` | talk; press again to stop |
| `Ctrl+Alt+Space` | type (`Ctrl+Alt+I` if another program uses that) |
| `Ctrl+Alt+H` | open or close the cockpit |
| `Ctrl+Alt+X` | dismiss everything and stop speaking |
| `Ctrl+Alt+Y` / `N` | yes or no when it asks for permission |
| `Ctrl+Alt+End` | emergency stop, until you type `resume` |

Things to try: "what's my plan today", "remind me in 10 minutes to drink water", "open Notepad", "sky dive mode on".

## Privacy

Your memory, tasks and keys stay on your PC, in `%LOCALAPPDATA%\Skyra`. What you ask goes only to the AI service you chose. There is no account and no tracking. The full list is in [docs/SECURITY.md](docs/SECURITY.md).

## Build it yourself

You need Windows 10 or 11 and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
dotnet build src/Skyra.Spatial -c Release -o dist/v2
dotnet build src/Skyra.Service -c Release -o dist/app
dotnet test tests/Skyra.Tests
```

How it is put together: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Known limits

- Offline AI and hearing need an NVIDIA graphics card.
- Pressing buttons in other apps works best in ordinary Windows apps, and sometimes misses.
- FFmpeg is needed for cutting silence and making subtitles, and isn't included.

## Licence

The code is under the [MIT licence](LICENSE). SKYRA began from an open-source MIT project, whose copyright notice is kept in [LICENSE](LICENSE). Other people's work inside it is listed in [docs/THIRD_PARTY_LICENSES.md](docs/THIRD_PARTY_LICENSES.md).

## Website

SKYRA is made by [Vynoriq](https://vynoriq.com). More free apps and tools: **[vynoriq.com/software](https://vynoriq.com/software/)**
