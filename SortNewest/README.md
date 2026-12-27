# SortNewest

An Android-only .NET 10 MAUI app using Android 36 build properties, MAUI 10.0.20, and a dark settings-page design. Open SortNewest.slnx at the repository root. The project is SortNewest/SortNewest.csproj with package `uk.co.dbak91.sortnewest`. Website: https://dbak91.co.uk/projects/sortnewest.html — Repository: https://github.com/dbak91/SortNewest.

## Build and install

In Visual Studio 2026, select SortNewest as the startup project and deploy to a Pixel / stock Android device. Requires the .NET 10 MAUI Android workload and Android 36 SDK; minimum Android version is 7.0 (API 24), matching the template. Debug and Release builds produce an APK. No volume services or volume permissions are used.

Alternatively build SortNewest.csproj with `dotnet build -c Debug`. Find APKs under bin/Debug/net10.0-android36.0.

## Publish a signed ARM64 release

Uses a folder-publish workflow with local release-signing files. In Visual Studio, select **Release**, right-click **SortNewest** → **Publish**, then select **FolderProfile**.

From the directory containing SortNewest.csproj, run `dotnet publish SortNewest.csproj -c Release -p:PublishProfile=FolderProfile`.

The installable APK is `artifacts/android-arm64/SortNewest-Signed.apk` (package `uk.co.dbak91.sortnewest`, built via `scripts/Publish-Sideload.ps1`). This ARM64 build is intended for physical ARM64 devices such as the Pixel 8a, not the x64 emulator.

Release signing imports the local `release-signing/SortNewest.signing.props`. The `release-signing/` directory contains the keystore and password files, is excluded from Git, and must never be shared publicly or committed. Back up the entire directory securely; future app updates require the same signing key. Publishing with FolderProfile fails if signing is missing rather than using a debug key, and verifies the APK signature before publishing.

A release signed with this key cannot update an existing debug-signed installation. If Android reports a signature conflict, export anything needed before manually uninstalling the debug build; uninstalling clears preferences and requires accessibility consent again. Publishing does not uninstall or install the app automatically.

## Enable

1. Open **SortNewest** and choose an **Automatic sort order**, or keep the default **Modified (newest first)**.
2. Turn on **Picker monitoring**, and read/accept the accessibility explanation.
3. Tap **Open Accessibility Settings**. Enable **SortNewest — automatic sorting** (usually under downloaded apps).
4. If Android blocks the setting for a sideloaded APK, open Settings → Apps → SortNewest → three-dot menu → **Allow restricted settings**, then return to Accessibility. Only do this for a build you trust.
5. Return to the app and tap **Open Test File Picker**. No file needs to be selected; Back closes the test.
6. The service taps **More options → Sort by... → your chosen option**, and **OK/Apply** if the recognized dialog requires it.
7. A changed order applies when the next picker opens. To sort manually, pause monitoring first. To revoke access completely, turn the service off in Android Accessibility settings.

The confirmed stock DocumentsUI choices are:

- **Modified (newest first)** — default
- **Modified (oldest first)**
- **File name (A to Z)** and **File name (Z to A)**
- **Type (A to Z)** and **Type (Z to A)**
- **Size (largest first)** and **Size (smallest first)**

Android manages the enabled accessibility service; no foreground service, notification, boot receiver, or battery-exemption request is needed. Manufacturer restrictions or force-stop may prevent reconnection; check the connection status after reboot.

## Scope and privacy

- Supports stock DocumentsUI packages `com.google.android.documentsui` and `com.android.documentsui`, not Files by Google’s standalone browser, third-party managers, or custom app pickers.
- Uses the installed picker's own translated string resources for the device language, including either three dots or an ellipsis in **Sort by...**. Shared menu-label IDs are combined with an exact localized label and menu structure; recognized sort dialogs use the positive-button ID for confirmation. Does not use screen coordinates or select arbitrary files whose names match sort labels.
- Receives window-change events to cancel when another app takes focus. Only Files roots are traversed. Android may display a broader standard accessibility warning because the platform grants window-content access.
- No Internet or storage permissions, analytics, file-content access, file modification, or file selection. Preferences contain only monitoring on/off, the chosen sort order, and a generic last-action message. Picker-session state remains in memory only; folder paths are not tracked.
- This is visible UI automation, not a modification of Android’s default sorting. Menus may briefly open. Layout changes, list loading, locked/profile-isolated pickers, or missing controls can prevent automation.
- Checks once per picker opening, not per folder or storage-provider change. Completed or stopped attempts are not repeated while navigating within the picker. Leaving Files resets the session so the next picker opening can sort again. Temporary missing accessibility roots do not reset the session.
- Attempts are bounded. Unknown dialogs are not dismissed automatically. If a menu is left open, close it manually and reopen the picker. Turning monitoring off stops queued actions; turning off the accessibility service revokes access.

## Picker languages

The service reads `menu_sort`, `abc_action_menu_overflow_description`, and the resource for the configured choice from the supported DocumentsUI package. The choice resources are `sort_dimension_name_ascending`, `sort_dimension_name_descending`, `sort_dimension_file_type_ascending`, `sort_dimension_file_type_descending`, `sort_dimension_size_ascending`, `sort_dimension_size_descending`, `sort_dimension_date_ascending`, and `sort_dimension_date_descending`. Android selects the translations for the current device configuration, so there is no fixed language list or online translation dependency. All translations supplied by that installed picker can be used; languages it does not translate follow Android's normal resource fallback. The SortNewest settings page and status messages remain English.

Labels are resolved again when starting a new sorting attempt. Missing or inaccessible resources fall back to the original English labels. Matching remains exact, apart from surrounding whitespace and equivalent ellipsis punctuation. The service does not guess menu positions or sorting direction. Customized pickers that rename resources or use a different per-app language from the device may not match; unrecognized controls are left untouched.

Android package visibility is limited to the two supported DocumentsUI packages through manifest queries. Reading their installed string resources adds no permission request and does not read documents or transmit data.

## Device acceptance checks

A successful build cannot verify another app’s accessibility tree. Before relying on the app, perform these checks on the target Pixel:

- Keep the app default at **Modified (newest first)**. Set the picker to **File name (A to Z)**, open it through the test button, and confirm newest-first becomes selected and the resulting order is correct.
- Configure each of the other seven options in turn. Close and reopen the picker after each change; confirm the chosen option and direction are selected.
- Test a picker opened from another app and navigate between folders and storage providers; the sort menu must not reopen during navigation.
- Close the picker, then open a new picker request; sorting should run once again.
- Start with the configured option already selected: no repeated menu opening should occur.
- Repeat with another device language supported by the installed picker; confirm the localized configured option is selected. Include a right-to-left language where available. Restore your preferred language afterward. A build or resource-table inspection alone does not validate every translated UI.
- Leave the picker while automation starts: no clicks should occur in the next app.
- Turn monitoring off: sort controls must remain untouched. Turn the accessibility service off: status should show it is not connected.
- Try a custom picker: it must remain untouched.
- Leave Files open for a minute: it must not repeatedly open the menu.
- Reboot and verify accessibility reconnects; Android controls this lifecycle.

If a control is not recognized, provide the Android version and a screenshot of the overflow menu and sort dialog. For local diagnostics, `adb shell uiautomator dump /sdcard/window.xml` followed by `adb pull /sdcard/window.xml` captures UI labels/resource IDs. The dump can include private filenames; redact them before sharing. Never grant accessibility access or other elevated permissions via ADB just to bypass user consent.
