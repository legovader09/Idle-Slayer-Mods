using IdleSlayerMods.Common.Constants;
using IdleSlayerMods.Common.Data;
using Il2CppTMPro;
using UnityEngine;

namespace IdleSlayerMods.Common;

/// <inheritdoc />
public class TitleChanger : MonoBehaviour
{
    private bool _initialized;

    private void Awake()
    {
        if (!Plugin.Settings.ShowModVersionOnTitleScreen.Value)
        {
            Destroy(this);
        }
    }

    private void LateUpdate()
    {
        if (_initialized) return;

        var canvasGo = GameObject.Find(PathConstants.TitleVersionPath);
        if (!canvasGo) return;

        _initialized = true;

        var modVersionGo = Instantiate(canvasGo, canvasGo.transform.parent, true);
        modVersionGo.name = "ModVersion";

        var rectTransform = modVersionGo.GetComponent<RectTransform>();
        var textMesh = modVersionGo.GetComponent<TextMeshProUGUI>();
        textMesh.text = $"Mods Core v{MyPluginInfo.PLUGIN_VERSION}";
        textMesh.enableWordWrapping = false;
        textMesh.autoSizeTextContainer = true;
        textMesh.enableAutoSizing = true;
        textMesh.fontSizeMin = 8;
        textMesh.fontSizeMax = 14;

        // On the Mac this text has a 50 unit margin, which pushes the label off the left edge and over the game
        // version. The game's WidescreenResizeUI resets the anchors, so only the position can be changed.
        var x = Application.platform == RuntimePlatform.OSXPlayer ? -920 : -1132;
        rectTransform.anchoredPosition = new(x, 8);
        rectTransform.sizeDelta = new(500, 50);
    }
}