using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class personFullMenu : MonoBehaviour
{
    [SerializeField] public Color lockColor;
    [SerializeField] public Color unlockColor;
    
    [SerializeField] private GameObject star;
    [SerializeField] private int posPlusINIT = 50;
    
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Image cardImage;
    [SerializeField] private TextMeshProUGUI cardName;
    
    [SerializeField] private Image PERSON_IMAGE;
    
    [SerializeField] private TextMeshProUGUI dayText;

    private person loadedPersonRef;
    [SerializeField] private Animator theRankThing;

    public void RANK_CHOICE(bool choice) {
        switch (choice) {
            case true:
                loadedPersonRef.LINKPOINT += 1;
                
                var _save = new melonSave();
                _save.setObject(loadedPersonRef);
                _save.updateSaveName($"{loadedPersonRef.name}.data");
                loadedPersonRef.saveableDate = loadedPersonRef.lastSeen.ToString(CultureInfo.InvariantCulture);
                _save.SAVE();
                Debug.Log("Tried saving over person");
                
                break;
        }
        
        theRankThing.SetTrigger("out");
        LOAD_PERSON(loadedPersonRef);
    }
    
    public void ADD_HANGOUT() {
        loadedPersonRef.hangoutAmount += 1;
        if (loadedPersonRef.hangoutAmount >= loadedPersonRef.LINKPOINT * 4)
        {
            theRankThing.SetBool("rankRec", true);
        } 
        else
        {
            theRankThing.SetBool("rankRec", false);
            StartCoroutine(enumerator());
            IEnumerator enumerator()
            {
                yield return new WaitForSeconds(2f);
                theRankThing.SetTrigger("out");
                LOAD_PERSON(loadedPersonRef);
            }
        }
        
        loadedPersonRef.lastSeen = DateTime.Now;
        theRankThing.SetTrigger("in");
        
        var _save = new melonSave();
        _save.setObject(loadedPersonRef);
        _save.updateSaveName($"{loadedPersonRef.name}.data");
        loadedPersonRef.saveableDate = loadedPersonRef.lastSeen.ToString(CultureInfo.InvariantCulture);
        _save.SAVE();
        Debug.Log("Tried saving over person");
    }

    private void Awake()
    {
        int s = 9;
        int posPlus = posPlusINIT;
        while (s-- != 0) {
            var __x = Instantiate(star, star.transform.parent);
            __x.transform.localPosition += new Vector3(posPlus, 0, 0);
            posPlus += posPlusINIT;
        }
    }

    public void LOAD_PERSON(person person) {
        loadedPersonRef = person;
        
        rankText.text = $"LP: {person.LINKPOINT}";
        nameText.text = person.name;

        for (var i = star.transform.parent.childCount - 1; i >= 0; i--) {
            star.transform.parent.GetChild(i).GetComponent<Image>().color = i >= person.LINKPOINT ? lockColor : unlockColor;
        }

        cardImage.sprite = person.cardImageLoad();

        int AMOUNT = 12;
        cardName.text = "";
        while(AMOUNT-- != 0)
        {
            cardName.text += person.CARD.ToUpper() + "\n\n";
        }
        
        PERSON_IMAGE.sprite = person.image();
        dayText.text =  $"{((int)(DateTime.Now - person.lastSeen).TotalDays).ToString(CultureInfo.InvariantCulture)} DAYS";
    }
}
