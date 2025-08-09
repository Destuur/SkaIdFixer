# SkaldFixer

**SkaldFixer** is a small utility tool designed to automatically fix the settingsX.xml file for Skald projects in Kingdom Come: Deliverance 2 mods.

## Features
Scans the `settingsX.xml` file for `<SkaldProject>` elements missing the DatabaseSchema attribute.

- Adds the missing attribute `DatabaseSchema="kcd2"` where needed.

- Saves the modified file directly in the original directory.

- Optionally launches the target application (e.g., the Skald editor) after applying fixes to streamline your workflow.

## Benefits
- Eliminates the need for manual XML editing.

- Prevents errors and crashes caused by missing attributes.

- Easily integrates into KCD2 modding workflows.

- Simple and fast to use.

## Usage
1. Place SkaldFixer.exe in the same folder as your `settingsX.xml` and the target application executable (e.g., `Skald2.exe`).

2. Run SkaldFixer.exe.

3. The tool will update the Settings.xml file and then start the target application automatically.

## Requirements
- .NET Runtime (at least .NET 6)

- Recommended on Windows OS

## License
MIT License — see LICENSE file.
