using DoW4.SuperUltrawide.Core;
using UnityEngine;

namespace DoW4.SuperUltrawide.Plugin.Ui;

/// <summary>
/// Pieza de una ventana que se lleva al área centrada, con el tramo de la pantalla al que el juego
/// la ancló: de él sale su sitio dentro del área, sea cual sea la resolución.
/// </summary>
internal readonly record struct CenteredPart(RectTransform Rect, Extent Original);
