# Linux Editor Repaint Fix for Unity

On Linux, the Unity editor often doesn't redraw its panels when its window is shown again: switch
back to its workspace in **i3** (or another tiling window manager), un-minimise it or uncover it, and the
panels stay stale or blank until you hover each one. Unity has tracked this as *Won't Fix*, and no
compositor setting reliably helps.

This package repaints every editor view whenever the editor regains focus (and a few more times over the
next ~0.6 s in case the window is still being mapped). No flicker, no window-manager scripts.

It only compiles on Linux (`UNITY_EDITOR_LINUX`), so it's safe in projects shared with Windows or macOS
users, and it never ends up in builds.

## Install

**Package Manager → + → Add package from git URL…**

```
https://github.com/t3chno8uddha/unity-linux-repaint.git
```

or add it to `Packages/manifest.json`:

```json
"com.t3chno8uddha.linux-repaint": "https://github.com/t3chno8uddha/unity-linux-repaint.git"
```

Pin a version by appending a tag, e.g. `...unity-linux-repaint.git#v1.0.0`.

## Use

Nothing to do: it works as soon as it's installed. **Tools → Linux Repaint Fix** has:

- **Enabled**: turn the automatic repaint on or off (saved per machine).
- **Repaint Now**: repaint everything once by hand.

Tested on Unity 6 (6000.7) with i3 on X11. Needs Unity 2021.3 or newer.

## License

MIT
