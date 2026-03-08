using UnityEngine;

public class AndroidVoiceMentor : MonoBehaviour
{
    // The link to your Mentor Controller script
    public MentorController mentorScript;

    // This is called when you tap the Mic Button
    public void StartVoiceRecognition()
    {
        if (mentorScript != null && mentorScript.mentorAnim != null)
        {
            // We changed 'animator' to 'mentorAnim' to match your script!
            mentorScript.mentorAnim.SetBool("isThinking", true);
            mentorScript.mentorAnim.SetBool("isTalking", false);
            mentorScript.mentorAnim.SetBool("isSad", false);
        }
        
        Debug.Log("Mic Started! Triggering Gemini Thinking State... ✨");
        
        // This is where your Android Voice Recognition plugin would trigger
        // For testing, we send a dummy voice string
        OnVoiceResult("Hello, tell me about safety."); 
    }

    public void OnVoiceResult(string recognizedText)
    {
        if (mentorScript != null)
        {
            // Sends the text to Gemini
            mentorScript.StartMentorship(recognizedText);
        }
    }
}