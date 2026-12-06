namespace BucketListTravel.ViewModels.Admin
{
    public class AdminCategoriesIndexViewModel
    {
        public IEnumerable<AdminCategoryListItemViewModel> Categories { get; set; } = new List<AdminCategoryListItemViewModel>();

        public CreateCategoryViewModel NewCategory { get; set; } = new CreateCategoryViewModel();
    }
}

