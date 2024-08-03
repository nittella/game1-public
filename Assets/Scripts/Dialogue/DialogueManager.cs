using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
// uning Ink.Runtime;
using UnityEngine.EventSystems;
using Ink.Runtime;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;

    [Header("Params")]
    [SerializeField] private float typingSpeed = 0.04f;

    [Header("Load Globals JSON")]
    [SerializeField] private TextAsset loadGlobalsJSON;

    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject continueIcon;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI realNameText;
    [SerializeField] private TextMeshProUGUI fantasyNameText;
    [SerializeField] private Animator portraitAnimator;
    private Animator layoutAnimator;

    [Header("Choices UI")]
    [SerializeField] private GameObject[] choices;
    private TextMeshProUGUI[] choicesText;
    private int selectedChoice = 0;

    [Header("Choice and Continue Buttons")]
    public Sprite highlightedSprite;
    public Color highlightedColor;
    private Sprite normalSprite;
    private Color normalColor;



    // [Header("Audio")]
    // [SerializeField] private DialogueAudioInfoSO defaultAudioInfo;
    // [SerializeField] private DialogueAudioInfoSO[] audioInfos;
    [SerializeField] private bool makePredictable;
    // private DialogueAudioInfoSO currentAudioInfo;
    // private Dictionary<string, DialogueAudioInfoSO> audioInfoDictionary;
    private AudioSource audioSource;

    private Story currentStory;
    public bool dialogueIsPlaying { get; private set; }

    private bool canContinueToNextLine = false;

    private Coroutine displayLineCoroutine;

    private static DialogueManager instance;

    private const string RNAME_TAG = "rname";
    private const string FNAME_TAG = "fname";
    private const string PORTRAIT_TAG = "portrait";
    private const string LAYOUT_TAG = "layout";
    private const string AUDIO_TAG = "audio";

    private DialogueVariables dialogueVariables;
    private InkExternalFunctions inkExternalFunctions;

    private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Dialogue Manager in the scene");
        }
        instance = this;

        dialogueVariables = new DialogueVariables(loadGlobalsJSON);
        inkExternalFunctions = new InkExternalFunctions();

        audioSource = this.gameObject.AddComponent<AudioSource>();
        // currentAudioInfo = defaultAudioInfo;
    }

    public static DialogueManager GetInstance() 
    {
        return instance;
    }

    private void Start() 
    {
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);

        // get the layout animator
        layoutAnimator = dialoguePanel.GetComponent<Animator>();

        // get all of the choices text 
        choicesText = new TextMeshProUGUI[choices.Length];
        int index = 0;
        foreach (GameObject choice in choices) 
        {
            choicesText[index] = choice.GetComponentInChildren<TextMeshProUGUI>();
            index++;
        }

        InitializeAudioInfoDictionary();
        SaveButtonConditions();
    }

    private void SaveButtonConditions()
    {
        // normalSprite = new Sprite("default");
        normalSprite = continueIcon.GetComponent<Image>().sprite;
        normalColor = continueIcon.GetComponent<Button>().colors.normalColor;
    }

    private void InitializeAudioInfoDictionary() 
    {
        // audioInfoDictionary = new Dictionary<string, DialogueAudioInfoSO>();
        // audioInfoDictionary.Add(defaultAudioInfo.id, defaultAudioInfo);
        // foreach (DialogueAudioInfoSO audioInfo in audioInfos) 
        // {
        //     audioInfoDictionary.Add(audioInfo.id, audioInfo);
        // }
    }

    private void SetCurrentAudioInfo(string id) 
    {
        // DialogueAudioInfoSO audioInfo = null;
        // audioInfoDictionary.TryGetValue(id, out audioInfo);
        // if (audioInfo != null) 
        // {
        //     this.currentAudioInfo = audioInfo;
        // }
        // else 
        // {
        //     Debug.LogWarning("Failed to find audio info for id: " + id);
        // }
    }

    private void Update() 
    {
        // return right away if dialogue isn't playing
        if (!dialogueIsPlaying) 
        {
            return;
        }

        // handle continuing to the next line in the dialogue when submit is pressed
        // NOTE: The 'currentStory.currentChoiecs.Count == 0' part was to fix a bug after the Youtube video was made
        if (canContinueToNextLine)
        {
            if (InputManager.GetInstance().GetSubmitPressed())
            {
                Debug.Log("DM: Submit");
                Continue();
            }
            else if (InputManager.GetInstance().GetUpPressed())
            {
                Debug.Log("DM: Up");
                SelectPreviousChoice();
            }
            else if (InputManager.GetInstance().GetDownPressed())
            {
                Debug.Log("DM: Down");
                SelectNextChoice();
            }
        }
    }

    public void Continue()
    {
        if (canContinueToNextLine)
        {
            if (currentStory.currentChoices.Count == 0)
            {
                ContinueStory();
            }
            else
            {
                MakeSelectedChoice();
            }
        }

    }

    public void EnterDialogueMode(TextAsset inkJSON, Animator emoteAnimator) 
    {
        MenuManager.GetInstance().canBeShown = false;
        PlayerInfo.GetInstance().HideItemsAndAbilities();
        playerController.stopMovement = true;
        currentStory = new Story(inkJSON.text);
        dialogueIsPlaying = true;
        dialoguePanel.SetActive(true);

        dialogueVariables.StartListening(currentStory);
        inkExternalFunctions.Bind(currentStory, emoteAnimator);

        // reset portrait, layout, and speaker
        realNameText.text = "???";
        fantasyNameText.text = "???";
        portraitAnimator.Play("default");
        layoutAnimator.Play("right");

        ContinueStory();
    }

    private IEnumerator ExitDialogueMode() 
    {

        yield return new WaitForSeconds(0.2f);

        MenuManager.GetInstance().canBeShown = true;
        PlayerInfo.GetInstance().DisplayAbilitiesPanel();
        PlayerInfo.GetInstance().DisplayItemsPanel();

        dialogueVariables.StopListening(currentStory);
        inkExternalFunctions.Unbind(currentStory);

        playerController.stopMovement = false;
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
        dialogueText.text = "";

        // go back to default audio
        // SetCurrentAudioInfo(defaultAudioInfo.id);
    }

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
                StartCoroutine(ExitDialogueMode());
            }
            // otherwise, handle the normal case for continuing the story
            else 
            {
                // handle tags
                HandleTags(currentStory.currentTags);
                displayLineCoroutine = StartCoroutine(DisplayLine(nextLine));
            }
        }
        else 
        {
            StartCoroutine(ExitDialogueMode());
        }
    }

    private IEnumerator DisplayLine(string line) 
    {
        // set the text to the full line, but set the visible characters to 0
        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;
        // hide items while text is typing
        continueIcon.SetActive(false);
        HideChoices();

        canContinueToNextLine = false;

        bool isAddingRichTextTag = false;

        // display each letter one at a time
        foreach (char letter in line.ToCharArray())
        {
            // if the submit button is pressed, finish up displaying the line right away
            if (InputManager.GetInstance().GetSubmitPressed()) 
            {
                dialogueText.maxVisibleCharacters = line.Length;
                break;
            }

            // check for rich text tag, if found, add it without waiting
            if (letter == '<' || isAddingRichTextTag) 
            {
                isAddingRichTextTag = true;
                if (letter == '>')
                {
                    isAddingRichTextTag = false;
                }
            }
            // if not rich text, add the next letter and wait a small time
            else 
            {
                PlayDialogueSound(dialogueText.maxVisibleCharacters, dialogueText.text[dialogueText.maxVisibleCharacters]);
                dialogueText.maxVisibleCharacters++;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        // actions to take after the entire line has finished displaying
        continueIcon.SetActive(true);
        DisplayChoices();

        canContinueToNextLine = true;
    }

    private void PlayDialogueSound(int currentDisplayedCharacterCount, char currentCharacter)
    {
        // set variables for the below based on our config
        // AudioClip[] dialogueTypingSoundClips = currentAudioInfo.dialogueTypingSoundClips;
        // int frequencyLevel = currentAudioInfo.frequencyLevel;
        // float minPitch = currentAudioInfo.minPitch;
        // float maxPitch = currentAudioInfo.maxPitch;
        // bool stopAudioSource = currentAudioInfo.stopAudioSource;

        // // play the sound based on the config
        // if (currentDisplayedCharacterCount % frequencyLevel == 0)
        // {
        //     if (stopAudioSource) 
        //     {
        //         audioSource.Stop();
        //     }
        //     AudioClip soundClip = null;
        //     // create predictable audio from hashing
        //     if (makePredictable) 
        //     {
        //         int hashCode = currentCharacter.GetHashCode();
        //         // sound clip
        //         int predictableIndex = hashCode % dialogueTypingSoundClips.Length;
        //         soundClip = dialogueTypingSoundClips[predictableIndex];
        //         // pitch
        //         int minPitchInt = (int) (minPitch * 100);
        //         int maxPitchInt = (int) (maxPitch * 100);
        //         int pitchRangeInt = maxPitchInt - minPitchInt;
        //         // cannot divide by 0, so if there is no range then skip the selection
        //         if (pitchRangeInt != 0) 
        //         {
        //             int predictablePitchInt = (hashCode % pitchRangeInt) + minPitchInt;
        //             float predictablePitch = predictablePitchInt / 100f;
        //             audioSource.pitch = predictablePitch;
        //         }
        //         else 
        //         {
        //             audioSource.pitch = minPitch;
        //         }
        //     }
        //     // otherwise, randomize the audio
        //     else 
        //     {
        //         // sound clip
        //         int randomIndex = Random.Range(0, dialogueTypingSoundClips.Length);
        //         soundClip = dialogueTypingSoundClips[randomIndex];
        //         // pitch
        //         audioSource.pitch = Random.Range(minPitch, maxPitch);
        //     }
            
        //     // play sound
        //     audioSource.PlayOneShot(soundClip);
        // }
    }

    private void HideChoices() 
    {
        foreach (GameObject choiceButton in choices) 
        {
            choiceButton.SetActive(false);
        }
    }

    private void HandleTags(List<string> currentTags)
    {
        // loop through each tag and handle it accordingly
        foreach (string tag in currentTags) 
        {
            // parse the tag
            string[] splitTag = tag.Split(':');
            if (splitTag.Length != 2) 
            {
                Debug.LogError("Tag could not be appropriately parsed: " + tag);
            }
            string tagKey = splitTag[0].Trim();
            string tagValue = splitTag[1].Trim();
            
            // handle the tag
            switch (tagKey) 
            {
                case FNAME_TAG:
                    fantasyNameText.text = tagValue;
                    break;
                case RNAME_TAG:
                    realNameText.text = tagValue;
                    break;
                case PORTRAIT_TAG:
                    portraitAnimator.Play(tagValue);
                    break;
                case LAYOUT_TAG:
                    layoutAnimator.Play(tagValue);
                    break;
                case AUDIO_TAG: 
                    SetCurrentAudioInfo(tagValue);
                    break;
                default:
                    Debug.LogWarning("Tag came in but is not currently being handled: " + tag);
                    break;
            }
        }
    }

    private void DisplayChoices() 
    {
        List<Choice> currentChoices = currentStory.currentChoices;

        // defensive check to make sure our UI can support the number of choices coming in
        if (currentChoices.Count > choices.Length)
        {
            Debug.LogError("More choices were given than the UI can support. Number of choices given: " 
                + currentChoices.Count);
        }

        int index = 0;
        // enable and initialize the choices up to the amount of choices for this line of dialogue
        foreach(Choice choice in currentChoices) 
        {
            continueIcon.gameObject.SetActive(false);
            choices[index].gameObject.SetActive(true);
            choicesText[index].text = choice.text;
            index++;
        }
        // go through the remaining choices the UI supports and make sure they're hidden
        for (int i = index; i < choices.Length; i++) 
        {
            choices[i].gameObject.SetActive(false);
            
        }

        // StartCoroutine(SelectFirstChoice());
        UpdateDisplayChoices();
    }

    private void SelectFirstChoice() 
    {
        HighlightChoice(0);
    }

    private void SelectChoice(int choiceIndex) 
    {
        // Event System requires we clear it first, then wait
        // for at least one frame before we set the current selected object.
        Debug.Log("SelectChoice");
        HighlightChoice(choiceIndex);
    }

    private void SelectContinue() 
    {

        HighlightContinue();
    }

    public void MakeChoice(int choiceIndex)
    {
        Debug.Log("MakeChoice");
        if (canContinueToNextLine) 
        {
            Debug.Log("MakeChoice -> canContinueToNextLine");
            currentStory.ChooseChoiceIndex(choiceIndex);
            // NOTE: The below two lines were added to fix a bug after the Youtube video was made
            InputManager.GetInstance().RegisterSubmitPressed(); // this is specific to my InputManager script
            ContinueStory();
        }
    }

    public void MakeSelectedChoice()
    {
        MakeChoice(selectedChoice);
    }

    public void SetSelectedChoice(int choiceIndex)
    {
        if (choiceIndex >=0 && choiceIndex < choices.Length)
        {
            selectedChoice = choiceIndex;
        }
    }

    public Ink.Runtime.Object GetVariableState(string variableName) 
    {
        Ink.Runtime.Object variableValue = null;
        dialogueVariables.variables.TryGetValue(variableName, out variableValue);
        if (variableValue == null) 
        {
            Debug.LogWarning("Ink Variable was found to be null: " + variableName);
        }
        return variableValue;
    }

    // This method will get called anytime the application exits.
    // Depending on your game, you may want to save variable state in other places.
    public void OnApplicationQuit() 
    {
        dialogueVariables.SaveVariables();
    }

    public void UpdateDisplayChoices()
    {
        Debug.Log("UpdateDisplayChoices");
        if (HasActiveChoices())
        {
            SelectChoice(selectedChoice);
        }
        else
        {
            SelectContinue();
        }
        
    }

    private List<GameObject> GetActiveChoices()
    {
        List<GameObject> activeChoices = new List<GameObject>();
        foreach(GameObject choice in choices)
        {
            if (choice.gameObject.activeSelf)
            {
                activeChoices.Add(choice);
            }
        }
        return activeChoices;
    }

    private bool HasActiveChoices()
    {
        bool hasActiveChoices = false;
        foreach(GameObject choice in choices)
        {
            if (choice.gameObject.activeSelf)
            {
                hasActiveChoices = true;
            }
        }
        return hasActiveChoices;
    }

    private ColorBlock ChangeButtonColor(GameObject button, Color color)
    {
        ColorBlock colorBlock = new ColorBlock();
        colorBlock = button.GetComponent<Button>().colors;
        colorBlock.normalColor = color;
        return colorBlock;
    }

    private void RemoveAllHighlights()
    {
        Debug.Log("RemoveAllHighlights");
        foreach (GameObject chioceButton in choices)
        {
            chioceButton.GetComponent<Image>().sprite = normalSprite;
            chioceButton.GetComponent<Button>().colors = ChangeButtonColor(chioceButton, normalColor);

        }
        continueIcon.GetComponent<Image>().sprite = normalSprite;
        continueIcon.GetComponent<Button>().colors = ChangeButtonColor(continueIcon, normalColor);
    }

    public void HighlightChoice(int choiceButtonIndex)
    {

        RemoveAllHighlights();
        Image image = choices[choiceButtonIndex].GetComponent<Image>();
        image.sprite = highlightedSprite;
        choices[choiceButtonIndex].GetComponent<Button>().colors = ChangeButtonColor(
            choices[choiceButtonIndex], 
            highlightedColor
            );
            
    }

    public void HighlightContinue()
    {
        RemoveAllHighlights();
        continueIcon.GetComponent<Image>().sprite = highlightedSprite;
        continueIcon.GetComponent<Button>().colors = ChangeButtonColor(continueIcon, highlightedColor);
    }

    public void SelectNextChoice()
    {
        if (dialogueIsPlaying && canContinueToNextLine)
        {
            Debug.Log("SelectNextChoice");
            selectedChoice = Mathf.Clamp(selectedChoice + 1, 0, Mathf.Max(currentStory.currentChoices.Count - 1, 0));
            UpdateDisplayChoices();
        }

    }

    public void SelectPreviousChoice()
    {
        Debug.Log("SelectPreviousChoice");
        selectedChoice = Mathf.Clamp(selectedChoice - 1, 0, Mathf.Max(currentStory.currentChoices.Count - 1, 0));
        UpdateDisplayChoices();
    }
}

