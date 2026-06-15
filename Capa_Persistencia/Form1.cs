using System;
using System.Windows.Forms;
using Capa_Aplicacion.Roles;
using Capa_Aplicacion.Usuarios;
using Capa_Datos;

namespace Capa_Persistencia
{
    public class Form1 : Form
    {
        private TabControl tabControl1;
        private TabPage tabRoles;
        private TabPage tabUsuarios;
        private DataGridView dgvRoles;
        private DataGridView dgvUsuarios;
        private GroupBox gbxRol;
        private GroupBox gbxUsuario;
        private TextBox txtNombreRol;
        private TextBox txtDescripcionRol;
        private TextBox txtNombreUsuario;
        private TextBox txtUsuario;
        private TextBox txtContrasenia;
        private TextBox txtCorreo;
        private Button btnNuevoRol;
        private Button btnGuardarRol;
        private Button btnEditarRol;
        private Button btnCancelarRol;
        private Button btnEliminarRol;
        private Button btnNuevoUsuario;
        private Button btnGuardarUsuario;
        private Button btnEditarUsuario;
        private Button btnCancelarUsuario;
        private Button btnEliminarUsuario;

        private RolService _rolService;
        private UsuarioService _usuarioService;
        private int _rolActualId = -1;
        private int _usuarioActualId = -1;

        public Form1()
        {
            this.Text = "CRUD Roles y Usuarios";
            this.Size = new System.Drawing.Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            CrearControles();
            CargarServicios();
        }

        private void CrearControles()
        {
            tabControl1 = new TabControl { Dock = DockStyle.Fill };
            this.Controls.Add(tabControl1);

            tabRoles = new TabPage { Text = "Roles" };
            tabUsuarios = new TabPage { Text = "Usuarios" };
            tabControl1.TabPages.Add(tabRoles);
            tabControl1.TabPages.Add(tabUsuarios);

            CrearTabRoles();
            CrearTabUsuarios();
        }

        private void CrearTabRoles()
        {
            gbxRol = new GroupBox { Text = "Datos del Rol", Location = new System.Drawing.Point(10, 10), Size = new System.Drawing.Size(1150, 230) };

            Label lblNombreRol = new Label { Text = "Nombre:", Location = new System.Drawing.Point(20, 30), AutoSize = true };
            txtNombreRol = new TextBox { Location = new System.Drawing.Point(120, 30), Size = new System.Drawing.Size(300, 20) };

            Label lblDescRol = new Label { Text = "Descripción:", Location = new System.Drawing.Point(20, 70), AutoSize = true };
            txtDescripcionRol = new TextBox { Location = new System.Drawing.Point(120, 70), Size = new System.Drawing.Size(300, 80), Multiline = true };

            btnNuevoRol = new Button { Text = "Nuevo", Location = new System.Drawing.Point(230, 170), Size = new System.Drawing.Size(90, 30) };
            btnGuardarRol = new Button { Text = "Guardar", Location = new System.Drawing.Point(330, 170), Size = new System.Drawing.Size(90, 30) };
            btnEditarRol = new Button { Text = "Editar", Location = new System.Drawing.Point(430, 170), Size = new System.Drawing.Size(90, 30) };
            btnEliminarRol = new Button { Text = "Eliminar", Location = new System.Drawing.Point(530, 170), Size = new System.Drawing.Size(90, 30) };
            btnCancelarRol = new Button { Text = "Cancelar", Location = new System.Drawing.Point(630, 170), Size = new System.Drawing.Size(90, 30) };

            btnNuevoRol.Click += (s, e) => BtnNuevoRol_Click();
            btnGuardarRol.Click += (s, e) => BtnGuardarRol_Click();
            btnEditarRol.Click += (s, e) => BtnEditarRol_Click();
            btnEliminarRol.Click += (s, e) => BtnEliminarRol_Click();
            btnCancelarRol.Click += (s, e) => BtnCancelarRol_Click();

            gbxRol.Controls.Add(lblNombreRol);
            gbxRol.Controls.Add(txtNombreRol);
            gbxRol.Controls.Add(lblDescRol);
            gbxRol.Controls.Add(txtDescripcionRol);
            gbxRol.Controls.Add(btnNuevoRol);
            gbxRol.Controls.Add(btnGuardarRol);
            gbxRol.Controls.Add(btnEditarRol);
            gbxRol.Controls.Add(btnEliminarRol);
            gbxRol.Controls.Add(btnCancelarRol);

            dgvRoles = new DataGridView { Location = new System.Drawing.Point(10, 250), Size = new System.Drawing.Size(1150, 360), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

            tabRoles.Controls.Add(gbxRol);
            tabRoles.Controls.Add(dgvRoles);
        }

        private void CrearTabUsuarios()
        {
            gbxUsuario = new GroupBox { Text = "Datos del Usuario", Location = new System.Drawing.Point(10, 10), Size = new System.Drawing.Size(1150, 170) };

            Label lblNombreUsr = new Label { Text = "Nombre:", Location = new System.Drawing.Point(20, 30), AutoSize = true };
            txtNombreUsuario = new TextBox { Location = new System.Drawing.Point(120, 30), Size = new System.Drawing.Size(200, 20) };

            Label lblUsuario = new Label { Text = "Usuario:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            txtUsuario = new TextBox { Location = new System.Drawing.Point(120, 60), Size = new System.Drawing.Size(200, 20) };

            Label lblPass = new Label { Text = "Contraseña:", Location = new System.Drawing.Point(550, 30), AutoSize = true };
            txtContrasenia = new TextBox { Location = new System.Drawing.Point(650, 30), Size = new System.Drawing.Size(200, 20), UseSystemPasswordChar = true };

            Label lblCorreo = new Label { Text = "Correo:", Location = new System.Drawing.Point(550, 60), AutoSize = true };
            txtCorreo = new TextBox { Location = new System.Drawing.Point(650, 60), Size = new System.Drawing.Size(200, 20) };

            btnNuevoUsuario = new Button { Text = "Nuevo", Location = new System.Drawing.Point(230, 120), Size = new System.Drawing.Size(90, 30) };
            btnGuardarUsuario = new Button { Text = "Guardar", Location = new System.Drawing.Point(330, 120), Size = new System.Drawing.Size(90, 30) };
            btnEditarUsuario = new Button { Text = "Editar", Location = new System.Drawing.Point(430, 120), Size = new System.Drawing.Size(90, 30) };
            btnEliminarUsuario = new Button { Text = "Eliminar", Location = new System.Drawing.Point(530, 120), Size = new System.Drawing.Size(90, 30) };
            btnCancelarUsuario = new Button { Text = "Cancelar", Location = new System.Drawing.Point(630, 120), Size = new System.Drawing.Size(90, 30) };

            btnNuevoUsuario.Click += (s, e) => BtnNuevoUsuario_Click();
            btnGuardarUsuario.Click += (s, e) => BtnGuardarUsuario_Click();
            btnEditarUsuario.Click += (s, e) => BtnEditarUsuario_Click();
            btnEliminarUsuario.Click += (s, e) => BtnEliminarUsuario_Click();
            btnCancelarUsuario.Click += (s, e) => BtnCancelarUsuario_Click();

            gbxUsuario.Controls.Add(lblNombreUsr);
            gbxUsuario.Controls.Add(txtNombreUsuario);
            gbxUsuario.Controls.Add(lblUsuario);
            gbxUsuario.Controls.Add(txtUsuario);
            gbxUsuario.Controls.Add(lblPass);
            gbxUsuario.Controls.Add(txtContrasenia);
            gbxUsuario.Controls.Add(lblCorreo);
            gbxUsuario.Controls.Add(txtCorreo);
            gbxUsuario.Controls.Add(btnNuevoUsuario);
            gbxUsuario.Controls.Add(btnGuardarUsuario);
            gbxUsuario.Controls.Add(btnEditarUsuario);
            gbxUsuario.Controls.Add(btnEliminarUsuario);
            gbxUsuario.Controls.Add(btnCancelarUsuario);

            dgvUsuarios = new DataGridView { Location = new System.Drawing.Point(10, 190), Size = new System.Drawing.Size(1150, 420), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

            tabUsuarios.Controls.Add(gbxUsuario);
            tabUsuarios.Controls.Add(dgvUsuarios);
        }

        private void CargarServicios()
        {
            _rolService = new RolService();
            _usuarioService = new UsuarioService();
            CargarRoles();
            CargarUsuarios();
        }

        private void CargarRoles()
        {
            try
            {
                dgvRoles.DataSource = _rolService.ObtenerTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar roles: " + ex.Message);
            }
        }

        private void CargarUsuarios()
        {
            try
            {
                dgvUsuarios.DataSource = _usuarioService.ObtenerTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message);
            }
        }

        private void BtnNuevoRol_Click()
        {
            txtNombreRol.Clear();
            txtDescripcionRol.Clear();
            _rolActualId = -1;
            txtNombreRol.Focus();
        }

        private void BtnGuardarRol_Click()
        {
            if (string.IsNullOrWhiteSpace(txtNombreRol.Text))
            {
                MessageBox.Show("Ingrese nombre del rol");
                return;
            }

            var rol = new RolDTO
            {
                RolId = _rolActualId,
                Nombre = txtNombreRol.Text,
                Descripcion = txtDescripcionRol.Text,
                Estado = true
            };

            bool resultado = (_rolActualId == -1) ? _rolService.Crear(rol) : _rolService.Actualizar(rol);

            if (resultado)
            {
                MessageBox.Show("Operación exitosa");
                CargarRoles();
                BtnCancelarRol_Click();
            }
            else
            {
                MessageBox.Show("Error en la operación");
            }
        }

        private void BtnEditarRol_Click()
        {
            if (dgvRoles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un rol");
                return;
            }

            _rolActualId = (int)dgvRoles.SelectedRows[0].Cells["RolId"].Value;
            var rol = _rolService.ObtenerPorId(_rolActualId);

            if (rol != null)
            {
                txtNombreRol.Text = rol.Nombre;
                txtDescripcionRol.Text = rol.Descripcion;
                btnGuardarRol.Text = "Actualizar";
            }
        }

        private void BtnCancelarRol_Click()
        {
            txtNombreRol.Clear();
            txtDescripcionRol.Clear();
            _rolActualId = -1;
            btnGuardarRol.Text = "Guardar";
        }

        private void BtnEliminarRol_Click()
        {
            if (dgvRoles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un rol");
                return;
            }

            int rolId = (int)dgvRoles.SelectedRows[0].Cells["RolId"].Value;

            if (MessageBox.Show("¿Eliminar?", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (_rolService.Eliminar(rolId))
                {
                    MessageBox.Show("Eliminado");
                    CargarRoles();
                }
            }
        }

        private void BtnNuevoUsuario_Click()
        {
            txtNombreUsuario.Clear();
            txtUsuario.Clear();
            txtContrasenia.Clear();
            txtCorreo.Clear();
            _usuarioActualId = -1;
            txtNombreUsuario.Focus();
        }

        private void BtnGuardarUsuario_Click()
        {
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContrasenia.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MessageBox.Show("Todos los campos son requeridos");
                return;
            }

            var usuario = new UsuarioDTO
            {
                UsuarioId = _usuarioActualId,
                Nombre = txtNombreUsuario.Text,
                NombreUsuario = txtUsuario.Text,
                Contrasenia = txtContrasenia.Text,
                Correo = txtCorreo.Text,
                Estado = true
            };

            bool resultado = (_usuarioActualId == -1) ? _usuarioService.Crear(usuario) : _usuarioService.Actualizar(usuario);

            if (resultado)
            {
                MessageBox.Show("Operación exitosa");
                CargarUsuarios();
                BtnCancelarUsuario_Click();
            }
            else
            {
                MessageBox.Show("Error en la operación");
            }
        }

        private void BtnEditarUsuario_Click()
        {
            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            _usuarioActualId = (int)dgvUsuarios.SelectedRows[0].Cells["UsuarioId"].Value;
            var usuario = _usuarioService.ObtenerPorId(_usuarioActualId);

            if (usuario != null)
            {
                txtNombreUsuario.Text = usuario.Nombre;
                txtUsuario.Text = usuario.NombreUsuario;
                txtContrasenia.Text = usuario.Contrasenia;
                txtCorreo.Text = usuario.Correo;
                btnGuardarUsuario.Text = "Actualizar";
            }
        }

        private void BtnCancelarUsuario_Click()
        {
            txtNombreUsuario.Clear();
            txtUsuario.Clear();
            txtContrasenia.Clear();
            txtCorreo.Clear();
            _usuarioActualId = -1;
            btnGuardarUsuario.Text = "Guardar";
        }

        private void BtnEliminarUsuario_Click()
        {
            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            int usuarioId = (int)dgvUsuarios.SelectedRows[0].Cells["UsuarioId"].Value;

            if (MessageBox.Show("¿Eliminar?", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (_usuarioService.Eliminar(usuarioId))
                {
                    MessageBox.Show("Eliminado");
                    CargarUsuarios();
                }
            }
        }
    }
}
