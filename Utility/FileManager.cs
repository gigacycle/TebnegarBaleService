using System;
using System.IO;

namespace BaleService.Utility
{
    public class FileManager
    {
        public static string StoreTemprory(long admitNumber, string fileName, byte[] file, DateTime lastWriteTime)
        {
            string result;
            try
            {
                result = GetTempPath();
                if (result == null)
                    return result;

                result += admitNumber.ToString() + "\\";

                if (!Directory.Exists(result))
                    Directory.CreateDirectory(result);

                result += fileName;
                File.WriteAllBytes(result, file);
                File.SetLastWriteTime(result, lastWriteTime);
            }
            catch (Exception e)
            {
                Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Warning, string.Format("Error stoing file in temp directory. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                result = null;
            }
            return result;
        }

        public static string GetTempPath()
        {
            string result = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\TebnegarBaleService";
            try
            {
                if (!Directory.Exists(result))
                    Directory.CreateDirectory(result);
                result += "\\";
            }
            catch (Exception e)
            {
                Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Warning, string.Format("Error getting temp directory. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                result = null;
            }
            return result;
        }

        public static bool IsLocalFileExist(long admitNumber, string fileName)
        {
            bool result = false;
            try
            {
                if (admitNumber > 0 && !string.IsNullOrEmpty(fileName))
                    result = File.Exists(GetPath(admitNumber, fileName));
            }
            catch (Exception e)
            {
                Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Warning, string.Format("Error checking for local file path existance. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                result = false;
            }
            return result;
        }

        public static string GetPath(long admitNumber, string fileName)
        {
            return GetTempPath() + admitNumber.ToString() + "\\" + fileName;
        }

        public static bool IsFileLocked(string filePath)
        {
            try
            {
                FileInfo file = new FileInfo(filePath);
                using (FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    stream.Close();
                }
            }
            catch (IOException)
            {
                //the file is unavailable because it is:
                //still being written to
                //or being processed by another thread
                //or does not exist (has already been processed)
                return true;
            }

            //file is not locked
            return false;
        }

        public static void CleanTempFolder()
        {
            try
            {
                string tempPath = GetTempPath();
                if (!Directory.Exists(tempPath))
                    return;
                foreach (var admitDir in Directory.GetDirectories(tempPath))
                {
                    foreach (var file in Directory.GetFiles(admitDir))
                    {
                        try
                        {
                            File.Delete(file);
                        }
                        catch { }
                    }
                    try
                    {
                        Directory.Delete(admitDir, recursive: true);
                    }
                    catch { }
                }
            }
            catch
            { }
        }
    }
}
