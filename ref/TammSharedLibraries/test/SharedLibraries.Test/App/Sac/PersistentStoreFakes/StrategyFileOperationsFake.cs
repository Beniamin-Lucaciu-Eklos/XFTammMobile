using FastIO;
using PersistentStore.FileStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.IO;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static PersistentStore.FileStore.FileOperations;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public static class StrategyFileOperationsFake
{
    public static bool AddStrategyResult(StrategyResultFake result)
    {
        string resultsPath = SacApplication.Current.FileStorageOptions.ResultsPath;
        bool res = SaveResult(result, resultsPath, SUBFOLDER_INBOX);
        if (!res)
        {
            // try to save it as rejected
            SaveResult(result, resultsPath, SUBFOLDER_REJECTED);
        }
        return res;
    }

    public static bool DeleteResult(StrategyResultFake result)
    {
        bool res = true;
        string afterNotifyAction = SacApplication.Current.FileStorageOptions.AfterNotifyAction;
        if (afterNotifyAction == SacFileStorageOptions.VALUE_MOVE_AFTERNOTIFYACTION)
        {
            res = SaveResult(result, SacApplication.Current.FileStorageOptions.ResultsPath, SUBFOLDER_RECEIVED);
        }
        return res;
    }

    private static bool SaveResult(StrategyResultFake result, string Key_Folder, string subFolder)
    {
        string filePath = BuildFullPathFileName(Key_Folder, subFolder, result.IDTLT + ".xml"); //Gli IDTLT dei 169MHz contengono '*' come quarto carattere
        return FileOperations.SaveResult(result, filePath) != null;
    }

    public static string AddBinaryResult(StrategyResultExFake result, string extension = "bil")
    {
        return SaveBinaryResult(result, SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, extension);
    }

    /// <summary>
    /// Adds/Updates a result to the store in binary format
    /// </summary>
    /// <param name="result">Struttura da serializzare</param>
    /// <returns>true if saved correctly</returns>
    public static string AddBinaryResult(StrategyResultEx2Fake result, string extension = "bir")
    {
        return SaveBinaryResult(result, SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, extension);
    }

    public static string BackupBinaryResult(StrategyResultEx2Fake result)
    {
        return SaveBinaryResult(result, SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_RUNNING, "bir");
    }

    public static string RejectBinaryResult(StrategyResultEx2Fake result)
    {
        return SaveBinaryResult(result, SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_REJECTED, "bir");
    }

    public static int RestoreAllBinaryResults(string extension = "bin")
    {
        return RestoreAll(SacApplication.Current.FileStorageOptions.PushPath, extension);
    }

    public static string GetOldestBackupPush(string extrafolder)
    {
        string template = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_RUNNING, string.Empty, extrafolder);
        return GetOldestFile(template);
    }
    public static string GetOldestPush(string extrafolder)
    {
        string template = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, string.Empty, extrafolder);
        return GetOldestFile(template);
    }

    //Per evitare di cercare sempre i file più vecchio preparo una lista ordinata che rimane valide finché non è esaurita
    static readonly Dictionary<string, Queue<string>> BufferedOrderedLists = new Dictionary<string, Queue<string>>();
    private static string GetOldestFile(string template)
    {
        if (!BufferedOrderedLists.TryGetValue(template, out Queue<string> elenco))
        {
            Tuple<string, DateTime>[] tmp = FastDirectoryEnumerator.EnumerateFiles(template).Select(t => Tuple.Create(t.Path, t.LastWriteTime)).ToArray();
            if (tmp.Length == 0)
                return string.Empty;
            if (tmp.Length == 1)
                return Path.Combine(template, tmp[0].Item1);
            else
            {
                elenco = new Queue<string>(tmp.OrderBy(t => t.Item2).Select(v => v.Item1));
                BufferedOrderedLists.Add(template, elenco);
            }
        }
        string result = elenco.Dequeue();
        if (elenco.Count == 0)
            BufferedOrderedLists.Remove(template);
        return result;
    }


    public static bool ReInsertFile(string extrafolder, string FileName)
    {
        string template = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_RUNNING, string.Empty, extrafolder);
        return ReInsertOldestFile(template, FileName);
    }

    private static bool ReInsertOldestFile(string template, string FileName)
    {
        try
        {
            if (!BufferedOrderedLists.TryGetValue(template, out Queue<string> elenco))
            {
                elenco = new Queue<string>(new List<string>() { FileName });
                BufferedOrderedLists.Add(template, elenco);
                return true;
            }
            //Inserimento in testa
            List<string> newelenco = elenco.ToList();
            newelenco.Insert(0, FileName);
            BufferedOrderedLists[template] = new Queue<string>(newelenco);
            return true;
        }
        catch (Exception ex)
        {
            LoggerManager.Error($"[ReInsertOldestFile]: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Sposta i file che sono in Inbox (residuo di un crash) nella Running perché siano processati nuovamente
    /// </summary>
    /// <param name="folders"></param>
    public static string[] GetInboxPushFiles(string folder)
    {
        var pushPath = SacApplication.Current.FileStorageOptions.PushPath;

        //Extra work: controlla che le cartelle esistano, altrimenti le crea
        string TargetDirectory = BuildFullPathFileName(pushPath, SUBFOLDER_INBOX, string.Empty, folder);
        if (Directory.Exists(TargetDirectory))
        {
            return Directory.GetFiles(TargetDirectory);
        }
        else
        {
            string tmp = TargetDirectory;
            Directory.CreateDirectory(tmp);
            tmp = BuildFullPathFileName(pushPath, SUBFOLDER_RUNNING, string.Empty, folder);
            Directory.CreateDirectory(tmp);
            tmp = BuildFullPathFileName(pushPath, SUBFOLDER_REJECTED, string.Empty, folder);
            Directory.CreateDirectory(tmp);
            tmp = BuildFullPathFileName(pushPath, SUBFOLDER_RECEIVED, string.Empty, folder);
            Directory.CreateDirectory(tmp);
            return new string[0];
        }
    }

    public static string BackupFile(string Filename)
    {
        return MoveFile(Filename, SUBFOLDER_INBOX, SUBFOLDER_RUNNING);
    }
    public static string RestoreFile(string Filename)
    {
        return MoveFile(Filename, SUBFOLDER_RUNNING, SUBFOLDER_INBOX);
    }

    private static int RestoreAll(string Folder, string extension)
    {
        string[] names = Directory.GetFiles(Path.Combine(Folder, SUBFOLDER_RUNNING), "*." + extension);
        int n = 0;
        foreach (string item in names)
        {
            MoveFile(item, SUBFOLDER_RUNNING, SUBFOLDER_INBOX);
            ++n;
        }
        return n;
    }

    private static string SaveBinaryResult(IIdentifiable entity, string Folder, string subFolder, string extension = "bin")
    {
        //string filename = enr.DiscoService + "." + extension;
        string filename = entity.Id + "." + extension;
        string FileSystemCompletePath = BuildFullPathFileName(Folder, subFolder, filename);
        FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationProtoBuffer());
        if (entity.GetType().IsSubclassOf(typeof(StrategyResultExFake))) //StrategyResultEx2
            return (fss.SerializeObject(entity as StrategyResultEx2Fake, FileSystemCompletePath)) ? fss.Name : null;
        if (entity is StrategyResultExFake)
            return (fss.SerializeObject(entity as StrategyResultExFake, FileSystemCompletePath)) ? fss.Name : null;
        //if (entity is StrategyResult)
        //    return (BinarySerialization.SerializeObject(entity as StrategyResult, fs) > 0) ? fs.Name : null;
        return (fss.SerializeObject(entity, FileSystemCompletePath)) ? fss.Name : null;
    }

    public static T LoadBinaryResult<T>(string filename)
    {
        FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationProtoBuffer());
        fss.DeserializeObject(filename, out T result);
        return result;
    }
}
