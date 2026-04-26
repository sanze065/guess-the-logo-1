using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class LogoGame : MonoBehaviour
{
    [Header("UI")]
    public Text imePodjetjaText;
    public Button[] gumbiLogo;
    public Text scoreText;
    [Header("Sprites")]
    // If you assign your sprites here in the Inspector they will be used directly.
    // Leave empty to load sprites from Resources/Logos instead.
    public Sprite[] inspectorSprites;

    private List<Sprite> allSprites = new List<Sprite>();
    private Sprite currentCorrectSprite;
    private string currentCorrectName;
    private int score = 0;
    private List<int> questionOrder = new List<int>();
    private int questionOrderIndex = 0;

    void Start()
    {
        // Load all sprites from Resources/Logos
        LoadSprites();

        if (allSprites.Count == 0)
        {
            Debug.LogError("No sprites found! Create Resources/Logos folder and add sprite files there.");
            return;
        }

        // Register button listeners ONCE
        if (gumbiLogo != null)
        {
            for (int i = 0; i < gumbiLogo.Length; i++)
            {
                int btnIndex = i;
                if (gumbiLogo[i] != null)
                {
                    gumbiLogo[i].onClick.AddListener(() => OnButtonClick(btnIndex));
                }
            }
        }

        // Show first question
        PrepareQuestionOrder();
        ShowNewQuestion();
    }

    private void PrepareQuestionOrder()
    {
        questionOrder.Clear();
        for (int i = 0; i < allSprites.Count; i++) questionOrder.Add(i);
        // shuffle order
        for (int i = 0; i < questionOrder.Count; i++)
        {
            int r = Random.Range(i, questionOrder.Count);
            int tmp = questionOrder[i];
            questionOrder[i] = questionOrder[r];
            questionOrder[r] = tmp;
        }
        questionOrderIndex = 0;
    }

    void LoadSprites()
    {
        allSprites.Clear();
        // Prefer sprites assigned in the Inspector
        if (inspectorSprites != null && inspectorSprites.Length > 0)
        {
            foreach (var s in inspectorSprites)
            {
                if (s != null && !allSprites.Contains(s)) allSprites.Add(s);
            }
            Debug.Log("Loaded " + allSprites.Count + " sprites from Inspector assignment");
            return;
        }

        // Try to load from Resources/Logos
        Sprite[] loaded = Resources.LoadAll<Sprite>("Logos");

        if (loaded.Length > 0)
        {
            allSprites.AddRange(loaded);
            Debug.Log("Loaded " + loaded.Length + " sprites from Resources/Logos");
            return;
        }

        // Fallback: try to load from Resources root
        loaded = Resources.LoadAll<Sprite>("");
        if (loaded.Length > 0)
        {
            allSprites.AddRange(loaded);
            Debug.Log("Loaded " + loaded.Length + " sprites from Resources root");
            return;
        }

        Debug.LogError("No sprites found: assign sprites to `inspectorSprites` or put them in Resources/Logos.");
    }

    void ShowNewQuestion()
    {
        if (allSprites.Count == 0) return;

        // Pick the next correct sprite from the randomized questionOrder (no repeats until exhausted)
        if (questionOrder.Count == 0) PrepareQuestionOrder();
        int idx = questionOrder[questionOrderIndex];
        questionOrderIndex = (questionOrderIndex + 1) % questionOrder.Count;
        currentCorrectSprite = allSprites[idx];
        currentCorrectName = currentCorrectSprite.name;

        // Show question
        if (imePodjetjaText != null)
        {
            imePodjetjaText.text = "Guess the logo: " + currentCorrectName;
        }

        // Shuffle 3 random sprites (including correct one) and assign to buttons
        List<Sprite> options = new List<Sprite> { currentCorrectSprite };
        
        // Add 2 more random sprites (avoid duplicates)
        int attempts = 0;
        while (options.Count < Mathf.Min(3, allSprites.Count) && attempts < 20)
        {
            attempts++;
            Sprite candidate = allSprites[Random.Range(0, allSprites.Count)];
            if (!options.Contains(candidate))
                options.Add(candidate);
        }

        // Shuffle
        for (int i = 0; i < options.Count; i++)
        {
            int r = Random.Range(i, options.Count);
            var tmp = options[i];
            options[i] = options[r];
            options[r] = tmp;
        }

        // Assign to buttons
        for (int i = 0; i < gumbiLogo.Length; i++)
        {
            if (gumbiLogo[i] == null) continue;
            
            Image img = gumbiLogo[i].GetComponent<Image>();
            if (img == null) continue;

            if (i < options.Count)
            {
                img.sprite = options[i];
                img.enabled = true;
                gumbiLogo[i].interactable = true;
            }
            else
            {
                img.sprite = null;
                img.enabled = false;
                gumbiLogo[i].interactable = false;
            }
        }

        UpdateScoreDisplay();
    }

    void OnButtonClick(int buttonIndex)
    {
        if (buttonIndex < 0 || buttonIndex >= gumbiLogo.Length) return;
        if (gumbiLogo[buttonIndex] == null) return;

        Image img = gumbiLogo[buttonIndex].GetComponent<Image>();
        if (img == null || img.sprite == null) return;

        Sprite clickedSprite = img.sprite;
        string clickedName = clickedSprite.name;

        // Check if clicked sprite matches the correct sprite
        bool isCorrect = (clickedSprite == currentCorrectSprite);

        if (isCorrect)
        {
            score++;
            Debug.Log("✅ Correct! You clicked: " + clickedName);
        }
        else
        {
            score = Mathf.Max(0, score - 1);
            Debug.Log("❌ Wrong! You clicked: " + clickedName + ", but the answer was: " + currentCorrectName);
        }

        // Move to next question after a short delay
        Invoke("ShowNewQuestion", 0.5f);
    }

    void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}

