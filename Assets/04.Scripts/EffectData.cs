using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectData : MonoBehaviour
{
    public enum SlotType
    {
        Head,
        Body,
        Leg,
        Effect,
    }

    public SlotType slotType = SlotType.Effect;
}
