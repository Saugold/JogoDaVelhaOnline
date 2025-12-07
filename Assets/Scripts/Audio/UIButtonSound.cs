using UnityEngine;
using UnityEngine.UI;

public class UIButtonSound : MonoBehaviour
{
    [SerializeField] private bool defaultClickSound = true;
    [SerializeField] private AudioClip audioClip;
    private void Awake()
    {
        if (defaultClickSound)
        {
            Button btn = GetComponent<Button>();
            btn.onClick.AddListener(() => AudioManager.Instance.ClickButton());
        }
        else
        {
            Button btn = GetComponent<Button>();
            btn.onClick.AddListener(() => AudioManager.Instance.PlaySFX(audioClip));
        }
    }
}

