using UnityEngine;
using UnityEngine.UI;

namespace DoW4.SuperUltrawide.Plugin.Ui;

/// <summary>
/// Raíz de una ventana del juego: un canvas a pantalla completa bajo WindowContainer que nace vacío
/// y, mientras la ventana está cargada, tiene un único hijo con toda su interfaz.
/// </summary>
internal sealed class GameWindow
{
    private const string ContainerName = "WindowContainer";
    private const int SingleChild = 1;
    private const AspectRatioFitter.AspectMode WholeImage = AspectRatioFitter.AspectMode.FitInParent;

    // se conserva el componente para que su dirección, que hace de clave, no se reutilice mientras viva
    private readonly CanvasScaler _scaler;
    private readonly Transform _root;
    private Transform? _content;
    private RectMask2D? _clip;
    private AspectRatioFitter? _imageFitter;
    private AspectRatioFitter.AspectMode _croppedImage;

    public GameWindow(CanvasScaler scaler)
    {
        _scaler = scaler;
        _root = scaler.transform;
    }

    public bool IsAlive => _scaler != null;

    /// <summary>El juego renombra la raíz con el id de la ventana al cargarla.</summary>
    public string Id => _root.name;

    public bool IsInContainer => _root.parent != null && _root.parent.name == ContainerName;

    /// <summary>Indica si el contenido se ha cargado en la última llamada a <see cref="Refresh"/>.</summary>
    public bool IsNew { get; private set; }

    /// <summary>Piezas del contenido que se mantienen en el área centrada; ninguna si la ventana no se toca.</summary>
    public IReadOnlyList<CenteredPart> Centered { get; set; } = Array.Empty<CenteredPart>();

    /// <summary>Indica si el contenido entero vive en el área centrada y debe recortarse a ella.</summary>
    public bool IsWhole { get; set; }

    public RectTransform? Content => _content?.TryCast<RectTransform>();

    /// <summary>Busca el contenido si no lo hay o si el juego lo ha destruido. Devuelve si lo tiene.</summary>
    public bool Refresh()
    {
        IsNew = false;
        // la primera comprobación evita una llamada al juego por fotograma en las ventanas vacías
        if (_content is not null && _content != null)
        {
            return true;
        }

        _clip = null;
        _imageFitter = null;
        _content = _root.childCount == SingleChild ? _root.GetChild(0) : null;
        IsNew = _content is not null;
        return IsNew;
    }

    public RectTransform? Find(string path)
    {
        return _content?.Find(path)?.TryCast<RectTransform>();
    }

    /// <summary>
    /// Recorta el contenido a su propio rectángulo, para que lo que el juego esconde deslizándolo
    /// fuera de la pantalla no quede a la vista en los márgenes.
    /// </summary>
    public void SetClipping(bool enabled)
    {
        // el recorte se añade la primera vez que hace falta; si la ventana ya trae uno, es del juego
        if (_clip is null && enabled && _content is not null)
        {
            _clip = _content.gameObject.AddComponent<RectMask2D>();
        }

        if (_clip is not null && _clip != null)
        {
            _clip.enabled = enabled;
        }
    }

    /// <summary>
    /// Localiza la imagen que el juego agranda hasta cubrir la pantalla y recuerda con qué modo lo
    /// hace. Devuelve si la imagen existe y tiene el ajuste de aspecto del que depende.
    /// </summary>
    public bool TrackImage(string path)
    {
        var image = Find(path);
        _imageFitter = image == null ? null : image.GetComponent<AspectRatioFitter>();
        if (_imageFitter == null)
        {
            return false;
        }

        _croppedImage = _imageFitter.aspectMode;
        return true;
    }

    /// <summary>Muestra la imagen entera, con barras a los lados, o la deja como la trae el juego.</summary>
    public void SetImageWhole(bool whole)
    {
        if (_imageFitter is not null && _imageFitter != null)
        {
            _imageFitter.aspectMode = whole ? WholeImage : _croppedImage;
        }
    }
}
