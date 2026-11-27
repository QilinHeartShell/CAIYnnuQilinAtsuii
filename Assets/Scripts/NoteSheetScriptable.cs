using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(fileName = "New NoteSheet", menuName = "Scriptables/Notesheet")]

public class NoteSheetScriptable : ScriptableObject
{
    public float bpm;
    

    public Note[] notes;


}

public enum Note
{
    C1,
    C2,
    C4,
    C8,
    Cs1,
    Cs2,
    Cs4,
    Cs8,
    D1,
    D2,
    D4,
    D8,
    Ds1,
    Ds2,
    Ds4,
    Ds8,
    E1,
    E2,
    E4,
    E8,
    F1,
    F2,
    F4,
    F8,
    Fs1,
    Fs2,
    Fs4,
    Fs8,
    G1,
    G2,
    G4,
    G8,
    Gs1,
    Gs2,
    Gs4,
    Gs8,
    A1,
    A2,
    A4,
    A8,
    As1,
    As2,
    As4,
    As8,
    B1,
    B2,
    B4,
    B8,
    rest1,
    rest2,
    rest4,
    rest8,
    rest16
}