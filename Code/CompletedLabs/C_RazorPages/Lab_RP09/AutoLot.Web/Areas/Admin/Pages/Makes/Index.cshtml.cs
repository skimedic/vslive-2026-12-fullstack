namespace AutoLot.Web.Areas.Admin.Pages.Makes;

public class IndexModel(IAppLogger appLogger, IMakeDataService makeDataService) : BasePageModel<Make>(appLogger, makeDataService, "Makes")
{
    public IEnumerable<Make> MakeRecords { get; set; }
    public async Task OnGetAsync() => MakeRecords = await BaseDataServiceInstance.GetAllAsync();
}