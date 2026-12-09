using DoW4.SuperUltrawide.Core;
using UnityEngine;
using UnityEngine.UI;

namespace DoW4.SuperUltrawide.Plugin.Ui;

/// <summary>
/// Copia del fondo de una pieza centrada, puesta detrás de ella y alargada hasta el borde de la
/// pantalla al que el juego la había anclado. Sin ella, el degradado que oscurece el texto acaba de
/// golpe en el borde del área y deja un corte a la vista.
/// </summary>
internal sealed class ExtendedBackground
{
    private const string Name = "SuperUltrawideBackground";
    private const float AnchorTolerance = 0.0001f;

    private readonly CenteredPart _part;
    private readonly RectTransform _rect;

    public ExtendedBackground(Image source, CenteredPart part)
    {
        _part = part;
        _rect = CreateBehind(part.Rect);
        var copy = _rect.gameObject.AddComponent<Image>();
        copy.sprite = source.sprite;
        copy.type = source.type;
        copy.color = source.color;
        copy.material = source.material;
        copy.raycastTarget = false;
        // el original se apaga: acaba donde la pieza y es el que deja el corte
        source.enabled = false;
    }

    /// <summary>Sigue a la pieza: se esconde con ella y se recoloca si cambia el área centrada.</summary>
    public void Refresh()
    {
        var part = _part.Rect;
        var visible = part.gameObject.activeInHierarchy;
        if (_rect.gameObject.activeSelf != visible)
        {
            _rect.gameObject.SetActive(visible);
        }

        var extent = new Extent(part.anchorMin.x, part.anchorMax.x).ReachingEdgesOf(_part.Original);
        if (!IsAt(extent))
        {
            _rect.anchorMin = new Vector2(extent.Start, _rect.anchorMin.y);
            _rect.anchorMax = new Vector2(extent.End, _rect.anchorMax.y);
        }
    }

    // ocupa el mismo rectángulo que la pieza; al alargar después sus anclas, crece hacia el borde
    private static RectTransform CreateBehind(RectTransform part)
    {
        var copy = new GameObject(Name) { layer = part.gameObject.layer };
        var rect = copy.AddComponent<RectTransform>();
        rect.SetParent(part.parent, false);
        rect.SetSiblingIndex(part.GetSiblingIndex());
        rect.pivot = part.pivot;
        rect.anchorMin = part.anchorMin;
        rect.anchorMax = part.anchorMax;
        rect.anchoredPosition = part.anchoredPosition;
        rect.sizeDelta = part.sizeDelta;
        return rect;
    }

    private bool IsAt(Extent extent)
    {
        return Math.Abs(_rect.anchorMin.x - extent.Start) < AnchorTolerance
            && Math.Abs(_rect.anchorMax.x - extent.End) < AnchorTolerance;
    }
}
