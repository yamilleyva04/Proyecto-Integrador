namespace SistemaEscolarCS
{
    public class FrmAlumno : FrmBaseABC
    {
        private readonly TextBox _txtNombre = new() { Left = 95, Top = 15, Width = 190 };
        private readonly TextBox _txtApellido = new() { Left = 390, Top = 15, Width = 190 };
        private readonly TextBox _txtMatricula = new() { Left = 95, Top = 55, Width = 190 };
        private readonly TextBox _txtGrado = new() { Left = 390, Top = 55, Width = 190 };

        public FrmAlumno(ApiService api, SocketClientService socketSrv, string usuario)
            : base(api, socketSrv, usuario, "ABC de Alumnos")
        {
            PnlCampos.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nombre:", Left = 20, Top = 18, AutoSize = true }, _txtNombre,
                new Label { Text = "Apellido:", Left = 310, Top = 18, AutoSize = true }, _txtApellido,
                new Label { Text = "Matrícula:", Left = 20, Top = 58, AutoSize = true }, _txtMatricula,
                new Label { Text = "Grado:", Left = 310, Top = 58, AutoSize = true }, _txtGrado
            });
        }

        protected override async Task CargarDatosAsync()
        {
            DgvDatos.DataSource = await Api.ObtenerTodosAsync<Alumno>("alumnos");
        }

        private Alumno LeerFormulario() => new()
        {
            Id = IdSeleccionado,
            Nombre = _txtNombre.Text.Trim(),
            Apellido = _txtApellido.Text.Trim(),
            Matricula = _txtMatricula.Text.Trim(),
            Grado = string.IsNullOrWhiteSpace(_txtGrado.Text) ? null : _txtGrado.Text.Trim()
        };

        protected override async Task GuardarAsync()
        {
            var alumno = LeerFormulario();
            if (string.IsNullOrEmpty(alumno.Nombre) || string.IsNullOrEmpty(alumno.Apellido) || string.IsNullOrEmpty(alumno.Matricula))
            {
                MessageBox.Show("Nombre, Apellido y Matrícula son obligatorios.");
                return;
            }
            var (ok, err) = await Api.CrearAsync("alumnos", alumno);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} registró a {alumno.Descripcion()}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task ActualizarAsync()
        {
            if (IdSeleccionado == 0) return;
            var alumno = LeerFormulario();
            var (ok, err) = await Api.ActualizarAsync("alumnos", IdSeleccionado, alumno);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} actualizó al alumno ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task EliminarAsync()
        {
            if (IdSeleccionado == 0) return;
            var (ok, err) = await Api.EliminarAsync("alumnos", IdSeleccionado);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} eliminó al alumno ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override void AlSeleccionarFila()
        {
            if (DgvDatos.CurrentRow?.DataBoundItem is Alumno a)
            {
                IdSeleccionado = a.Id;
                _txtNombre.Text = a.Nombre;
                _txtApellido.Text = a.Apellido;
                _txtMatricula.Text = a.Matricula;
                _txtGrado.Text = a.Grado ?? "";
            }
        }

        protected override void LimpiarCampos()
        {
            base.LimpiarCampos();
            _txtNombre.Clear(); _txtApellido.Clear(); _txtMatricula.Clear(); _txtGrado.Clear();
        }
    }
}