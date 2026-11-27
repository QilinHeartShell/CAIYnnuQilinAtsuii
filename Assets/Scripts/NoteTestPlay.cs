using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NoteTestPlay : MonoBehaviour
{
    public NoteSheetScriptable noteSheet;

    public TextMeshProUGUI textMeshProUGUI;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            PlayNotes();
        }
    }
    public void PlayNotes()
    {
        StartCoroutine(notePlayer());
    }

    public IEnumerator notePlayer()
    {
        foreach (Note n in noteSheet.notes){
            textMeshProUGUI.text = n.ToString();
            yield return new WaitForSeconds(0.5f);
        }
        yield return null;
    }
}
