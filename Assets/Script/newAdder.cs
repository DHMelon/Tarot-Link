using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class newAdder : MonoBehaviour
{
    [SerializeField] private GameObject slider;
    [SerializeField] private Image image;
    
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI arcanaText;
    
    private melonSave _melonSave;
    public person Data;

    private Texture2D imageKeep;

    public void SAVE()
    {
        StartCoroutine(_enumerator());
        IEnumerator _enumerator()
        {
            if (nameText.text.Length <= 0 || arcanaText.text.Length <= 0 || image.sprite == null) {
                Debug.Log("You need to set all properties properly.");
                yield break;
            }
            
            yield return new WaitForSeconds(0.2f);

            var data = new person(nameText.text)
            {
                LINK_LEVEL = (int)slider.GetComponent<Slider>().value,
                CARD = arcanaText.text,
                personImage = image.sprite,
                LINKPOINT = 1,
            };

            _melonSave ??= new melonSave();
            Data = data;
            _melonSave.updateSaveName($"{nameText.text}.data");
            _melonSave.setObject(Data);
            _melonSave.BEFORE_SAVE_RUN = () => { data.IMG_DATA_PROCESSOR(imageKeep); };

            _melonSave.SAVE();
        }
    }

    private void OnEnable()
    {
        image.enabled = false;
    }

    public void UPDATE_TEXT(TextMeshProUGUI text)
    {
        int sliderValue = (int)slider.GetComponent<Slider>().value;
        Dictionary<int, string> desc = new Dictionary<int, string>()
        {
            {1, "They exist."},
            {2, "Want to see them again sometime."},
            {3, "Up for a chat every now and then."},
            {4, "Would be nice to see them around."},
            {5, "Want to see them somewhat regularly."},
            {6, "Really like seeing them regularly"},
            {7, "Want to see them when you can."},
            {8, "Will text them whenever you are free."},
            {9, "You would go out of your way to hangout with them"},
            {10, "Top priority."}
        };
        
        text.text = $"FREQ: {sliderValue} - {desc[sliderValue]}";
    }

    public void askImage()
    {
        LoadImageAsync();
    }

    private async void LoadImageAsync()
    {
        var IMAGE = await FindObjectOfType<photoProcessor>().PickImage(-1);
        if (IMAGE != null)
        {
            image.sprite = Sprite.Create(IMAGE, new Rect(0, 0, IMAGE.width, IMAGE.height), new Vector2(0.5f, 0.5f));
            image.enabled = true;
            imageKeep = IMAGE;
        }
    }
    
}
