using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Capa_Acceso_Datos.Clases;
using Capa_Datos;

namespace Capa_Aplicacion.Usuarios
{
    public class UsuarioService
    {
        private ClaseUsuarios _claseUsuarios = new ClaseUsuarios();

        public List<UsuarioDTO> ObtenerTodos()
        {
            return _claseUsuarios.ObtenerTodos();
        }

        public UsuarioDTO ObtenerPorId(int usuarioId)
        {
            return _claseUsuarios.ObtenerPorId(usuarioId);
        }

        public bool Crear(UsuarioDTO usuario)
        {
            if (!ValidarUsuario(usuario))
                return false;
            return _claseUsuarios.Crear(usuario);
        }

        public bool Actualizar(UsuarioDTO usuario)
        {
            if (!ValidarUsuario(usuario))
                return false;
            return _claseUsuarios.Actualizar(usuario);
        }

        public bool Eliminar(int usuarioId)
        {
            return _claseUsuarios.Eliminar(usuarioId);
        }

        private bool ValidarUsuario(UsuarioDTO usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nombre) || usuario.Nombre.Length > 100)
                return false;
            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario) || usuario.NombreUsuario.Length > 50)
                return false;
            if (string.IsNullOrWhiteSpace(usuario.Contrasenia) || usuario.Contrasenia.Length > 100)
                return false;
            if (string.IsNullOrWhiteSpace(usuario.Correo) || usuario.Correo.Length > 100)
                return false;
            if (!Regex.IsMatch(usuario.Correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return false;
            return true;
        }

        public List<UsuarioDTO> todos()
        {
            return ObtenerTodos();
        }
    }
}
