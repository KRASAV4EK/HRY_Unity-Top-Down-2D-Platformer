using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem{

    public static void SavePlayer(PlayerController player){
        BinaryFormatter formatter = new BinaryFormatter();
        
        string path = Application.dataPath + "/D&Dsave.bin";
        FileStream stream = new FileStream(path, FileMode.Create);

        PlayerData data = new PlayerData(player);

        formatter.Serialize(stream, data);
        stream.Close();
    }

    public static PlayerData LoadPlayer(){
        
        string path = Application.dataPath + "/D&Dsave.bin";

        if(File.Exists(path)){
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            PlayerData data = formatter.Deserialize(stream) as PlayerData;

            stream.Close();
            return data;
        } else{
            Debug.LogError("Save file " + path);
            return null;
        }
    }
}
