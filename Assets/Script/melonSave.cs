using System;
using System.IO;
using System.Text;
using UnityEngine;

public class melonSave
{
    //-------------------------------------
    public Action BEFORE_LOAD_RUN;
    //public Action AFTER_LOAD_RUN;
    public Action BEFORE_SAVE_RUN;
    public Action AFTER_SAVE_RUN;
    //-------------------------------------
    
    /// <summary>
    /// Initialize class
    /// </summary>
    public melonSave()
    {
        path = Path.Combine(Application.persistentDataPath, "save.data");
        Debug.Log("[Melon Save Utility]: Created Save Utility Class");
    }
    
    //----------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// Save path
    /// </summary>
    private string path;

    /// <summary>
    /// Get current save path
    /// </summary>
    /// <returns></returns>
    public string getPath()
    {
        return path;
    }

    /// <summary>
    /// Set new name for save file
    /// </summary>
    /// <param name="filename">filename and format</param>
    public void updateSaveName(string filename = "save.data")
    {
        path = Path.Combine(Application.persistentDataPath, filename);
    }
    //----------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// This class should be set to whatever class you want to save, is generic object type 
    /// </summary>
    private object SAVE_CLASS;
    
    /// <summary>
    /// Set save object.
    /// </summary>
    /// <param name="obj">Object to append to the save</param>
    public void setObject(object obj)
    {
        SAVE_CLASS = obj;
    }

    /// <summary>
    /// Get the save object as an object for whatever reason, idc what you do with this.
    /// </summary>
    /// <returns>Object that will be saved</returns>
    public object getSaveObject()
    {
        return SAVE_CLASS;
    }

    /// <summary>
    /// SAVE the currently loaded class into JSON file
    /// </summary>
    public void SAVE()
    {
        BEFORE_SAVE_RUN?.Invoke();
        string data = JsonUtility.ToJson(SAVE_CLASS);
        File.WriteAllText(path, data);
        Debug.Log("[Melon Save Utility]: Save data written");
        Debug.Log("[Melon Save Utility]: DATA: " + data);
        AFTER_SAVE_RUN?.Invoke();
    }

    /// <summary>
    /// Load the current path
    /// </summary>
    /// <returns>CLASS data loaded from the JSON file</returns>
    public object LOAD()
    {
        BEFORE_LOAD_RUN?.Invoke();

        if (!File.Exists(path))
        {
            Debug.Log("[Melon Save Utility]: No save file found.");
            return SAVE_CLASS;
        }
        string dataRead = File.ReadAllText(path);
        var DATA = JsonUtility.FromJson(dataRead, SAVE_CLASS.GetType());
        Debug.Log("[Melon Save Utility]: Save data loaded.");

        //AFTER_LOAD_RUN?.Invoke();
        return DATA ?? SAVE_CLASS;
    }

    //----------------------------------------------------------------------------------------------------------------
    
    private string EncryptToBase64(string data)
    {
        byte[] bytesToEncode = Encoding.UTF8.GetBytes(data);
        string base64String = Convert.ToBase64String(bytesToEncode);
        return base64String;
    }

    private string DecryptFromBase64(string base64Data)
    {
        byte[] bytesToDecode = Convert.FromBase64String(base64Data);
        string decryptedData = Encoding.UTF8.GetString(bytesToDecode);
        return decryptedData;
    }

    //----------------------------------------------------------------------------------------------------------------
}