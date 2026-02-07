using System;
using System.IO;
using NUnit.Framework;

namespace EntropyReductionServices.EmptyFolderTool.Tests
{
    /// <summary>
    /// Unit tests for the Empty Folder Tool.
    /// </summary>
    public class EmptyFolderToolTests
    {
        private string _testRootPath;

        [SetUp]
        public void SetUp()
        {
            // Create a temporary directory for testing
            _testRootPath = Path.Combine(Path.GetTempPath(), $"EmptyFolderToolTests_{Guid.NewGuid():N}");
            Directory.CreateDirectory(_testRootPath);
        }

        [TearDown]
        public void TearDown()
        {
            // Clean up test directory
            if (Directory.Exists(_testRootPath))
            {
                Directory.Delete(_testRootPath, true);
            }
        }

        [Test]
        public void IsEmptyRecursive_EmptyFolder_ReturnsTrue()
        {
            // Arrange
            var emptyFolder = Path.Combine(_testRootPath, "EmptyFolder");
            Directory.CreateDirectory(emptyFolder);

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(emptyFolder);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void IsEmptyRecursive_FolderWithOnlyMetaFile_ReturnsTrue()
        {
            // Arrange
            var folder = Path.Combine(_testRootPath, "FolderWithMeta");
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "SomeFile.meta"), "fileFormatVersion: 2");

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(folder);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void IsEmptyRecursive_FolderWithNonMetaFile_ReturnsFalse()
        {
            // Arrange
            var folder = Path.Combine(_testRootPath, "FolderWithFile");
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "Script.cs"), "// code");

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(folder);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void IsEmptyRecursive_FolderWithEmptySubfolder_ReturnsTrue()
        {
            // Arrange
            var parentFolder = Path.Combine(_testRootPath, "Parent");
            var childFolder = Path.Combine(parentFolder, "Child");
            Directory.CreateDirectory(childFolder);

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(parentFolder);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void IsEmptyRecursive_FolderWithSubfolderContainingFile_ReturnsFalse()
        {
            // Arrange
            var parentFolder = Path.Combine(_testRootPath, "Parent");
            var childFolder = Path.Combine(parentFolder, "Child");
            Directory.CreateDirectory(childFolder);
            File.WriteAllText(Path.Combine(childFolder, "Script.cs"), "// code");

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(parentFolder);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void IsEmptyRecursive_FolderWithMixedMetaAndNonMetaFiles_ReturnsFalse()
        {
            // Arrange
            var folder = Path.Combine(_testRootPath, "MixedFolder");
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "Script.cs"), "// code");
            File.WriteAllText(Path.Combine(folder, "Script.cs.meta"), "fileFormatVersion: 2");

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(folder);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void IsEmptyRecursive_DeeplyNestedEmptyFolders_ReturnsTrue()
        {
            // Arrange
            var deepPath = Path.Combine(_testRootPath, "Level1", "Level2", "Level3", "Level4");
            Directory.CreateDirectory(deepPath);

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(Path.Combine(_testRootPath, "Level1"));

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void IsEmptyRecursive_DeeplyNestedWithFileAtBottom_ReturnsFalse()
        {
            // Arrange
            var deepPath = Path.Combine(_testRootPath, "Level1", "Level2", "Level3", "Level4");
            Directory.CreateDirectory(deepPath);
            File.WriteAllText(Path.Combine(deepPath, "Deep.txt"), "content");

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(Path.Combine(_testRootPath, "Level1"));

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void IsEmptyRecursive_MultipleEmptySubfolders_ReturnsTrue()
        {
            // Arrange
            var parentFolder = Path.Combine(_testRootPath, "Parent");
            Directory.CreateDirectory(Path.Combine(parentFolder, "Child1"));
            Directory.CreateDirectory(Path.Combine(parentFolder, "Child2"));
            Directory.CreateDirectory(Path.Combine(parentFolder, "Child3"));

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(parentFolder);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void IsEmptyRecursive_OneOfMultipleSubfoldersHasFile_ReturnsFalse()
        {
            // Arrange
            var parentFolder = Path.Combine(_testRootPath, "Parent");
            Directory.CreateDirectory(Path.Combine(parentFolder, "Child1"));
            Directory.CreateDirectory(Path.Combine(parentFolder, "Child2"));
            var child3 = Path.Combine(parentFolder, "Child3");
            Directory.CreateDirectory(child3);
            File.WriteAllText(Path.Combine(child3, "File.txt"), "content");

            // Act
            var result = EmptyFolderTool.IsEmptyRecursive(parentFolder);

            // Assert
            Assert.IsFalse(result);
        }
    }
}
