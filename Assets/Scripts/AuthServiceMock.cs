using System.Collections.Generic;
using UnityEngine;

public class AuthServiceMock : MonoBehaviour
{
    private Dictionary<string, string> users = new Dictionary<string, string>()
    {
        { "user1", "password1" },
        { "user2", "password2"}
    }; 

    public bool Login(string account, string password)
    {
        if (users.ContainsKey(account) && users[account] == password)
        {
            return true;
        }
        else
        {
            return false;
        }
    }




}
