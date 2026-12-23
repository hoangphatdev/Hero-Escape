using System;
using System.Collections.Generic;
using UnityEngine;

// Dữ liệu một lượt chơi, được ghi xuống đĩa dưới dạng JSON bởi SaveSystem.
[Serializable]
public class SaveData
{
    public int version;
    public bool completed;
    public int levelIndex;
    public bool hasCheckpoint;
    public int score;
    public int deathCount;
    public bool hasKey;
    public float elapsedTime;
    public Vector3 checkpoint;
    public int currentHealth;
    public int maxHealth;
    public int[] skillLevels;
    public List<string> collectedPickups = new List<string>();
    public string savedAtUtc;
}
