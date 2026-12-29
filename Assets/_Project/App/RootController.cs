using Cysharp.Threading.Tasks;
using Playtika.Controllers;

namespace TreasureHunt.App
{
    internal sealed class RootController : Playtika.Controllers.RootController
    {
        public RootController(IControllerFactory controllerFactory) : base(controllerFactory)
        {
        }

        protected override void OnStart()
        {
            base.OnStart();
            ExecuteAndWaitResultAsync<BootstrapController>(CancellationToken).Forget();
        }
    }
}
