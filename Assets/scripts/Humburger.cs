using UnityEngine;

public class Humburger : MonoBehaviour
{
    void Start()
    {
        CheckBurger("сыр", "кетчуп", "котлета", "огурец");
        CheckBurger("специальный соус", "булочка с кунжутом", "две котлеты", "");
    }

    public void CheckBurger(string a, string b, string c, string d)
    {
        string result;

        bool cheeseburger = CheckForCheeseburger(a, b, c, d);
        bool bigmac = CheckForBigmac(a, b, c, d);

        GetBurgerType(cheeseburger, bigmac, out result);
        Debug.Log(result);
    }

    public bool CheckForCheeseburger(string a, string b, string c, string d)
    {
        string[] items = { a, b, c, d };
        int count = 0;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == "сыр" || items[i] == "кетчуп" ||
                items[i] == "котлета" || items[i] == "огурец")
                count++;
        }

        return count == 4;
    }

    public bool CheckForBigmac(string a, string b, string c, string d)
    {
        string[] items = { a, b, c, d };
        int count = 0;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == "специальный соус" || items[i] == "булочка с кунжутом" ||
                items[i] == "две котлеты")
                count++;
        }

        return count == 3;
    }

    public void GetBurgerType(bool cheeseburger, bool bigmac, out string type)
    {
        if (cheeseburger)
            type = "чизбургер";
        else if (bigmac)
            type = "биг мак";
        else
            type = "неизвестный бургер";
    }
}