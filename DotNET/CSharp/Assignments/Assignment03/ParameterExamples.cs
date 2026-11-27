namespace LibraryAssignment
{
    class ParameterExamples
    {
        #region Q5
        public static void AddBonusPages(int pages)
        {
            pages += 50;
        }
        #endregion

        #region Q6
        public static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        #endregion

        #region Q7
        public static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }
        #endregion

        #region Q8
        public static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        #endregion

        #region Q9
        public static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }
        #endregion
    }
}
