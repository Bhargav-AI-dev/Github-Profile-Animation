# Github Profile Animation

A sunset over a mountain temple, with each of my public repositories appearing in the evening sky.

![Birds above a mountain temple at sunset, with a rotating selection of 36 repository names](assets/banner.gif)

[Browse the projects](PROJECTS.md) · [See every title at once](assets/index.png) · [Still image](assets/still.png)

## Use the banner

Paste this Markdown into a README to display the current animation.

```markdown
![Bhargav’s project showcase](https://raw.githubusercontent.com/bhargavm-iiits/Github-Profile-Animation/main/assets/banner.gif)
```

## Rebuild

Edit `repositories.txt` in playback order. Each line gets 45 frames at 60 milliseconds per frame. Update the links in `PROJECTS.md` when the list changes.

Run these commands from the repository root on Windows with Windows PowerShell 5.1, Georgia and Segoe UI installed.

```powershell
powershell.exe -NoProfile -File scripts/Render.ps1
powershell.exe -NoProfile -File tests/Banner.ps1
powershell.exe -NoProfile -File scripts/Index.ps1
```

The renderer compiles the C# layers in `src` with System.Drawing and WPF. It writes temporary files to `build` and the finished images to `assets`. The repository list is a snapshot and changes only when the banner is rebuilt.
