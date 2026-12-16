using AudioSystem;
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SoundEntry
{
    public string name;
    public SoundData data;
}

[Serializable]
public class SoundGroup
{
    public string groupName;
    public List<string> entries;
} 

[CreateAssetMenu(fileName = "SoundLibrary", menuName = "Sound/SoundLibrary")]
public class SoundLibrary : ScriptableObject
{
    public List<SoundEntry> looseEntries;
    public List<SoundGroup> groups;

    public SoundData GetLooseDataFromName(string name)
    {
        SoundEntry entry = looseEntries.Find(x => x.name == name);

		return entry?.data;
    }

    public SoundData GetRandomDataFromGroup(string groupName)
    {
        SoundGroup group = groups.Find(x => x.groupName == groupName);
        int rnd = UnityEngine.Random.Range(0, group.entries.Count);
        
        return GetLooseDataFromName(group.entries[rnd]);
    }
}
