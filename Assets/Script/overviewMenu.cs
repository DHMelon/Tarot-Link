using System;
using System.Globalization;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class overviewMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dayCounterText;
    [SerializeField] private TextMeshProUGUI cardText;
    [SerializeField] private Image cardVisual;

    [SerializeField] private GameObject NO_ONE_SET;
    [SerializeField] private GameObject STAR;
    
    [SerializeField] private TextMeshProUGUI STATISTICS_TEXT;
    
    private person quickRec;
    private string favoriteCard;
    
    private melonSave _melonSave;
    public person Data;

    private void Awake()
    {
        int s = 9; int posPlus = 68;
        while (s-- != 0) {
            var __x = Instantiate(STAR, STAR.transform.parent);
            __x.transform.localPosition += new Vector3(posPlus, 0, 0);
            posPlus += 68;
        }
        
        GameObject.Find("FILL").GetComponent<Animator>().SetTrigger("out");
    }

    private void OnEnable()
    {
        var data = new person("");
        _melonSave ??= new melonSave();
        Data = data;
        _melonSave.setObject(Data);
        
        
        if (Directory.Exists(Application.persistentDataPath))
        {
            person.everyoneYouKnow.Clear();
            
            string worldsFolder = Application.persistentDataPath;

            DirectoryInfo d = new DirectoryInfo(worldsFolder);
            foreach (var file in d.GetFiles("*.data")) {
                _melonSave.updateSaveName($"{file}");
                data = (person)_melonSave.LOAD();
                data.writeImageFromByteLoader();
                
                person.everyoneYouKnow.Add(data);
            }
        }
        else
        {
            File.Create(Application.persistentDataPath);
            return;
        }

        try
        {
            quickRec = timeManager._instance.bestToOption();
            favoriteCard = timeManager._instance.favoriteCard();
            SET_QUICK_RECCOMEND();

            NO_ONE_SET.SetActive(false);
        }
        catch (Exception e)
        {
            NO_ONE_SET.SetActive(true);
        }
        
        funFactVariation();

        var ___CV = GameObject.Find("BEST_OPTIONS").GetComponent<CanvasGroup>();
        if (person.everyoneYouKnow.Count >= 2) { ___CV.interactable = true; ___CV.blocksRaycasts = true; ___CV.alpha = 1.0f; }
        else { ___CV.interactable = false; ___CV.blocksRaycasts = false; ___CV.alpha = 0.22f; }
    }

    private void funFactVariation()
    {
        switch(Random.Range(0, 2))
        {
            case 0:
                STATISTICS_TEXT.text = $"Favorite Card: {favoriteCard}";
                break;
            case 1:
                STATISTICS_TEXT.text = $"Added contacts: {person.everyoneYouKnow.Count}";
                break;
        }
    }

    private void SET_QUICK_RECCOMEND()
    {
        nameText.text = quickRec.name;
        dayCounterText.text =  ((int)(DateTime.Now - quickRec.lastSeen).TotalDays).ToString(CultureInfo.InvariantCulture) + " DAYS";
        cardText.text = quickRec.CARD;

        try {
            cardVisual.sprite = quickRec.cardImageLoad();
        }
        catch (Exception) {
            Debug.Log("skipping image loading for card");
        }
        
        for (var i = STAR.transform.parent.childCount - 1; i >= 0; i--) {
            STAR.transform.parent.GetChild(i).GetComponent<Image>().color = i >= quickRec.LINKPOINT ? FindObjectOfType<personFullMenu>().lockColor : FindObjectOfType<personFullMenu>().unlockColor;
        }
    }
}
