// MIT License
// Modified from https://gist.github.com/mrwellmann/c9c6bc416143a58d734077ffe57179a3

using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace EntropyReductionServices.EmptyFolderTool
{
    /// <summary>
    /// Unity editor tool to identify and remove empty folders from your project.
    /// </summary>
    /// <remarks>
    /// <para><b>Why do I need this?</b></para>
    /// <para>
    /// Empty folders are not committed by git but the connected meta files are.
    /// This creates a creation-deletion cycle between team members with and without such folders.
    /// </para>
    ///
    /// <para><b>Usage:</b></para>
    /// <para>The tool adds a new menu under Assets > Empty Folder Tool:</para>
    /// <list type="number">
    ///   <item><description>
    ///     <b>Toggle Auto Delete</b>: When enabled, automatically removes empty folders
    ///     when you move or delete assets. Logs each removed folder.
    ///   </description></item>
    ///   <item><description>
    ///     <b>Print empty folders</b>: Logs all empty folders in your project without deleting them.
    ///   </description></item>
    ///   <item><description>
    ///     <b>Remove empty folders</b>: Deletes all empty folders in your project and logs each removal.
    ///   </description></item>
    /// </list>
    ///
    /// <para><b>Acknowledgment:</b></para>
    /// <para>
    /// Based on code from http://ideaplusplus.com/emptydirectoriesremover-cs/
    /// and https://gist.github.com/liortal53/780075ddb17f9306ae32
    /// </para>
    /// </remarks>
    [InitializeOnLoad]
    public class EmptyFolderTool : AssetPostprocessor
    {
        private static bool _autoDelete;
        private const string MenuName = "Assets/Empty Folder Tool/";
        private const string MenuNameAutoDelete = MenuName + "Toggle Auto Delete";
        private const string AssetsFolderName = "Assets";

        /// <summary>
        /// Static constructor called on load thanks to the InitializeOnLoad attribute.
        /// </summary>
        static EmptyFolderTool()
        {
            _autoDelete = EditorPrefs.GetBool(MenuNameAutoDelete, false);

            // Delay until first editor tick so that the menu will be populated
            // before setting check state, and re-apply correct action
            EditorApplication.delayCall += () =>
            {
                PerformAction(_autoDelete);
            };
        }

        /// <summary>
        /// Toggles the auto-delete feature on or off.
        /// </summary>
        [MenuItem(MenuNameAutoDelete)]
        private static void ToggleAction()
        {
            PerformAction(!_autoDelete);
        }

        private static void PerformAction(bool enabled)
        {
            Menu.SetChecked(MenuNameAutoDelete, enabled);
            EditorPrefs.SetBool(MenuNameAutoDelete, enabled);
            _autoDelete = enabled;
        }

        /// <summary>
        /// Called by Unity's asset pipeline after assets are imported, deleted, or moved.
        /// Removes empty folders automatically if auto-delete is enabled.
        /// </summary>
        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (_autoDelete)
            {
                DeleteEmptyDirectories(deletedAssets);
                DeleteEmptyDirectories(movedFromAssetPaths);
            }
        }

        private static void DeleteEmptyDirectories(string[] paths)
        {
            foreach (var path in paths)
            {
                DeleteUpmostEmptyDirectory(path);
            }
        }

        private static void DeleteUpmostEmptyDirectory(string assetPath)
        {
            // Skip invalid or empty paths
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith(AssetsFolderName, StringComparison.Ordinal))
            {
                return;
            }

            try
            {
                var assetDir = Path.GetDirectoryName(assetPath);
                if (string.IsNullOrEmpty(assetDir) || assetDir == AssetsFolderName)
                {
                    return;
                }

                var absoluteDir = AssetPathToAbsolutePath(assetDir);
                var files = Directory.GetFiles(absoluteDir, "*.*", SearchOption.AllDirectories);

                if (files.Length == 0)
                {
                    AssetDatabase.DeleteAsset(assetDir);
                    Debug.Log($"[EmptyFolderTool] Deleted empty folder: {assetDir}");
                    DeleteUpmostEmptyDirectory(assetDir);
                }
            }
            catch (DirectoryNotFoundException)
            {
                // Folder already gone, no action needed
            }
            catch (ArgumentException)
            {
                // Invalid path characters - skip silently
            }
            catch (UnauthorizedAccessException e)
            {
                Debug.LogWarning($"[EmptyFolderTool] Permission denied: {e.Message}");
            }
            catch (IOException e)
            {
                Debug.LogWarning($"[EmptyFolderTool] File in use or I/O error: {e.Message}");
            }
            catch (Exception e)
            {
                // Catch-all for unexpected errors (PathTooLongException, etc.)
                Debug.LogException(e);
            }
        }

        /// <summary>
        /// Converts a Unity asset path (Assets/...) to an absolute filesystem path.
        /// </summary>
        /// <param name="assetPath">The Unity asset path starting with "Assets".</param>
        /// <returns>The absolute filesystem path.</returns>
        internal static string AssetPathToAbsolutePath(string assetPath)
        {
            return assetPath == AssetsFolderName
                ? Application.dataPath
                : Path.Combine(Application.dataPath, assetPath.Substring(AssetsFolderName.Length + 1));
        }

        /// <summary>
        /// Prints all empty folders in the project to the console without deleting them.
        /// </summary>
        [MenuItem(MenuName + "Print empty folders")]
        private static void PrintEmptyFoldersMenuItem()
        {
            var count = ProcessEmptyFolders(dryRun: true);
            Debug.Log($"[EmptyFolderTool] Found {count} empty folder(s).");
        }

        /// <summary>
        /// Removes all empty folders from the project.
        /// </summary>
        [MenuItem(MenuName + "Remove empty folders")]
        private static void RemoveEmptyFoldersMenuItem()
        {
            var count = ProcessEmptyFolders(dryRun: false);
            Debug.Log($"[EmptyFolderTool] Removed {count} empty folder(s).");
        }

        /// <summary>
        /// Processes all empty folders in the project.
        /// </summary>
        /// <param name="dryRun">If true, only logs folders without deleting them.</param>
        /// <returns>The number of empty folders found/processed.</returns>
        internal static int ProcessEmptyFolders(bool dryRun)
        {
            var projectSubfolders = Directory.GetDirectories(Application.dataPath, "*", SearchOption.AllDirectories);
            var emptyFolders = projectSubfolders.Where(IsEmptyRecursive).ToArray();

            var index = Application.dataPath.IndexOf(AssetsFolderName, StringComparison.CurrentCulture);
            var count = 0;

            foreach (var folder in emptyFolders)
            {
                if (Directory.Exists(folder))
                {
                    count++;
                    if (dryRun)
                    {
                        Debug.Log($"[EmptyFolderTool] Found empty folder: {folder}");
                    }
                    else
                    {
                        Debug.Log($"[EmptyFolderTool] Deleting: {folder}");
                        Directory.Delete(folder, true);
                        AssetDatabase.DeleteAsset(folder.Substring(index + 1));
                    }
                }
            }

            AssetDatabase.Refresh();
            return count;
        }

        /// <summary>
        /// Determines if a folder is empty recursively.
        /// A folder is considered empty if it contains only .meta files and all subdirectories are also empty.
        /// </summary>
        /// <param name="path">The absolute path to the folder.</param>
        /// <returns>True if the folder is empty, false otherwise.</returns>
        internal static bool IsEmptyRecursive(string path)
        {
            var files = Directory.GetFiles(path);
            var allFilesAreMeta = files.All(file => file.EndsWith(".meta", StringComparison.Ordinal));

            var subdirectories = Directory.GetDirectories(path, "*", SearchOption.TopDirectoryOnly);
            var allSubdirsEmpty = subdirectories.All(IsEmptyRecursive);

            return allFilesAreMeta && allSubdirsEmpty;
        }
    }
}
