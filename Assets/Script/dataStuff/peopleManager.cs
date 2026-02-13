using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// Generic Person Class
/// </summary>
public class person {
    public static List<person> everyoneYouKnow = new();
    
    public string name;
    public int LINK_LEVEL;
    public int LINKPOINT;
    
    public DateTime lastSeen;
    public string saveableDate;
    
    public Sprite personImage;
    public byte[] saveableImage; 
    
    public string CARD = "Magician";

    public int hangoutAmount = 0; // for recc.

    public void IMG_DATA_PROCESSOR(Texture2D textureImage) {
        Texture2D resizedTexture = ResizeTexture(textureImage, (int)(textureImage.width * 0.75f), (int)(textureImage.height * 0.75f));
        saveableImage = resizedTexture.EncodeToJPG();
        saveableDate = lastSeen.ToString(CultureInfo.InvariantCulture);
    }

    private Texture2D ResizeTexture(Texture2D source, int newWidth, int newHeight) {
        RenderTexture rt = RenderTexture.GetTemporary(newWidth, newHeight);
        RenderTexture.active = rt;
    
        Graphics.Blit(source, rt);

        Texture2D result = new Texture2D(newWidth, newHeight);
        result.ReadPixels(new Rect(0, 0, newWidth, newHeight), 0, 0);
        result.Apply();

        RenderTexture.active = null;
        RenderTexture.ReleaseTemporary(rt);

        return result;
    }

    public void writeImageFromByteLoader() {
        var tex = new Texture2D(1,1);
        tex.LoadImage(saveableImage);
        var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(tex.width/2, tex.height/2));
        personImage = sprite;
        
        lastSeen = DateTime.Parse(saveableDate);
        
        if(LINKPOINT == 0) LINKPOINT = 1;
    }

    public Sprite image() {
        return personImage;
    }

    public person(string name) {
        this.name = name;
        lastSeen = DateTime.Now;
        LINK_LEVEL = 1;
        LINKPOINT = 1;
    }

    public Sprite cardImageLoad() {
        return Resources.Load<Sprite>($"{CARD.ToLower()}");
    }
    
    Texture2D duplicateTexture(Texture2D source)
    {
        RenderTexture renderTex = RenderTexture.GetTemporary(
            source.width,
            source.height,
            0,
            RenderTextureFormat.Default,
            RenderTextureReadWrite.Linear);

        Graphics.Blit(source, renderTex);
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = renderTex;
        Texture2D readableText = new Texture2D(source.width, source.height);
        readableText.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
        readableText.Apply();
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(renderTex);
        return readableText;
    }
}


public class peopleManager : MonoBehaviour
{
    [SerializeField] private GameObject listPrefab;
    [SerializeField] private GameObject LIST_HOLD;

    [SerializeField] private bool debugMode;
    [SerializeField] private int posReset = 400;
    [SerializeField] private List<GameObject> createdList = new();
    
    /// <summary>
    /// Creates the list for all known people
    /// </summary>
    private void OnEnable()
    {
        foreach (var _DESTROY in createdList) {
            Destroy(_DESTROY);
        } createdList.Clear();
        
        int yPosition = -200;
        foreach (var _current in person.everyoneYouKnow) {
            var created = Instantiate(listPrefab, LIST_HOLD.transform);

            var button = created.GetComponent<Button>();
            button.onClick.AddListener(() => {
                FindObjectOfType<personFullMenu>().LOAD_PERSON(_current);
                FindObjectOfType<menuTransition>().CHANGE_MENU(FindObjectOfType<personFullMenu>().gameObject);
            });
            
            created.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, yPosition, 0);
            created.GetComponentInChildren<TextMeshProUGUI>().text = _current.name;
            
            int s = 9;
            int posPlus = 40;
            while (s-- != 0) {
                var __x = Instantiate(created.transform.GetChild(0).GetChild(0), created.transform.GetChild(0).GetChild(0).transform.parent);
                __x.transform.localPosition += new Vector3(posPlus, 0, 0);
                posPlus += 40;
            }
            for (var i = created.transform.GetChild(0).childCount - 1; i >= 0; i--) {
                created.transform.GetChild(0).GetChild(i).GetComponent<Image>().color = i >= _current.LINKPOINT ? FindObjectOfType<personFullMenu>().lockColor : FindObjectOfType<personFullMenu>().unlockColor;
            }
            
            createdList.Add(created);
            yPosition -= posReset;
        }


        LIST_HOLD.GetComponent<RectTransform>().sizeDelta = new Vector2(0, -yPosition + posReset);
    }
}
