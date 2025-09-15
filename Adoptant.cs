namespace ConsoleApp1;
using System.Collections.Generic;

public class Adoptant
{
    private string name;
    private string email;
    private int telephoneNummer;

    public string GetName()
    {
        return name;
    }

    public string GetEmail()
    {
        return email;
    }

    public int GetTelephoneNummer()
    {
        return telephoneNummer;
    }
    public Adoptant(string name, string email, int telephoneNummer)
        {
        this.name = name;
        this.email = email;
        this.telephoneNummer = telephoneNummer;
        }
}