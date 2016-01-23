
namespace ApplicationInfrastructure
{
    public abstract class AbstractPresenter<TView>
    {
        protected AbstractPresenter()
        {

        }

        public virtual TView View { get; set; }
    }
}
