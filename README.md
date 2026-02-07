# Empty Folder Tool

A Unity editor tool to identify and remove empty folders from your project. Supports auto-delete mode and manual scanning.

## Why Do I Need This?

Empty folders are not committed by git, but their connected `.meta` files are. This creates an annoying cycle where team members with the folder constantly see `.meta` files being added, while team members without the folder see them being deleted.

This tool solves the problem by:
- **Auto-delete mode**: Automatically removes empty folders when you move or delete assets
- **Manual scanning**: Find and remove all empty folders in your project on demand

## Installation

### Via Scoped Registry (Recommended)

Add the following to your `Packages/manifest.json`:

```json
{
  "scopedRegistries": [
    {
      "name": "Entropy Reduction Services",
      "url": "https://cicd.entropyreductionservices.com/",
      "scopes": ["com.entropyreductionservices"]
    }
  ],
  "dependencies": {
    "com.entropyreductionservices.empty-folder-tool": "1.0.0"
  }
}
```

### Via Unity Package Manager (Git URL)

1. Open Unity and go to **Window > Package Manager**
2. Click the **+** button and select **Add package from git URL...**
3. Enter: `git@github.com:MatthewMaker/unity-empty-folder-tool.git`
4. Click **Add**

### Via manifest.json (Git)

Add the following to your `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.entropyreductionservices.empty-folder-tool": "git@github.com:MatthewMaker/unity-empty-folder-tool.git"
  }
}
```

### Local Development

For local development, you can reference a local folder:

```json
{
  "dependencies": {
    "com.entropyreductionservices.empty-folder-tool": "file:../unity-empty-folder-tool"
  }
}
```

## Usage

The tool adds menu items under **Assets > Empty Folder Tool**:

### Toggle Auto Delete

Enables or disables automatic empty folder removal. When enabled:
- Moving an asset from a folder will delete that folder if it becomes empty
- Deleting an asset will delete its parent folder if it becomes empty
- A checkmark indicates the feature is active
- The setting persists across Unity restarts (stored in EditorPrefs)

### Print empty folders

Scans your entire project and logs all empty folders to the Console without deleting them. Useful for reviewing what would be deleted before running the remove command.

### Remove empty folders

Scans your entire project and deletes all empty folders, logging each removal to the Console.

## What Counts as "Empty"?

A folder is considered empty if:
- It contains no files (except `.meta` files)
- All its subfolders are also empty (recursively)

## Requirements

- Unity 2021.3 or later

## License

MIT License - see [LICENSE.md](LICENSE.md) for details.

## Acknowledgments

Based on code from:
- https://gist.github.com/mrwellmann/c9c6bc416143a58d734077ffe57179a3
- http://ideaplusplus.com/emptydirectoriesremover-cs/
- https://gist.github.com/liortal53/780075ddb17f9306ae32
