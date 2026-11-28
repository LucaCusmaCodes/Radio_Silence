
using UnityEngine;

public class CharacterAngryTrigger : MonoBehaviour
{
    [Header("Character Reference")]
    public InteractableHighlight highlightScript;

    [Header("Input")]
    public KeyCode returnKey = KeyCode.E;

    [Header("Visual Target")]
    public Renderer playerRenderer;
    public Material angryMaterial;
    public bool useColorSwapInstead = false;
    public Color angryColor = Color.red;

    private bool highlightWasEnabledLastFrame;
    private bool triggeredAngryState = false;
    private Material enforcedAngryMat;

    private void Awake()
    {
        if (highlightScript == null)
            highlightScript = GetComponent<InteractableHighlight>();

        if (playerRenderer == null)
            playerRenderer = GetComponentInChildren<Renderer>();

        if (highlightScript != null)
            highlightWasEnabledLastFrame = highlightScript.enabled;
    }

    private void LateUpdate()
    {
        if (highlightScript == null)
            return;

        // Detect E even if another script disabled the highlight
        // earlier in this frame.
        if (!triggeredAngryState)
        {
            bool highlightEnabledNow = highlightScript.enabled;
            bool pressedE = Input.GetKeyDown(returnKey);

            if (highlightWasEnabledLastFrame &&
                !highlightEnabledNow &&
                pressedE)
            {
                triggeredAngryState = true;
            }

            highlightWasEnabledLastFrame = highlightEnabledNow;
        }

        // Apply and maintain the angry appearance.
        if (!triggeredAngryState || playerRenderer == null)
            return;

        if (!useColorSwapInstead && angryMaterial != null)
        {
            if (enforcedAngryMat == null ||
                playerRenderer.sharedMaterial != enforcedAngryMat)
            {
                playerRenderer.material = angryMaterial;
                enforcedAngryMat = playerRenderer.sharedMaterial;
            }
        }
        else
        {
            Material mat = playerRenderer.material;

            if (mat.HasProperty("_Color"))
                mat.color = angryColor;

            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", angryColor);
        }
    }
}