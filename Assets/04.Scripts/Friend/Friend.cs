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
    None,           // 없음
    Hero,           // 영웅
    Buttinsky,      // 참견쟁이
    ThinEar,        // 팔랑귀
    GuessMaster,    // 찍기고수
    HeartCollector, // 하트 자동 수집
}

public enum SpecialAbilityKor
{
    없음,           // 없음
    영웅,           // 영웅
    참견쟁이,       // 참견쟁이
    팔랑귀,         // 팔랑귀
    찍기고수,       // 찍기고수
    하트수집가,     // 하트 자동 수집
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
