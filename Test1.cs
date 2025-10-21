using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab2_Variant12;

namespace Lab2_Variant12_Tests 
 {
    [TestClass] 
    public class ArrayVariantATests
    {
        [TestMethod]
        public void Test_ProcessArrayVariantA_WithManualInput()
        {
            // Імітуємо "варіант А" — вводиться такий масив:
            int[] inputArray = { 5, -2, 7, -3, 1 }; 

            // Очікувані результати:
            // Від'ємні: -2, -3 Добуток = 6 
            // Мінімум = -3 індекс 3
            // Сума після мінімального = 1
            long expectedProduct = 6;
            int expectedMin = -3;
            int expectedMinIndex = 3;
            long expectedSumAfterMin = 1;

            // Викликаємо функцію 
            var result = Program.ProcessArrayVariantA(inputArray);

            // Перевірки
            Assert.AreEqual(expectedProduct, result.productNegative); // Перевірка добутку від'ємних
            Assert.AreEqual(expectedMin, result.minElement); // Перевірка мінімального елемента
            Assert.AreEqual(expectedMinIndex, result.minIndex); // Перевірка індексу мінімального елемента
            Assert.AreEqual(expectedSumAfterMin, result.sumAfterMin); // Перевірка суми після мінімального
        }
    }
}
