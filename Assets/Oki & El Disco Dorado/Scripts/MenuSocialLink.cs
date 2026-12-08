using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// (Rev-2026-12-07 #OKI-SOCIAL1) One social icon on the main menu (Canvas ▸ Social Links, bottom right, above the
/// version label): a left mouse click opens <see cref="url"/> in the browser.
/// Mouse only, on purpose: it is not a Selectable, so it never takes the menu's keyboard / gamepad selection and the
/// buttons' navigation is unchanged.
/// Authored in the scene (Image + this component); code only reacts to the pointer: on hover it shows
/// <see cref="hoverColor"/> and <see cref="hoverScale"/>, on exit it puts back the colour and scale the scene has.
/// Shown or hidden by Settings ▸ Social Icons (MenuSocialLinksVisibility on the parent).
/// </summary>
[RequireComponent(typeof(Image))]
public class MenuSocialLink : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Tooltip("Page opened on click (full https:// address).")]
    public string url = "";

    [Tooltip("Image colour while the mouse is over the icon. The colour outside hover is the Image's own colour in the scene.")]
    public Color hoverColor = Color.white;

    [Tooltip("Scale while the mouse is over the icon (1 = no change).")]
    [Min(0.1f)] public float hoverScale = 1.1f;

    [Tooltip("Sound played when the mouse enters the icon. The scene uses the menu buttons' own 'Audio On Hover'. Empty = silent.")]
    public AudioSource hoverSound;

    [Tooltip("Sound played on click. The scene uses the menu buttons' own 'Audio On Click'. Empty = silent.")]
    public AudioSource clickSound;

    private Image _image;
    private Color _restColor;
    private Vector3 _restScale;
    private bool _hovered;

    private void Awake()
    {
        _image = GetComponent<Image>();
        _restColor = _image.color;
        _restScale = transform.localScale;
    }

    private void OnDisable()
    {
        if (_hovered) SetHover(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetHover(true);
        if (hoverSound != null) hoverSound.Play();
    }

    public void OnPointerExit(PointerEventData eventData) => SetHover(false);

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (string.IsNullOrWhiteSpace(url))
        {
            Debug.LogWarning("[MenuSocialLink] '" + name + "' has no URL: fill Url on the component.", this);
            return;
        }
        if (clickSound != null) clickSound.Play();
        Application.OpenURL(url.Trim());
    }

    private void SetHover(bool on)
    {
        _hovered = on;
        if (_image == null) return;
        _image.color = on ? hoverColor : _restColor;
        transform.localScale = on ? _restScale * hoverScale : _restScale;
    }
}
