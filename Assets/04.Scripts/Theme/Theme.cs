using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ThemeKind
{
    Classroom,
    Castle,
    Fastfood,
    Spaceship,
}

public class Theme
{
    internal int no = -1;
    internal string name = "";
    internal string korName = "";
    internal bool isStore = true;
    internal Payment payment = Payment.talent;
    internal int price = 0;
}
