using System;
using System.Web;
using System.Web.UI;

public partial class Login : Page
{
    private Usuario user;

    protected void Page_Load(object sender, EventArgs e)
    {
        // Inicializamos el objeto usuario
        user = new Usuario();
    }

    protected void Enviar_Click(object sender, EventArgs e)
    {
        // Intentamos autenticar al usuario
        if (user.login(usuarioTxt.Text, contrasenaTxt.Text))
        {
            // Configuramos cookies y variables de sesión
            SetAuthenticationCookies();
            // Redirigimos a la página principal
            Response.Redirect("~/Default.aspx", false);
        }
        else
        {
            // Mostramos un mensaje de error si la autenticación falla
            lblError.Text = "Usuario no encontrado!";
        }
    }

    private void SetAuthenticationCookies()
    {
        // Creamos la cookie para el login
        HttpCookie loginCookie = new HttpCookie("login");
        
        // Configuramos los valores de la cookie utilizando el indexador
        loginCookie["usuario"] = user.nombre;
        loginCookie["perfil"] = user.perfil;
        loginCookie["IDPerfil"] = user.idPerfil.ToString();
        loginCookie["id"] = user.id.ToString();
        
        // Establecemos la expiración de la cookie
        loginCookie.Expires = DateTime.Now.AddDays(1);
        
        // Agregamos la cookie a la respuesta
        Response.Cookies.Add(loginCookie);

        // Guardamos el id del usuario en la sesión
        Session["id"] = user.id.ToString();
    }

}
