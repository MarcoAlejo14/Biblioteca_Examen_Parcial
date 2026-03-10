using EP_Bliblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace EP_Bliblioteca.Controllers
{
    public class LibrosController : Controller
    {
        private readonly string cadenaconexion = @"Server=.\SQLEXPRESS;Database=Biblioteca;user id=sa;password=sqladmin;TrustServerCertificate=true";

        public IActionResult Index()
        {
            var listadoLibros = obtenerLibros();
            return View(listadoLibros);
        }
       
        public IActionResult Create()
        {
           
            ViewBag.Autores = new SelectList(obtenerAutores(), "Id", "Nombre");
            ViewBag.Categorias = new SelectList(obtenerCategorias(), "Id", "Nombre");
            return View();
        }

        /
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Libro libro)
        {
            if (CrearLibro(libro))
            {
                return RedirectToAction(nameof(Index));
            }

            
            ViewBag.Autores = new SelectList(obtenerAutores(), "Id", "Nombre");
            ViewBag.Categorias = new SelectList(obtenerCategorias(), "Id", "Nombre");
            return View(libro);
        }


        #region .Private methods .

        private List<Libro> obtenerLibros()
        {
            var listalibros = new List<Libro>();
            using (var conexion = new SqlConnection(cadenaconexion))
            {
                string query = @"SELECT L.*, A.Nombre AS NombreAutor, C.Nombre AS NombreCategoria 
                         FROM Libros L 
                         INNER JOIN Autores A ON L.IdAutor = A.Id 
                         INNER JOIN Categorias C ON L.IdCategoria = C.Id";

                using (var comando = new SqlCommand(query, conexion))
                {
                    conexion.Open();
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            listalibros.Add(new Libro
                            {
                                ID = (int)lector["Id"],
                                Titulo = lector["Titulo"].ToString(),
                                Publicacion = (int)lector["Publicacion"],
                                IdAutor = (int)lector["IdAutor"],
                                IdCategoria = (int)lector["IdCategoria"],
                                NombreAutor = lector["NombreAutor"].ToString(),
                                NombreCategoria = lector["NombreCategoria"].ToString()

                            });
                        }
                    }
                }
            }
            return listalibros;
        }
        private bool CrearLibro(Libro libro)
        {
            bool exito = false;
            using (var conexion = new SqlConnection(cadenaconexion))
            {
                string query = "INSERT INTO Libros (Titulo, Publicacion, IdAutor, IdCategoria) VALUES (@t, @p, @a, @c)";
                using (var comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@t", libro.Titulo);
                    comando.Parameters.AddWithValue("@p", libro.Publicacion);
                    comando.Parameters.AddWithValue("@a", libro.IdAutor);
                    comando.Parameters.AddWithValue("@c", libro.IdCategoria);

                    conexion.Open();
                    exito = comando.ExecuteNonQuery() > 0;
                }
            }
            return exito;
        }

        private List<Autor> obtenerAutores()
        {
            var lista = new List<Autor>();
            using (var conexion = new SqlConnection(cadenaconexion))
            {
                using (var comando = new SqlCommand("SELECT Id, Nombre FROM Autores", conexion))
                {
                    conexion.Open();
                    using (var rd = comando.ExecuteReader())
                    {
                        while (rd.Read())
                            lista.Add(new Autor { Id = (int)rd["Id"],
                                Nombre = rd["Nombre"].ToString() });
                    }
                }
            }
            return lista;
        }

        private List<Categoria> obtenerCategorias()
        {
            var lista = new List<Categoria>();
            using (var conexion = new SqlConnection(cadenaconexion))
            {
                using (var comando = new SqlCommand("SELECT Id, Nombre FROM Categorias", conexion))
                {
                    conexion.Open();
                    using (var rd = comando.ExecuteReader())
                    {
                        while (rd.Read())
                            lista.Add(new Categoria { Id = (int)rd["Id"],
                                Nombre = rd["Nombre"].ToString() });
                    }
                }
            }
            return lista;
        }



        #endregion
    }
}
