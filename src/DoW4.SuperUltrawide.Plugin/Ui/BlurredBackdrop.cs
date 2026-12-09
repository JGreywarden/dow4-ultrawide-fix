using DoW4.SuperUltrawide.Core;
using UnityEngine;
using UnityEngine.UI;
using Size = DoW4.SuperUltrawide.Core.Size;

namespace DoW4.SuperUltrawide.Plugin.Ui;

/// <summary>
/// Copia difuminada y atenuada de una ilustración, puesta detrás de ella y agrandada hasta cubrir la
/// pantalla, para que los lados no queden en negro cuando la ilustración se muestra entera.
/// </summary>
internal sealed class BlurredBackdrop
{
    private const string Name = "SuperUltrawideBackdrop";
    private const AspectRatioFitter.AspectMode Covering = AspectRatioFitter.AspectMode.EnvelopeParent;
    private const int NoDepthBuffer = 0;

    // el fondo se atenúa para que la ilustración nítida destaque sobre él
    private const float Brightness = 0.5f;

    private readonly Image _source;
    private readonly AspectRatioFitter _sourceFitter;
    private readonly RawImage _target;
    private readonly AspectRatioFitter _targetFitter;
    private Sprite? _shown;
    private RenderTexture? _blurred;

    public BlurredBackdrop(Image source, AspectRatioFitter sourceFitter)
    {
        _source = source;
        _sourceFitter = sourceFitter;
        _target = CreateBehind(source.transform);
        _target.raycastTarget = false;
        _target.color = new Color(Brightness, Brightness, Brightness);
        _targetFitter = _target.gameObject.AddComponent<AspectRatioFitter>();
        _targetFitter.aspectMode = Covering;
    }

    /// <summary>Sigue a la ilustración: se rehace cuando el juego la cambia y se esconde si no se quiere.</summary>
    public void Refresh(bool wanted)
    {
        var sprite = wanted && _source.isActiveAndEnabled ? _source.sprite : null;
        if (PointerOf(sprite) == PointerOf(_shown))
        {
            return;
        }

        // se conserva la referencia para que su dirección, que hace de clave, no se reutilice
        _shown = sprite;
        Show(sprite == null || sprite.packed ? null : sprite.texture);
    }

    /// <summary>Devuelve la textura difuminada, que no se destruye con la ventana.</summary>
    public void Release()
    {
        if (_blurred is not null)
        {
            RenderTexture.ReleaseTemporary(_blurred);
        }

        _blurred = null;
    }

    // nace desactivado y solo se activa con una textura lista, para que un fallo no deje nada a la vista
    private static RawImage CreateBehind(Transform image)
    {
        var backdrop = new GameObject(Name) { layer = image.gameObject.layer };
        backdrop.SetActive(false);
        var rect = backdrop.AddComponent<RectTransform>();
        rect.SetParent(image.parent, false);
        rect.SetSiblingIndex(image.GetSiblingIndex());
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return backdrop.AddComponent<RawImage>();
    }

    private void Show(Texture? texture)
    {
        _target.gameObject.SetActive(false);
        Release();
        _blurred = texture == null ? null : Blurred(texture);
        if (_blurred is null)
        {
            return;
        }

        _target.texture = _blurred;
        _targetFitter.aspectRatio = _sourceFitter.aspectRatio;
        _target.gameObject.SetActive(true);
    }

    private static RenderTexture? Blurred(Texture source)
    {
        var active = RenderTexture.active;
        RenderTexture? result = null;
        foreach (var size in BlurPyramid.Sizes(new Size(source.width, source.height)))
        {
            var next = RenderTexture.GetTemporary((int)size.Width, (int)size.Height, NoDepthBuffer, RenderTextureFormat.ARGB32);
            Graphics.Blit(result is null ? source : result, next);
            if (result is not null)
            {
                RenderTexture.ReleaseTemporary(result);
            }

            result = next;
        }

        RenderTexture.active = active;
        return result;
    }

    private static IntPtr PointerOf(Sprite? sprite)
    {
        return sprite == null ? IntPtr.Zero : sprite.Pointer;
    }
}
