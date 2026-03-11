using System;

namespace WindowsFormsMaster.Services
{
    /// <summary>
    /// Класс для расчета скидок.
    /// </summary>
    internal class DiscountManager
    {
        /// <summary>
        /// Расчет скидки для партнера на основе суммы продаж.
        /// </summary>
        // <param name="amount">Продажи продукции за весь период.</param>
        /// <returns>Процент скидки.</returns>
        public static int CalculateDiscount(double amount)
        {
            int discount = 0;

            if (amount >= 10000 && amount < 50000)
            {
                discount = 5;
            }
            else if (amount >= 50000 && amount < 300000)
            {
                discount = 10;
            }
            else if (amount >= 300000)
            {
                discount = 15;
            }

            return discount;
        }
    }
}
