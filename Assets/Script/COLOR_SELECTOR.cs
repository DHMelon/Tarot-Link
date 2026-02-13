using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Input = UnityEngine.Input;

public class COLOR_SETTINGS
{
    public Color PARTICLE_COLOR = Color.white;
    public List<Color> SAVED_COLORS = new List<Color>();
}

public class COLOR_SELECTOR : MonoBehaviour
{
    public class Ref<T> where T : struct {
        public T Value {get; set;}
    }
    
    [SerializeField] private List<Color> baseColor = new List<Color>();
    [SerializeField] private List<string> nameOfColors = new List<string>();
    
    private List<Color> DEFAULT_COLORS = new List<Color>();
    
    [SerializeField] private GameObject settingItemForColor;
    
    [SerializeField] private GameObject colorWheelObject;
    [SerializeField] private Image referenceColor;
    [SerializeField] private GameObject cursor;

    private Color currentlyEditing;
    private List<GameObject> CREATED = new List<GameObject>();
    
    private melonSave _melonSave;
    public COLOR_SETTINGS Data;
    
    private void Start()
    {
        DEFAULT_COLORS = new List<Color>(baseColor);
        
        int _cursor = 1;
        foreach (Color color in baseColor) {
            var createdSettingItem = Instantiate(settingItemForColor, transform);
            createdSettingItem.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -200 * _cursor, 0);
            createdSettingItem.transform.SetSiblingIndex(0);
            
            createdSettingItem.transform.GetChild(1).GetComponent<Image>().color = color;
            createdSettingItem.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"{nameOfColors[_cursor - 1]}";

            createdSettingItem.GetComponentInChildren<Button>().onClick.AddListener(() => {
                CanvasGroup canvasGroups = GameObject.Find("COLOR_SELECTION").GetComponent<CanvasGroup>();
                canvasGroups.blocksRaycasts = true; canvasGroups.interactable = true;

                currentlyEditing = color;
                StartCoroutine(_enumerator());
                return;

                IEnumerator _enumerator() {
                    while (canvasGroups.alpha < 1) {
                        canvasGroups.alpha += Time.deltaTime * 8;
                        yield return new WaitForEndOfFrame();
                    }
                }
            });
            
            _cursor++;
            CREATED.Add(createdSettingItem.gameObject);
        }
        
        _melonSave ??= new melonSave();
        _melonSave.updateSaveName("colors.options");
        _melonSave.setObject(new COLOR_SETTINGS());

        try {
            if (File.Exists(_melonSave.getPath())) {
                var loaded = (COLOR_SETTINGS)_melonSave.LOAD();
                for (int _index = 0; _index < DEFAULT_COLORS.Count; _index++) {
                    currentlyEditing = baseColor[_index];
            
                    referenceColor.GetComponent<Image>().color = loaded.SAVED_COLORS[_index];
                    CREATED[_index].GetComponentInChildren<Image>().color = loaded.SAVED_COLORS[_index];
            
                    applyChanges();
                }
            }
        }
        catch (Exception e) {
            Debug.Log("Something is wrong with the save file for colors : " + e);
        }
    }

    public void RESET_COLORS()
    {
        for (int _index = 0; _index < DEFAULT_COLORS.Count; _index++) {
            currentlyEditing = baseColor[_index];
            
            referenceColor.GetComponent<Image>().color = DEFAULT_COLORS[_index];
            CREATED[_index].GetComponentInChildren<Image>().color = DEFAULT_COLORS[_index];
            
            applyChanges();
        }
        referenceColor.GetComponent<Image>().color = Color.white;
    }

    private bool checkEQUAL(Color a, Color b) {
        return (Mathf.Abs(a.r - b.r) < 0.01f 
                && Mathf.Abs(a.g - b.g) < 0.01f 
                && Mathf.Abs(a.b - b.b) < 0.01f);
    }

    public void applyChanges()
    {
        var ALL_IMAGES = FindObjectsOfType<Image>(true);
        var ALL_TEXT = FindObjectsOfType<TextMeshProUGUI>(true);
        
        foreach (var image in ALL_IMAGES) {
            if (checkEQUAL(image.color, currentlyEditing)) {
                image.color = referenceColor.GetComponent<Image>().color;
            }
        }

        foreach (var text in ALL_TEXT) {
            if (checkEQUAL(text.color, currentlyEditing)) {
                text.color = referenceColor.GetComponent<Image>().color;
            }
        }

        var _x = FindObjectOfType<ParticleSystem>(true).main;
        if (checkEQUAL(_x.startColor.color, currentlyEditing)) {
            _x.startColor = referenceColor.GetComponent<Image>().color;
        }
        
        var _XREF = FindObjectOfType<personFullMenu>(true);
        if (checkEQUAL(_XREF.lockColor, currentlyEditing)) {
            _XREF.lockColor = referenceColor.GetComponent<Image>().color;
        }
        
        if (checkEQUAL(_XREF.unlockColor, currentlyEditing)) {
            _XREF.unlockColor = referenceColor.GetComponent<Image>().color;
        }
        
        baseColor[baseColor.IndexOf(currentlyEditing)] = referenceColor.GetComponent<Image>().color;
        
        CanvasGroup canvasGroups = GameObject.Find("COLOR_SELECTION").GetComponent<CanvasGroup>();
        canvasGroups.blocksRaycasts = false; canvasGroups.interactable = false;
        StartCoroutine(_enumerator());
        
        Data = new COLOR_SETTINGS {
            SAVED_COLORS = new List<Color>(baseColor)
        };

        _melonSave.setObject(Data);
        _melonSave.SAVE();

        IEnumerator _enumerator() {
            while (canvasGroups.alpha > 0) {
                canvasGroups.alpha -= Time.deltaTime * 8;
                yield return new WaitForEndOfFrame();
            }
        }
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Image image = colorWheelObject.GetComponent<Image>();
            if (image != null && image.sprite != null)
            {
                RectTransform rectTransform = image.rectTransform;

                Vector2 localMousePosition;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        rectTransform,
                        Input.mousePosition,
                        Camera.main,
                        out localMousePosition))
                {
                    if (rectTransform.rect.Contains(localMousePosition))
                    {
                        float u = (localMousePosition.x / rectTransform.rect.width) + 0.5f;
                        float v = (localMousePosition.y / rectTransform.rect.height) + 0.5f;

                        Rect spriteRect = image.sprite.rect;

                        int textureX = Mathf.RoundToInt(spriteRect.x + u * spriteRect.width);
                        int textureY = Mathf.RoundToInt(spriteRect.y + v * spriteRect.height);

                        textureX = Mathf.Clamp(textureX, 0, image.sprite.texture.width - 1);
                        textureY = Mathf.Clamp(textureY, 0, image.sprite.texture.height - 1);

                        Texture2D texture = image.sprite.texture;
                        Color color = texture.GetPixel(textureX, textureY);

                        cursor.GetComponent<RectTransform>().anchoredPosition = localMousePosition;
                        referenceColor.color = color;
                    }
                }
            }
        }
    }
}
