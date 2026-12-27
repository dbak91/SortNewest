## SortNewest
An accessibility watcher that automatically selects a configured **Sort by...** option in the stock Android file picker. **Modified (newest first)** remains the default.

- **Website:** [dbak91.co.uk/projects/sortnewest.html](https://dbak91.co.uk/projects/sortnewest.html)
- **Android Package ID:** `uk.co.dbak91.sortnewest`
- **Releases:** [GitHub Releases](https://github.com/dbak91/SortNewest/releases/latest) (signed under `dbak91.co.uk`, with SHA-256 checksums)

> **Upgrading from v2.2 or earlier:** From v2.3 onward, SortNewest uses the `uk.co.dbak91.sortnewest` package ID and a dedicated `dbak91.co.uk` release signing key. Please uninstall the previous `com.companyname.SortNewest` build before installing v2.3+.

Confirmed picker options are file name A–Z/Z–A, type A–Z/Z–A, size smallest/largest first, and modified oldest/newest first.

Sorting is skipped when the picker is opened to save a file.

## Notes 
- Only tested in English but attempts to use general android translations for automation. (the in app text remains English)
- Only tested on Pixel 7 emulated and Pixel 8a physical.
  
## Usage Instructions
- Enable Accessibility settings
- Choose an automatic sort order (or keep the newest-first default)
- Enable Monitoring
- Test picker

## Installation instructions [Accessibility options](video in release)
- Enable developer mode and unknown sources (Google for your model)
- Install apk by following the prompts (see tutorial)
- Open app, First press 'open accessibility settings', then attempt to turn on the setting for SortNewest and close the warning.
- Next on Android, go to Settings-Apps-SortNewest-Hamburger(Three dots)-Allow restricted settings (Note if you did not attempt to turn it on in the previous step this option will not be listed. Repeat previous)
- Go back to SortNewest-Open accessibility or get there through Android Accessibility settings and open for SortNewest
- Turn on the first option for accessibility
- Return to SortNewest and enable monitoring and test 
<img width="864" height="1735" alt="Screenshot_20261020-120109" src="https://github.com/user-attachments/assets/d7170800-8ee2-492a-b436-c13cfe31f68f" />

<img width="864" height="1920" alt="Screenshot_20261106-172818" src="https://github.com/user-attachments/assets/393d3048-94fe-4a4a-8666-0b591f0fb507" />

## Credits
- [@ysosrsss](https://github.com/ysosrsss) for fixing the APK version mismatch (Obtainium update loop), skipping auto-sort in save mode (`ACTION_CREATE_DOCUMENT`), adding folder picker (`ACTION_OPEN_DOCUMENT_TREE`) sorting support, and keeping dialogs dark to match the app theme.

## License
Licensed under the [MIT License](LICENSE).

