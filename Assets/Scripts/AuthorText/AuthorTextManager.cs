using System;
using System.Collections;
using System.Collections.Generic;
using Ink.Runtime;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class AuthorTextManager : MonoBehaviour
{
    [Header("Params")]
    [SerializeField] private float typingSpeed = 0.04f;
    [SerializeField] private float vanishingSpeed = 0.2f;


    [Header("Dialogue UI")]
    [SerializeField] private GameObject authorPanel;
    [SerializeField] private TextMeshProUGUI authorText;
    private Animator layoutAnimator;


    // private Color basePanelColor;
    private float vanishingTimeElapsed = 0;
    private Story currentStory;
    public bool textIsPlaying { get; private set; }

    private bool canContinueToNextLine = false;

    private Coroutine displayLineCoroutine;

    private static AuthorTextManager instance;

    private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one AuthorTextManager in the scene");
        }
        instance = this;
    }

    public static AuthorTextManager GetInstance() 
    {
        return instance;
    }
    // Start is called before the first frame update
    void Start()
    {
        textIsPlaying = false;
        authorPanel.SetActive(false);

        // get the layout animator
        layoutAnimator = authorPanel.GetComponent<Animator>();
        // basePanelColor = authorPanel.GetComponent<Image>().color;
    }

    // Update is called once per frame
    private void Update() 
    {
        // return right away if dialogue isn't playing
        if (!textIsPlaying) 
        {
            return;
        }

        // handle continuing to the next line in the dialogue when submit is pressed
        // NOTE: The 'currentStory.currentChoiecs.Count == 0' part was to fix a bug after the Youtube video was made
        if (canContinueToNextLine)
        {
            ContinueStory();
        }
    }

    public void EnterPlayMode(TextAsset JSON) 
    {
        // foreach (string elem in JSON.text.ToString().Split("<br>"))
        // {
        //     Story story = new(elem);
        //     Debug.Log(elem);
        //     stories.Add(story);
        // }
        currentStory = new Story(JSON.text);
        textIsPlaying = true;
        authorPanel.SetActive(true);
        ContinueStory();
    }

    private IEnumerator ExitPlayMode() 
    {
        // yield return new WaitForSeconds(0.2f);

        if (vanishingTimeElapsed < vanishingSpeed)
        {
            vanishingTimeElapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(
                1.0f, 0.0f, vanishingTimeElapsed / vanishingSpeed);
            authorPanel.GetComponent<CanvasGroup>().alpha = alpha;
            yield return null;
        }
        else {
            vanishingTimeElapsed = 0;
            textIsPlaying = false;
            authorPanel.SetActive(false);
            authorText.text = "";
            authorPanel.GetComponent<CanvasGroup>().alpha = 1;
        }

        // yield return new WaitForSeconds(0.2f);
        // go back to default audio
        // SetCurrentAudioInfo(defaultAudioInfo.id);
    }

    
    // private IEnumerator StartVanishing() 
    // {

    // }

    private void ContinueStory() 
    {
        if (currentStory.canContinue) 
        {
            // set text for the current dialogue line
            if (displayLineCoroutine != null) 
            {
                StopCoroutine(displayLineCoroutine);
            }
            string nextLine = currentStory.Continue();

            // handle case where the last line is an external function
            if (nextLine.Equals("") && !currentStory.canContinue)
            {
                StartCoroutine(ExitPlayMode());
            }
            // otherwise, handle the normal case for continuing the story
            else 
            {
                // handle tags
                displayLineCoroutine = StartCoroutine(DisplayLine(nextLine));
            }
        }
        else 
        {
            StartCoroutine(ExitPlayMode());
        }
    }

    private IEnumerator DisplayLine(string lines) 
    {
        foreach (string line in lines.Split("<br>"))
        {
        // set the text to the full line, but set the visible characters to 0
            authorText.text = line;
            authorText.maxVisibleCharacters = 0;

            canContinueToNextLine = false;

            bool isAddingRichTextTag = false;
            string richTextTag = "";

            // display each letter one at a time
            foreach (char letter in line.ToCharArray())
            {
                    if (letter == '<' || isAddingRichTextTag) 
                    {
                        isAddingRichTextTag = true;
                        richTextTag += letter.ToString();
                        
                        if (letter == '>')
                        {
                            isAddingRichTextTag = false;
                        }
                    }
                    // if not rich text, add the next letter and wait a small time
                    else 
                    {
                        authorText.maxVisibleCharacters++;
                        yield return new WaitForSeconds(typingSpeed);
                    }
                }
                 yield return new WaitForSeconds(1.0f);
                canContinueToNextLine = true;
        }
    }



}
