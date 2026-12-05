# Dinh Hung Luu

**English** · [Tiếng Việt](README.vi.md)

Dinh Hung Luu is a local video editor. Import footage, edit it on a timeline, and export video on your computer. Claude and ChatGPT/Codex can help write scripts and automate edits.

![Projects page showing New project, editing tools, and saved projects](docs/anh/01-trang-du-an.png)

## Install and open the editor

If you have the packaged Windows app, open `Dinh Hung Luu.exe` from its installation folder. To run the GitHub source on Windows, follow the steps below in PowerShell.

1. Install [Node.js](https://nodejs.org/en/download), [FFmpeg](https://ffmpeg.org/download.html), and Chrome or Edge. Use `ffmpeg -version` and `ffprobe -version` to check that both tools are on your `PATH`. The tested versions were Node.js 26.14.0 and FFmpeg 9.0.2.
2. Clone the repository and install the Node and rendering dependencies.

   ```powershell
   git clone https://github.com/luudhung/AUTOMATIC-EDIT-VIDEO-WITH-CLAUDE.git
   cd AUTOMATIC-EDIT-VIDEO-WITH-CLAUDE
   npm.cmd ci --prefix .\ma-nguon\app
   npm.cmd install --prefix .\ma-nguon\tools\node --no-save hyperframes@0.10.11
   ```

3. Start the editor, then open [Dinh Hung Luu on this computer](http://127.0.0.1:8765/). Keep PowerShell open while editing or exporting.

   ```powershell
   node .\ma-nguon\app\server.mjs --port 8765
   ```

The editor opens in English by default. Choose **Tiếng Việt** in the sidebar or under **Settings → Appearance** to switch languages. The editor remembers your choice.

Manual editing and export run locally. Voice generation, transcription, and local AI editing use additional voice or model packs when enabled.

### Optional FZ Poppins font

Copy your FZ Poppins fonts into `ma-nguon/app/fonts/` using the filenames below. Reload the editor to apply the font. Segoe UI is the fallback.

| Original file | Filename in the app |
| --- | --- |
| `FZ Poppins-Regular.ttf` | `fz-poppins-regular.ttf` |
| `FZ Poppins-Medium.ttf` | `fz-poppins-medium.ttf` |
| `FZ Poppins-SemiBold.ttf` | `fz-poppins-semibold.ttf` |
| `FZ Poppins-Bold.ttf` | `fz-poppins-bold.ttf` |

## Edit your first video

1. Select **New project** on the **Projects** page and name the project in the toolbar.
2. Open **Media**. Click the import area or drag video, images, or audio into it. Select a clip in the media library to add it to the timeline.
3. Select a timeline clip to adjust its trim points, speed, or volume. Move the playhead to a cut point and select **Split**.
4. Use the sidebar to add audio, text, captions, transitions, or filters. Press **Space** to preview and **Ctrl+Z** to undo.
5. When the toolbar shows **Saved**, return to **Home** to find the project under **Saved projects**. Keep its source footage in the media folder so the project can reopen.

![Editor with a sample clip in the media library, preview, clip controls, and timeline](docs/anh/02-trinh-dung.png)

## Connect Claude or ChatGPT/Codex

Open **Settings → AI connections**. API keys are stored in the local settings file.

- **Claude through the API**. Choose **Anthropic API**, paste a key from the [Anthropic Console](https://console.anthropic.com/settings/keys), and select **Save**. Anthropic directs third-party integrations to use the API. [Anthropic authentication guidance](https://code.claude.com/docs/en/legal-and-compliance)
- **Claude Code CLI**. The local editor can open the installed Claude Code CLI sign-in. Claude Code handles authentication with the account you choose.
- **ChatGPT/Codex**. Select **Connect ChatGPT** or **Manage connection**. Choose the ChatGPT subscription option to use an installed, signed-in Codex CLI, or choose **OpenAI API key** to use your own key. Use the **ChatGPT / Codex** tile on the Projects page to select clips and request an edit.

Cloud features require an internet connection and use the allowance or billing of the account you connect.

![Settings with separate connections for Claude and ChatGPT/Codex](docs/anh/05-cai-dat.png)

## Write a script and record a voiceover

1. Open **Script editor**. Add a video topic or product, key details, format, tone, and duration. Expand **Advanced options** for more control, then select **Write script**.
2. Check the draft before recording. Use the dialogue and shot list to plan footage, or pass the dialogue to **Voiceover**.
3. In **Voiceover**, enter your text, choose a voice, and select **Generate voiceover**. Preview it before saving or adding it to your video. Install the requested voice pack if the app reports that a voice is missing.

![Script editor with a video brief and a separate draft pane](docs/anh/04-kich-ban.png)

## Export a video

1. Select **Export video** in the toolbar.
2. Name the file and pick an output folder. **MP4 · H.264 · 1080p · 30 fps** is a useful starting point. You can also export audio, GIFs, or a caption file when the project contains the corresponding content.
3. Select **Export** and wait for rendering to finish. Use **Exports** on the Projects page to open the output folder.

![Export dialog showing vertical MP4, H.264, 1080p, and 30 fps](docs/anh/03-xuat-video.png)

## Data and troubleshooting

| If you see this | What to check |
| --- | --- |
| The local page is unavailable | Check PowerShell for startup errors. If port 8765 is busy, start with `--port 8766` and open `http://127.0.0.1:8766/`. |
| FFmpeg or the rendering browser is unavailable | Check `ffmpeg` and `ffprobe` in PowerShell. Run the HyperFrames install command again and verify that Chrome or Edge can start. |
| Claude or Codex asks you to sign in | Confirm the selected connection method. Subscription sign-in and API-key authentication are separate options. |
| A project reports missing footage | Restore the original files to `ma-nguon/app/media/`, or replace the affected clips in the timeline. |

Projects live in `ma-nguon/app/du-an/`, imported footage in `ma-nguon/app/media/`, and exports in `ma-nguon/app/xuat/` by default. Back up both projects and source footage when moving to another computer.

The web editor and local server are under `ma-nguon/app/`. The Windows shell and LDH system helper sources are under `ma-csharp/`. The repository ships source and bundled assets. Windows binaries, downloadable models, FZ Poppins files, and personal settings are stored separately. [Third-party licenses](ma-nguon/app/giay-phep/GIAY-PHEP-BEN-THU-BA.txt)
