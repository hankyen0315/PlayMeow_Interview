using UnityEngine;

public class LoginController : MonoBehaviour
{
    [SerializeField]
    private LoginUIManager loginUIManager;
    [SerializeField]
    private AuthServiceMock authService;

    private void Start()
    {
        loginUIManager.HandleLogin += TryLogin;
    }


    public void TryLogin(string account, string password)
    {
        bool result = authService.Login(account, password);
        loginUIManager.ShowLoginResult(result);
    }
}
