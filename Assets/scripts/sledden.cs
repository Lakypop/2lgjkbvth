using UnityEngine;

public class sledden : MonoBehaviour
{
    // Объявляем переменные здесь, чтобы они были видны во всех методах
    string[] productNames = { "Телефон", "Ноутбук", "Наушники" };
    float[] productPrices = { 500f, 1000f, 150f };
    
    void Start()
    {
        // Симуляция нажатия кнопки "Следующий день"
        Debug.Log("--- Нажата кнопка 'Следующий день' ---");
        NextDay(ref productPrices);
        ShowCart(productNames, productPrices);
    }
    
    // Метод для отображения корзины
    public void ShowCart(string[] names, float[] prices)
    {
        float total = 0f;
        
        for (int i = 0; i < names.Length; i++)
        {
            Debug.Log($"Товар: {names[i]} - Цена: {prices[i]}");
            total += prices[i];
        }
        
        Debug.Log($"Общая сумма: {total}");
    }
    
    // Метод для кнопки "Следующий день" - увеличивает цены в 2 раза
    public void NextDay(ref float[] prices)
    {
        for (int i = 0; i < prices.Length; i++)
        {
            prices[i] = prices[i] * 2f;
        }
    }
}