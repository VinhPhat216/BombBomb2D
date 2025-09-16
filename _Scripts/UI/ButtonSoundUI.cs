using UnityEngine;
using UnityEngine.UI;

public class UIButtonSound : MonoBehaviour
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(PlayClickSound);
    }

    public void PlayClickSound()
    {
        AudioManager.Instance.PlaySFX(SFXType.ButtonClick);
    }
}
