using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Tooltip : MonoBehaviour
{
    public bool IsActive = true;

    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;

    public Camera cam;
    private Vector3 min, max;
    private RectTransform rect;
    public float offset = 10f;

    private static Tooltip instance;

    private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Tooltip in the scene");
        }
        instance = this;
    }

    public static Tooltip GetInstance()
    {
        return instance;
    }


    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main;
        rect = GetComponent<RectTransform>();
        min = new Vector3(0, 0, 0);
        max = new Vector3(cam.pixelWidth, cam.pixelHeight, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (IsActive)
        {
            //get the tooltip position with offset
            Vector3 position = new Vector3(Input.mousePosition.x + rect.rect.width / 2, Input.mousePosition.y - (rect.rect.height / 2 + offset), 0f);
            //clamp it to the screen size so it doesn't go outside
            transform.position = new Vector3(Mathf.Clamp(position.x, min.x + rect.rect.width/2, max.x - rect.rect.width/2), Mathf.Clamp(position.y, min.y + rect.rect.height / 2, max.y - rect.rect.height / 2), transform.position.z);
        }
        else 
        {
            transform.position = new Vector3(-10000.0f, -10000.0f, 0.0f);
        }

    }
    public void Display(string titleText, string descriptionText)
    {
        title.text = titleText;
        description.text = descriptionText;
        IsActive = true;
        gameObject.SetActive(true);
    }

}
