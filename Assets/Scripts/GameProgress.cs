using System.Collections.Generic;
using UnityEngine;

// Remembers each level's result between scenes.
// Static data survives scene loads, so the Final Result scene can read it.
// No need to add this to any GameObject.
public static class GameProgress
{
    public struct LevelRecord
    {
        public int number;
        public string name;
        public int secondsLeft;
    }

    static readonly SortedDictionary<int, LevelRecord> records = new SortedDictionary<int, LevelRecord>();

    public static void RecordLevel(int number, string name, int secondsLeft)
    {
        records[number] = new LevelRecord { number = number, name = name, secondsLeft = secondsLeft };
    }

    public static IEnumerable<LevelRecord> Records => records.Values;
    public static int Count => records.Count;

    public static void Reset()
    {
        records.Clear();
    }

    // Clears old results each time Play is pressed in the Editor.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ClearOnStart()
    {
        records.Clear();
    }
}