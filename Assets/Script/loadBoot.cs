using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class loadBoot : MonoBehaviour
{
    private static readonly int Property = Animator.StringToHash("in");
    [SerializeField] private Animator transitionObject;
    
    [SerializeField] private bool AMES_MODE = false;
    [SerializeField] private TextAsset _textAsset;
    [SerializeField] private TextAsset _textAsset2;
    
    [SerializeField] private TextMeshProUGUI _textMesh;
    [SerializeField] private TextMeshProUGUI _textMesh2;

    private void Start()
    {
        Application.targetFrameRate = 120;
        StartCoroutine(_enumerator());
        IEnumerator _enumerator()
        {
            yield return new WaitForSecondsRealtime(2f);
            if (AMES_MODE && !File.Exists(Application.persistentDataPath + "/launchedOnce.flag"))
            {
                _textMesh.text = "";
                _textMesh2.text = "";
                while (_textMesh.text != _textAsset.text) {
                    _textMesh.text += _textAsset.text[_textMesh.text.Length];
                    
                    if(_textAsset.text[_textMesh.text.Length - 1] != '\n') yield return new WaitForFixedUpdate();
                    else yield return new WaitForSeconds(1.25f);
                }
                
                yield return new WaitForSeconds(4f);
                
                while (_textMesh2.text != _textAsset2.text) {
                    _textMesh2.text += _textAsset2.text[_textMesh2.text.Length];
                    
                    if(_textAsset2.text[_textMesh2.text.Length - 1] != '\n') yield return new WaitForFixedUpdate();
                    else yield return new WaitForSeconds(1.25f);
                }
                
                File.Create(Application.persistentDataPath + "/launchedOnce.flag");
            }
            
            yield return new WaitForSeconds(1.5f);
            transitionObject.SetTrigger(Property);
            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    } 
}
