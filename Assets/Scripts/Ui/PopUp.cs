using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI popUpText;

    [Header("Animation")]
    [SerializeField, Tooltip("Duração da animação de abertura, em segundos")]
    private float showDuration = 0.28f;

    [SerializeField, Tooltip("Intensidade do overshoot.")]
    private float overshoot = 1.7f;

    [SerializeField, Tooltip("Também faz fade-in do CanvasGroup se existir ou será criad")]
    private bool fadeIn = true;

    [SerializeField] private Button closeButton;
    private RectTransform _rect;
    private CanvasGroup _canvasGroup;
    private Coroutine _animRoutine;

    private void Awake()
    {
        _rect = transform as RectTransform;
        if (fadeIn)
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
            {
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    private void OnEnable()
    {

        if (_animRoutine != null)
        {
            StopCoroutine(_animRoutine);
        }
        _animRoutine = StartCoroutine(PlayShowAnimation());
    }

    public void ShowPopUp(string message)
    {
        popUpText.text = message;
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }
        else
        {

            if (_animRoutine != null) StopCoroutine(_animRoutine);
            _animRoutine = StartCoroutine(PlayShowAnimation());
        }
    }
    public void ShowPopUpLeaveMatch(string message)
    {
        popUpText.text = message;
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }
        else
        {

            if (_animRoutine != null) StopCoroutine(_animRoutine);
            _animRoutine = StartCoroutine(PlayShowAnimation());
        }
        closeButton.onClick.AddListener(LeaveMatch);
    }
    public void LeaveMatch()
    {
        SceneController.instance.OfflineChangeScene("Lobby");
    }
    private IEnumerator PlayShowAnimation()
    {
        if (_rect == null) _rect = transform as RectTransform;

        // Estado inicial
        _rect.localScale = Vector3.zero;
        if (fadeIn && _canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
        }

        float t = 0f;
        float d = Mathf.Max(0.01f, showDuration);


        while (t < d)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / d);
            float s = EaseOutBack(n, overshoot);
            _rect.localScale = new Vector3(s, s, 1f);
            if (fadeIn && _canvasGroup != null)
            {
                _canvasGroup.alpha = n;
            }
            yield return null;
        }


        _rect.localScale = Vector3.one;
        if (fadeIn && _canvasGroup != null)
        {
            _canvasGroup.alpha = 1f;
        }
        _animRoutine = null;
    }


    private static float EaseOutBack(float t, float overshoot = 1.70158f)
    {

        t -= 1f;
        return (t * t * ((overshoot + 1f) * t + overshoot) + 1f);
    }
}
