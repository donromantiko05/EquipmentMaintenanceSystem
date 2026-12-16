using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System.Utilities
{
    /// <summary>
    /// Keeps equipment photos in a "Photos" folder next to the program.
    /// The database only stores the file name.
    /// </summary>
    public static class PhotoStore
    {
        private const long MaxFileSize = 5 * 1024 * 1024;

        private static string FolderPath
        {
            get { return Path.Combine(Application.StartupPath, "Photos"); }
        }

        /// <summary>Opens a picture the user picked, or throws a clear message if it cannot be used.</summary>
        public static Image LoadPicked(string sourcePath)
        {
            string extension = Path.GetExtension(sourcePath).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                throw new BusinessRuleException("Choose a JPG or PNG picture.");
            }

            if (new FileInfo(sourcePath).Length > MaxFileSize)
            {
                throw new BusinessRuleException("The picture is larger than 5 MB.");
            }

            Image image = TryLoad(sourcePath);
            if (image == null)
            {
                throw new BusinessRuleException("That file could not be opened as a picture.");
            }

            return image;
        }

        /// <summary>Copies the picture into the Photos folder and returns its new, unique file name.</summary>
        public static string Save(string sourcePath)
        {
            Directory.CreateDirectory(FolderPath);
            string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(sourcePath).ToLowerInvariant();
            File.Copy(sourcePath, Path.Combine(FolderPath, fileName));
            return fileName;
        }

        /// <summary>Removes a copy that was just made but is not used because saving failed.</summary>
        public static void Discard(string fileName)
        {
            File.Delete(Path.Combine(FolderPath, fileName));
        }

        /// <summary>Loads a saved photo, or returns null if there is none on this computer.</summary>
        public static Image Load(string fileName)
        {
            return fileName == null ? null : TryLoad(Path.Combine(FolderPath, fileName));
        }

        private static Image TryLoad(string path)
        {
            try
            {
                // Copying the picture lets the file close, so it is never locked.
                using (MemoryStream stream = new MemoryStream(File.ReadAllBytes(path)))
                using (Image original = Image.FromStream(stream))
                {
                    return new Bitmap(original);
                }
            }
            catch (IOException)
            {
                return null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
