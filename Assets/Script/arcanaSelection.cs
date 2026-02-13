using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class arcanaSelection : MonoBehaviour
{
    [SerializeField] private List<string> names = new();
    [SerializeField] private List<string> desc = new();
    
    [SerializeField] private float posReset = 300f;
    
    [SerializeField] private GameObject ITEM_PREFAB;
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private float speed = 8f;
    [SerializeField] private TextMeshProUGUI text_Arcana;

    public void CHANGE_STATUS(bool status)
    {
        StartCoroutine(_en());
        return;
        IEnumerator _en()
        {
            canvasGroup.interactable = status; canvasGroup.blocksRaycasts = status;
            
            if(status)
            {
                while (canvasGroup.alpha < 1)
                {
                    canvasGroup.alpha += Time.deltaTime * speed;
                    yield return new WaitForEndOfFrame();
                }
            }
            else
            {
                while (canvasGroup.alpha > 0)
                {
                    canvasGroup.alpha -= Time.deltaTime * speed;
                    yield return new WaitForEndOfFrame();
                }
            }
            
            Debug.Log($"STATUS CHANGED: {status}");
        }
    }

    public void ARCANA_SET(string nameOfCard) {
        text_Arcana.text = nameOfCard;
        CHANGE_STATUS(false);
    }

    private void Start()
    {
        GetComponent<RectTransform>().sizeDelta = new Vector2(0, (1 + names.Count) * posReset);

        for (int x = 0; x < names.Count; x++)
        {
            var currentCreated = Instantiate(ITEM_PREFAB, transform);
            currentCreated.transform.GetChild(0).GetComponent<Image>().sprite = Resources.Load<Sprite>($"{names[x].ToUpper()}");
            currentCreated.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = names[x];
            currentCreated.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = desc[x];
            
            currentCreated.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, (-(x) * posReset) - 200f, 0);

            var x1 = x;
            currentCreated.GetComponentInChildren<Button>().onClick.AddListener(() => {
                ARCANA_SET(names[x1]);
            });
        }
    }
}
