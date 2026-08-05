using System.Web.Mvc;

namespace _3API
{
    // Atributo simple: si no hay sesión iniciada, redirige al Login.
    // Se usa poniendo [RequiereLogin] arriba de un Controller o una Action.
    public class RequiereLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["UsuarioNombre"] == null)
            {
                filterContext.Result = new RedirectResult("~/DentaCare/Login");
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
