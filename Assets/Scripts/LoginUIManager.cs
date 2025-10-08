using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginUIManager : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField accountField;
    [SerializeField]
    private TMP_InputField passwordField;

    [SerializeField]
    private Outline accountOutline;
    [SerializeField]
    private Outline passwordOutline;

    [SerializeField]
    private TextMeshProUGUI resultText;
    [SerializeField]
    private string successMessage;
    [SerializeField]
    private string failureMessage;

    [SerializeField]
    private Button loginButton;

    public Action<string, string> HandleLogin;

    [SerializeField]
    private GameObject notImplementPanel;

    [Header("Not Implement Element")]
    [SerializeField]
    private Button exitButton;
    [SerializeField]
    private Button registerButton;
    [SerializeField]
    private Button forgetPasswordButton;
    [SerializeField]
    private Button thirdPartyLoginButton;
    [SerializeField]
    private Button privacyButton;
    [SerializeField]
    private Button termsButton;

    public static LoginUIManager Instance { get; private set; }



    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        loginButton.onClick.AddListener(OnLoginButtonClicked);

        accountField.onSelect.AddListener(OnAccountFieldSelected);
        accountField.onDeselect.AddListener(OnAccountFieldDeselected);

        passwordField.onSelect.AddListener(OnPasswordFieldSelected);
        passwordField.onDeselect.AddListener(OnPasswordFieldDeselected);

        accountOutline.enabled = false;
        passwordOutline.enabled = false;

        exitButton.onClick.AddListener(ShowNotImplementMessage);
        registerButton.onClick.AddListener(ShowNotImplementMessage);
        forgetPasswordButton.onClick.AddListener(ShowNotImplementMessage);
        thirdPartyLoginButton.onClick.AddListener(ShowNotImplementMessage);
        privacyButton.onClick.AddListener(ShowNotImplementMessage);
        termsButton.onClick.AddListener(ShowNotImplementMessage);
    }

    private void OnAccountFieldSelected(string text)
    {
        accountOutline.enabled = true;
    }

    private void OnAccountFieldDeselected(string text)
    {
        accountOutline.enabled = false;
    }

    private void OnPasswordFieldSelected(string text)
    {
        passwordOutline.enabled = true;
    }

    private void OnPasswordFieldDeselected(string text)
    {
        passwordOutline.enabled = false;
    }

    private void OnLoginButtonClicked()
    {
        string account = accountField.text;
        string password = passwordField.text;
        HandleLogin?.Invoke(account, password);
    }

    public void ShowLoginResult(bool result)
    {
        if (result)
        {
            resultText.text = successMessage;
            resultText.color = Color.white;
        }
        else
        {
            resultText.text = failureMessage;
            resultText.color = new Color(243f / 255f, 51f / 255f, 102f / 255f);
        }
    }

    private void ShowNotImplementMessage()
    {
        notImplementPanel.SetActive(true);
    }




}
