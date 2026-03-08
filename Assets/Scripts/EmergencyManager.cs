using UnityEngine;
using TMPro;

public class EmergencyManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject setupPanel; // The blue background panel
    public GameObject sosButton;  // The actual SOS trigger button

    [Header("Input Fields")]
    public TMP_InputField contact1;
    public TMP_InputField contact2;

    void Start()
    {
        // For your demo video, we force the panel to show
        setupPanel.SetActive(true); 
        
        // Logic to hide if already saved (Optional for final build)
        /*
        if (PlayerPrefs.HasKey("Contact1")) {
            setupPanel.SetActive(false);
            if(sosButton != null) sosButton.SetActive(true);
        }
        */
    }

    // THE ONLY SAVE FUNCTION YOU NEED
    public void SaveEmergencyContacts()
    {
        // Validates both fields have at least 10 digits
        if (contact1.text.Length >= 10 && contact2.text.Length >= 10)
        {
            PlayerPrefs.SetString("Contact1", contact1.text);
            PlayerPrefs.SetString("Contact2", contact2.text);
            
            // Hides blue panel, keeps other UI visible
            setupPanel.SetActive(false); 
            if(sosButton != null) sosButton.SetActive(true);

            Debug.Log("Safety secured! ✨");
        }
        else
        {
            Debug.Log("Please enter two 10-digit mobile numbers.");
        }
    }

    public void TriggerEmergencyAction()
    {
        string c1 = PlayerPrefs.GetString("Contact1", "100");
        Application.OpenURL("tel:" + c1); // Opens dialer instantly
        Debug.Log("Emergency triggered!");
    }
}