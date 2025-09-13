using GreenLeafServiceHelper.ViewModels;

namespace CommonBLL
{
    public class SearchDecisionMaker
    {
        static string[] possibleMobileNumber = new string[]
        {
            "+88017", "+88018", "+88016", "+88015", "+88019", "+88014", "+88013",
            "017", "018", "016", "015", "019", "014", "013",
            "88017", "88018", "88016", "88015", "88019", "88014", "88013"
        };
        public static string MakeDecision(string searchKey, SearchKeyViewModel searchKeyViewModel)
        {
            string firstThreeLetter = searchKey.Substring(0, 3);
            string foundedPossibleNumber = possibleMobileNumber.FirstOrDefault(x => x == firstThreeLetter);
            if (foundedPossibleNumber != null)
            {
                return searchKeyViewModel.Mobile;
            }
            char[] charecters = searchKey.ToCharArray();
            for (int i = 0; i < charecters.Length; i++)
            {
                char x = charecters[i];
                bool result = int.TryParse(x.ToString(), out int y);
                if (result)
                {
                    return searchKeyViewModel.No;
                }
            }
            return searchKeyViewModel.Name;
        }
    }
}
