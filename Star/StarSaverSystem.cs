using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;

public static class StarSaverSystem
{
    public static void SaveTheLevelStarManager(LevelStarManager levelStarManager)
    {
        BinaryFormatter _formatter = new BinaryFormatter();
        string _pathToSave = Application.persistentDataPath + levelStarManager.StarSaveFileName;

        FileStream _stream = new FileStream(_pathToSave, FileMode.Create);

        ListStarDataSaved _listStarDataSaved = new ListStarDataSaved(levelStarManager);

        _formatter.Serialize(_stream, _listStarDataSaved);
        _stream.Close();
    }

    public static ListStarDataSaved LoadListStarDataSaved(LevelStarManager levelStarManager)
    {
        string _pathToSave = Application.persistentDataPath + levelStarManager.StarSaveFileName;
        if (!File.Exists(_pathToSave)){
            Debug.LogWarning("ListStarDataSaved file not found." + _pathToSave);
            return null;
        }
        else
        {
            BinaryFormatter _formatter = new BinaryFormatter();
            FileStream _stream = new FileStream(_pathToSave, FileMode.Open);
            ListStarDataSaved listStarDataSaved = _formatter.Deserialize(_stream) as ListStarDataSaved;
            _stream.Close();

            return listStarDataSaved;
        }
    }

    public static void RemoveListStarDataSaved()
    {
        string _pathToSave_table_1 = GameConstante.PATH_TO_SAVE_TABLE_1;
        if (File.Exists(_pathToSave_table_1))
        {
            File.Delete(_pathToSave_table_1);
            Debug.Log($"Sauvegarde deleted : {_pathToSave_table_1}");
        }
        else
        {
            Debug.LogWarning("Aucun fichier de sauvegarde a supprimer.");
        }
        string _pathToSave_table_2 = GameConstante.PATH_TO_SAVE_TABLE_2;
        if (File.Exists(_pathToSave_table_2))
        {
            File.Delete(_pathToSave_table_2);
            Debug.Log($"Sauvegarde deleted : {_pathToSave_table_2}");
        }
        else
        {
            Debug.LogWarning("Aucun fichier de sauvegarde a supprimer.");
        }
    }
}
