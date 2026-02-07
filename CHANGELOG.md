# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.2] - 2026-02-06

### Fixed
- Handle invalid or non-Assets paths in auto-delete mode (fixes ArgumentException on edge case paths)

## [1.0.1] - 2026-02-06

### Fixed
- Add missing Unity .meta files for all package assets (required for UPM packages)

### Added
- `scripts/generate-meta-files.sh` helper to generate .meta files
- CI validation for .meta file presence

## [1.0.0] - 2026-02-06

### Added
- Initial release as a UPM package
- Auto-delete mode: automatically removes empty folders when assets are moved or deleted
- Manual scan: print all empty folders in the project
- Manual delete: remove all empty folders in the project
- Menu items under `Assets > Empty Folder Tool`
- EditorPrefs persistence for auto-delete toggle state
- Proper namespace: `EntropyReductionServices.EmptyFolderTool`
- Assembly definition for Editor-only compilation
- Unit tests for `IsEmptyRecursive` logic
- MIT License
