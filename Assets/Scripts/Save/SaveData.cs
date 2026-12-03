using System;

/// Everything that persists between play sessions.

[Serializable]
public class SaveData
{
    public int lastNightWon = 0;    
    public int money = 0;
    public bool gameCompleted = false;
}