#!/bin/bash
# Generate Unity .meta files for all assets in the package
# Unity requires .meta files for every file and folder in a package

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PACKAGE_ROOT="$(dirname "$SCRIPT_DIR")"

# Generate a deterministic GUID from a path
# Uses md5 hash of the path, truncated to 32 hex chars
generate_guid() {
    local path="$1"
    echo -n "$path" | md5 | cut -c1-32
}

# Generate meta file for a folder
generate_folder_meta() {
    local folder_path="$1"
    local meta_path="${folder_path}.meta"
    local relative_path="${folder_path#$PACKAGE_ROOT/}"
    local guid=$(generate_guid "$relative_path")

    if [ -f "$meta_path" ]; then
        echo "  [skip] $relative_path.meta (exists)"
        return
    fi

    cat > "$meta_path" << EOF
fileFormatVersion: 2
guid: ${guid}
folderAsset: yes
DefaultImporter:
  externalObjects: {}
  userData:
  assetBundleName:
  assetBundleVariant:
EOF
    echo "  [create] $relative_path.meta"
}

# Generate meta file for a text/script file (.cs, .md, .json, .asmdef)
generate_text_meta() {
    local file_path="$1"
    local meta_path="${file_path}.meta"
    local relative_path="${file_path#$PACKAGE_ROOT/}"
    local guid=$(generate_guid "$relative_path")
    local extension="${file_path##*.}"

    if [ -f "$meta_path" ]; then
        echo "  [skip] $relative_path.meta (exists)"
        return
    fi

    # Different importer types based on extension
    case "$extension" in
        cs)
            cat > "$meta_path" << EOF
fileFormatVersion: 2
guid: ${guid}
MonoImporter:
  externalObjects: {}
  serializedVersion: 2
  defaultReferences: []
  executionOrder: 0
  icon: {instanceID: 0}
  userData:
  assetBundleName:
  assetBundleVariant:
EOF
            ;;
        asmdef)
            cat > "$meta_path" << EOF
fileFormatVersion: 2
guid: ${guid}
AssemblyDefinitionImporter:
  externalObjects: {}
  userData:
  assetBundleName:
  assetBundleVariant:
EOF
            ;;
        *)
            # Default text importer for .md, .json, .txt, etc.
            cat > "$meta_path" << EOF
fileFormatVersion: 2
guid: ${guid}
TextScriptImporter:
  externalObjects: {}
  userData:
  assetBundleName:
  assetBundleVariant:
EOF
            ;;
    esac
    echo "  [create] $relative_path.meta"
}

echo "Generating Unity .meta files for package..."
echo "Package root: $PACKAGE_ROOT"
echo ""

cd "$PACKAGE_ROOT"

# Files that need meta files at package root
ROOT_FILES=(
    "package.json"
    "README.md"
    "CHANGELOG.md"
    "LICENSE.md"
)

echo "Root files:"
for file in "${ROOT_FILES[@]}"; do
    if [ -f "$file" ]; then
        generate_text_meta "$PACKAGE_ROOT/$file"
    fi
done

# Folders that need meta files
FOLDERS=(
    "Editor"
    "Tests"
    "Tests/Editor"
)

echo ""
echo "Folders:"
for folder in "${FOLDERS[@]}"; do
    if [ -d "$folder" ]; then
        generate_folder_meta "$PACKAGE_ROOT/$folder"
    fi
done

# Find all .cs and .asmdef files and generate meta for them
echo ""
echo "Source files:"
find . -type f \( -name "*.cs" -o -name "*.asmdef" \) ! -path "./.git/*" | while read -r file; do
    generate_text_meta "$PACKAGE_ROOT/${file#./}"
done

echo ""
echo "Done! Run 'git status' to see generated files."
