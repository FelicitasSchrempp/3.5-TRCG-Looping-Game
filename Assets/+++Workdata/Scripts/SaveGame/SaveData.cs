using System;
using UnityEngine;

[Serializable]
public class SaveData
{
    public SettingsData settingsData;
    public SaveSlot[] saveSlots = new SaveSlot[4];

    public enum SceneModeLoad
    {
        newGame,
        dayReset,
        sceneTransition,
        loadGame
    }
    public SceneModeLoad sceneMode = SceneModeLoad.newGame;
}

[Serializable]
public class SettingsData
{
    public float masterSoundValue = 0.75f;
    public bool fullscreenMode;
    public float motionBlurValue;
    public float brightnessValue;
}

[Serializable]
public class SaveSlot
{
    public Vector3 playerPosition;
    public float time;
    
    public Vector3 npcPosition;
    public float lastTimeInFirstScene;
    public float timeOfDeparture;
    public int lastNpcCorner;
}
