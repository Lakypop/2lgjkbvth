using UnityEngine;

public class magazibne : MonoBehaviour
{
    void Start()
    {
        // Тестовые данные
        string[] productNames = { "Телефон", "Ноутбук", "Наушники" };
        float[] productPrices = { 500f, 1000f, 150f };

        // Вывод корзины
        ShowCart(productNames, productPrices);
    }

    // Метод для отображения корзины
    public void ShowCart(string[] names, float[] prices)
    {
        float total = 0f;

        for (int i = 0; i < names.Length; i++)
        {
            // Вывод названия товара
            PrintToConsole(productName: names[i]);

            // Вывод цены товара
            PrintToConsole(productPrice: prices[i]);

            // Суммируем общую стоимость
            total += prices[i];
        }

        // Вывод общей суммы
        Debug.Log($"Общая сумма: {total}");
    }

    // Метод с необязательными параметрами для вывода в консоль
    public void PrintToConsole(string productName = null, float productPrice = -1f)
    {
        if (productName != null)
        {
            Debug.Log($"Товар: {productName}");
        }

        if (productPrice != -1f)
        {
            Debug.Log($"Цена: {productPrice}");
        }
    }
}