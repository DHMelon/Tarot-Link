using System;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class scheduleMenu : MonoBehaviour
{
    [SerializeField] private GameObject suggestion1;
    [SerializeField] private GameObject suggestion2;

    private void Start()
    {
        int s = 9;
        int posPlus = 100;
        while (s-- != 0) {
            var __x = Instantiate(suggestion1.transform.GetChild(0).GetChild(0), suggestion1.transform.GetChild(0));
            __x.transform.localPosition += new Vector3(posPlus, 0, 0);
            posPlus += 100;
        }
        
        s = 9;
        posPlus = 100;
        while (s-- != 0) {
            var __x = Instantiate(suggestion2.transform.GetChild(0).GetChild(0), suggestion2.transform.GetChild(0));
            __x.transform.localPosition += new Vector3(posPlus, 0, 0);
            posPlus += 100;
        }
    }

    private void OnEnable() // Ideal schedule
    {
        if (person.everyoneYouKnow.Count < 2) return;
        
        var dict_ =  timeManager._instance.getSortedWeights().Take(2)
            .ToDictionary(x => x.Key, x => x.Value);

        var SUG = new[] { suggestion1, suggestion2 };
        for (int _INDEX = 0; _INDEX < dict_.Count; _INDEX++)
        {
            var PERSON = dict_.Keys.ToList()[_INDEX];

            SUG[_INDEX].transform.GetChild(1)
                .GetComponent<TextMeshProUGUI>().text = string.Concat(Enumerable.Repeat(PERSON.name, 10)); // name vis 1
            SUG[_INDEX].transform.GetChild(2)
                .GetComponent<TextMeshProUGUI>().text = string.Concat(Enumerable.Repeat(PERSON.name, 10)); // name vis 2
            
            SUG[_INDEX].transform.GetChild(3)
                    .GetComponent<TextMeshProUGUI>().text = $"LP: {PERSON.LINKPOINT}"; // rank text
            SUG[_INDEX].transform.GetChild(4)
                    .GetComponent<TextMeshProUGUI>().text = $"{((int)(DateTime.Now - PERSON.lastSeen).TotalDays).ToString(CultureInfo.InvariantCulture)} DAYS"; // day text
            
            for (var i = SUG[_INDEX].transform.GetChild(0).transform.parent.childCount - 1; i >= 0; i--) {
                SUG[_INDEX].transform.GetChild(0).GetChild(i).GetComponent<Image>().color = i >= 
                    PERSON.LINKPOINT ? FindObjectOfType<personFullMenu>().lockColor : FindObjectOfType<personFullMenu>().unlockColor;
            }
        }
    }
}
