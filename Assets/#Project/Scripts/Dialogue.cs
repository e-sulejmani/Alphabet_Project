using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "Dialogue", menuName = "Dialogue System/Dialogue")]
public class Dialogue : ScriptableObject
{
    public List<Line> lines = new();
    public static Dialogue Load(string relativePath)
    {
        return Resources.Load<Dialogue>($"Dialogues/{relativePath}");
    }


    [Serializable]
    public struct Line
    {
        public Character character;
        public string text;
        public string GetCharacterName()
        {
            switch (character)
            {
                case Character.Majuscule:
                    return "Majuscule O";
                default:
                    return "Unknown";
            }
        }
        public enum Character
        {
            Majuscule,

        }
    }
}
