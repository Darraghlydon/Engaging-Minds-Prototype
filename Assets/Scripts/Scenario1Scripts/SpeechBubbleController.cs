using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class SpeechBubbleController : MonoBehaviour
{

    private TMP_Text _text;
    private Transform _cameraTransform;
    void Awake()
    {
        var brain = FindFirstObjectByType<CinemachineBrain>();
        if (brain != null)
            _cameraTransform = brain.GetComponent<Camera>().transform;
        
        var materialRenderer = GetComponent<Renderer>();
        _text = GetComponentInChildren<TMP_Text>();
        int colourToSet= Random.Range(0, 4);
        switch (colourToSet)
        {
            case 0:
            {
                materialRenderer.material.SetColor("_Color", Color.red);
                _text.text = "You're going to be late!";
                break;
            }
            case 1:
            {
                materialRenderer.material.SetColor("_Color", Color.blue);
                _text.text = "No one likes your idea";
                break;
            }
            case 2:
            {
                materialRenderer.material.SetColor("_Color", Color.darkMagenta);
                _text.text = "You've missed the point";
                break;
            }
            case 3:
            {
                materialRenderer.material.SetColor("_Color", Color.black);
                _text.text = "You're getting it wrong";
                break;
            }
        }
        
        
        
        
    }

    void LateUpdate()
    {
        if (_cameraTransform == null) return;

        // Face the camera's POSITION (not its rotation)
        transform.LookAt(_cameraTransform.position, Vector3.up);
    }

}
