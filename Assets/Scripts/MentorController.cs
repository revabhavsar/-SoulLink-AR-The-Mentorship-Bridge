using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using TMPro;

#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class MentorController : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI responseText;
    public RectTransform scrollContent;

    [Header("Animation & Audio")]
    public Animator mentorAnim;
    public AudioSource voiceSource;

    [Header("Gemini 2.5 Config")]
    [SerializeField] private string apiKey = "YOUR_API_KEY";
    private string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=";

    // ✅ TTS Variables
    private AndroidJavaObject tts;
    private bool ttsReady = false;

    void Start()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
        }

        InitializeTTS();
#endif

        if (voiceSource != null) voiceSource.Play();

        if (responseText != null)
            responseText.text = "Ready. Tap the Mic to speak with Gemini...";
    }

    // ✅ Initialize Android Text To Speech
    void InitializeTTS()
    {
#if UNITY_ANDROID && !UNITY_EDITOR

        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

        tts = new AndroidJavaObject(
            "android.speech.tts.TextToSpeech",
            activity,
            new TTSListener(this)
        );

#endif
    }

    // --- GEMINI & VOICE RECOGNITION ---
    public void StartMentorship(string voiceInput)
    {
        StopAllCoroutines();
        StartCoroutine(GetGeminiResponse(voiceInput));
    }

    IEnumerator GetGeminiResponse(string userInput)
    {
        mentorAnim.SetBool("isThinking", true);
        mentorAnim.SetBool("isTalking", false);
        mentorAnim.SetBool("isSad", false);

        if (responseText != null)
            responseText.text = "Consulting Gemini 2.5...";
string jsonData =
"{\"contents\":[{\"parts\":[{\"text\":\"You are a friendly AI mentor inside an AR mentorship app. "
+ "Your main job is to answer the user's question accurately and clearly. "
+ "You help students learn programming, technology, and prepare for interviews. "
+ "After answering the question, add a short encouraging line to motivate women to grow in technology and believe in themselves. "
+ "Do not change the topic of the question. Always answer the user's question first.\n\n"
+ "User Question:\n" + userInput +
"\n\nAnswer:\"}]}]," +
"\"generationConfig\":{"
+ "\"temperature\":0.6,"
+ "\"topP\":0.9,"
+ "\"topK\":40,"
+ "\"maxOutputTokens\":512"
+ "}}";

        using (UnityWebRequest request = new UnityWebRequest(url + apiKey, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            mentorAnim.SetBool("isThinking", false);

            if (request.result == UnityWebRequest.Result.Success)
            {
                mentorAnim.SetBool("isTalking", true);

                var responseData = JsonUtility.FromJson<GeminiResponse>(request.downloadHandler.text);
                string answer = responseData.candidates[0].content.parts[0].text;

                if (responseText != null)
                    responseText.text = answer;

                // ✅ Mentor speaks response
                Speak(answer);

                Canvas.ForceUpdateCanvases();

                if (scrollContent != null)
                    scrollContent.anchoredPosition = new Vector2(scrollContent.anchoredPosition.x, 0);
            }
            else
            {
                mentorAnim.SetBool("isSad", true);

                if (responseText != null)
                    responseText.text = "I'm busy right now. Try again soon!";
            }
        }
    }

    // ✅ Speak Function
    public void Speak(string text)
    {
        string cleanText = text.Replace("*", "").Replace("#", "");

#if UNITY_ANDROID && !UNITY_EDITOR

        if (tts != null && ttsReady)
        {
            tts.Call<int>(
                "speak",
                cleanText,
                0,
                null,
                "mentorSpeech"
            );
        }

#endif

        Debug.Log("Mentor speaking: " + cleanText);
    }

    // --- SOS EMERGENCY LOGIC ---
    public void TriggerEmergencyAction()
    {
        string phoneNumber = "7385855252";
        string message = "EMERGENCY! This is a SoulLink AR alert.\nI need help at my current location.";

#if UNITY_ANDROID && !UNITY_EDITOR

        string encodedMessage = UnityWebRequest.EscapeURL(message);
        string uri = "sms:" + phoneNumber + "?body=" + encodedMessage;

        Application.OpenURL(uri);

#else
        Debug.Log("SOS Triggered -> " + phoneNumber + " : " + message);
#endif

        if (mentorAnim != null)
        {
            mentorAnim.SetBool("isSad", true);
        }
    }

    // --- JSON RESPONSE CLASSES ---
    [System.Serializable]
    public class GeminiResponse { public Candidate[] candidates; }

    [System.Serializable]
    public class Candidate { public Content content; }

    [System.Serializable]
    public class Content { public Part[] parts; }

    [System.Serializable]
    public class Part { public string text; }

    // ✅ TTS Listener
    private class TTSListener : AndroidJavaProxy
    {
        MentorController controller;

        public TTSListener(MentorController ctrl)
            : base("android.speech.tts.TextToSpeech$OnInitListener")
        {
            controller = ctrl;
        }

        public void onInit(int status)
        {
#if UNITY_ANDROID && !UNITY_EDITOR

            if (status == 0)
            {
                AndroidJavaObject locale = new AndroidJavaObject("java.util.Locale", "en", "US");
                controller.tts.Call<int>("setLanguage", locale);

                controller.ttsReady = true;

                Debug.Log("TTS Initialized and Ready");
            }

#endif
        }
    }
}