using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private TMP_Text _localizedText;
    private void Start() => _localizedText = GetComponent<TMP_Text>();


    [SerializeField] private string _id;
    public string ID => _id;


    //private void OnEnable()
    //{
    //    Localization.LanguageChanged += Refresh;
    //    Refresh(); // сработает и для объектов, которые были выключены при смене языка
    //}

    //private void OnDisable() => Localization.LanguageChanged -= Refresh;


    private void Update()
    {
        if (string.IsNullOrEmpty(_id)) return;
        if (_localizedText != null) _localizedText.text = Localization.Get(_id);
    }
}