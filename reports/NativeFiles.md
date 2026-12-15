# Windows file workflow · Stage 2B

15 December 2026, x64, 225% display. Executed in the interactive Release app with a test-only session (no preference file) using keyboard and Windows UI Automation. Source was [our Stage 2A light-theme capture](2A-Light.png).

1. File → Import layer opened the native picker. Opening the 2790 × 1800 PNG selected the new 2A-Light layer and the history indicator showed 20.4 MiB.
2. Both export commands opened the native Save dialog. The proposed names were Ink.png and Painting.png. Saved distinct files in ignored scratch. Both reported success.
3. Decoded each output with Skia and compared **all 12 million pixels** against the centered input and the appropriate exterior (opaque white or transparent black). [Exact counts and hashes](native-pixels.txt).
4. Alt+F4 showed Unsaved changes even after both exports. Cancel kept the selected imported layer. Ctrl+Z restored Layer 2 in a single step. Alt+F4 then closed without a warning. No user artwork was opened.

