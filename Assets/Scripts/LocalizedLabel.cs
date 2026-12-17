using TMPro;
using UnityEngine;

// Put on a TMP text: it shows Loc.T(key) and updates when the language changes.
public class LocalizedLabel : MonoBehaviour
{
    public string key;
    public TMP_Text text;

    void OnEnable()
    {
        Loc.Changed += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        Loc.Changed -= Refresh;
    }

    public void Refresh()
    {
        if (text == null) text = GetComponent<TMP_Text>();
        if (text != null && !string.IsNullOrEmpty(key)) text.text = Loc.T(key);
    }
}
