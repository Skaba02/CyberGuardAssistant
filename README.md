# CyberGuard Assistant — Part 2

## How to Run

1. Open `CyberGuardAssistant.csproj` in **Visual Studio 2022**
2. Copy `VoiceGreeting.wav` into the project folder (same level as the .csproj)
3. Press **F5** to build and run
4. A name-entry dialog appears first (same flow as Part 1)
5. The main chat window opens

---

## What Part 2 Added on Top of Part 1

| Part 1 (kept)                        | Part 2 (added)                              |
|--------------------------------------|---------------------------------------------|
| `ResponseEngine` with keyword map    | Random responses — 4 tips per keyword       |
| `SecurityTopic` catalog + matching   | Sentiment detection (worried/frustrated/curious) |
| `UserProfile` model                  | Memory — stores name + favourite topic      |
| `SanitizeInput` + category routing   | Conversation flow — "tell me more" follow-ups |
| Console ASCII banner                 | WinForms GUI with the same ASCII banner     |
| Console name prompt                  | GUI name-entry dialog (same flow)           |
| WAV audio playback                   | WAV plays on GUI startup via SoundPlayer    |

---

## File Structure

```
CyberGuardAssistant/
├── Program.cs                    ← Entry point (name dialog → opens GUI)
├── MainForm.cs                   ← GUI event handling
├── MainForm.Designer.cs          ← GUI layout and controls
├── Models/
│   ├── UserProfile.cs            ← User memory (Part 1 + FavouriteTopic added)
│   └── SecurityTopic.cs          ← Topic/category model (Part 1, unchanged)
├── Services/
│   └── ResponseEngine.cs         ← All chatbot logic (Part 1 extended)
├── VoiceGreeting.wav             ← Place here for voice greeting on startup
└── CyberGuardAssistant.csproj
```

---

## Example Conversations

```
You:  My name is Alex
Bot:  Nice to meet you, Alex! I will remember your name.

You:  I am worried about phishing
Bot:  It is completely understandable to feel that way...
      [phishing response]
      I hope that helps, Alex!

You:  Tell me more
Bot:  [another phishing tip — no need to retype the topic]

You:  I am interested in privacy
Bot:  Great! I will remember that you are interested in privacy.

You:  password
Bot:  [random tip from 4 password tips]
      As someone interested in privacy, you may also want to
      review your account security settings regularly.
```
