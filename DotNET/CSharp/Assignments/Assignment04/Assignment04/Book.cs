namespace Assignment04
{
    internal class Book
    {
        #region Q1 - Private
        private string password = "secret";
        #endregion

        #region Q2 - Internal
        internal int copiesInStock = 5;
        #endregion

        #region Q3 - Public
        public string Title;
        #endregion

        #region Q4 - Genre Property
        public Genre Genre { get; set; }
        #endregion
    }
}
