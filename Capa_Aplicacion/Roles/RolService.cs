using System;
using System.Collections.Generic;
using Capa_Acceso_Datos.Clases;
using Capa_Datos;

namespace Capa_Aplicacion.Roles
{
    public class RolService
    {
        private ClaseRoles _claseRoles = new ClaseRoles();

        public List<RolDTO> ObtenerTodos()
        {
            return _claseRoles.ObtenerTodos();
        }

        public RolDTO ObtenerPorId(int rolId)
        {
            return _claseRoles.ObtenerPorId(rolId);
        }

        public bool Crear(RolDTO rol)
        {
            if (string.IsNullOrWhiteSpace(rol.Nombre))
                return false;
            return _claseRoles.Crear(rol);
        }

        public bool Actualizar(RolDTO rol)
        {
            if (string.IsNullOrWhiteSpace(rol.Nombre))
                return false;
            return _claseRoles.Actualizar(rol);
        }

        public bool Eliminar(int rolId)
        {
            return _claseRoles.Eliminar(rolId);
        }
    }
}
