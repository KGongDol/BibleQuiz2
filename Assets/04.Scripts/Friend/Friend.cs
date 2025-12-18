using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameAbilityType
{
    ExpBonus,
    TalentBonus,
    HeartBonus,
    ScoreBonus,
}

public enum SpecialAbility
{
    None,           // ¾øÀ½
    Hero,           // ¿µ¿õ
    Buttinsky,      // Âü°ßÀïÀÌ
    ThinEar,        // ÆÈ¶û±Í
    GuessMaster,    // Âï±â°í¼ö
    HeartCollector, // ÇÏÆ® ÀÚµ¿ ¼öÁı
}

public enum SpecialAbilityKor
{
    ¾øÀ½,           // ¾øÀ½
    ¿µ¿õ,           // ¿µ¿õ
    Âü°ßÀïÀÌ,       // Âü°ßÀïÀÌ
    ÆÈ¶û±Í,         // ÆÈ¶û±Í
    Âï±â°í¼ö,       // Âï±â°í¼ö
    ÇÏÆ®¼öÁı°¡,     // ÇÏÆ® ÀÚµ¿ ¼öÁı
}

public struct GameAbility
{
    internal GameAbilityType type;
    internal float startValue;
    internal float endValue;
}
 
public struct BibleAbility
{
    internal string sectionName;
    internal string sectionNameKor;
    internal int sectionIdx;
    internal float startValue;
    internal float endValue;
}

public class Friend
{
    internal int no;
    internal string path;
    internal string name;
    internal int price;
    internal Payment payment;
    internal bool isStore;
    internal string description;
    internal CharacType characType;

    // 0 : Exp, Talent, Heart, Score
    internal GameAbility[] gameAbility;

    // Bible Section
    internal BibleAbility[] bibleAbilitiy;

    internal SpecialAbility specialAbility;
}
