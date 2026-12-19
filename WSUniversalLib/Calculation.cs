using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (count <= 0)
            {
                return -1;
            }

            if (price <= 0)
            {
                return -1;
            }

            if (discount < 0 || discount >= 100)
            {
                return -1;
            }

            double categoryCoefficient = GetCategoryCoefficient(categoryId);
            if (categoryCoefficient < 0)
            {
                return -1;
            }

            double lossPercent = GetSupplierLossPercent(supplierId);
            if (lossPercent < 0)
            {
                return -1;
            }

            double discountedPrice = price * (1.0 - (discount / 100.0));
            double baseVolume = count * discountedPrice * categoryCoefficient;
            double totalVolume = baseVolume / (1.0 - lossPercent);

            return (int)Math.Ceiling(totalVolume);
        }

        private double GetCategoryCoefficient(int categoryId)
        {
            if (categoryId == 1)
            {
                return 2.3;
            }

            if (categoryId == 2)
            {
                return 4.5;
            }

            return -1;
        }

        private double GetSupplierLossPercent(int supplierId)
        {
            if (supplierId == 1)
            {
                return 0.001;
            }

            if (supplierId == 2)
            {
                return 0.005;
            }

            return -1;
        }
    }
}
