using System;
using UnityEngine;
using UnityEngine.UIElements;

// store the text and styles for the Inspector
public class Readme : ScriptableObject
{
    public StyleSheet commonStyle;
    public StyleSheet darkStyle;
    public StyleSheet lightStyle;
    public Texture2D icon;
    public string title;
    public Section[] sections;

    // let Unity save each section inside the readme asset
    [Serializable]
    public class Section
    {
        public string heading, text, linkText, url;
    }
}
