using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace LoginTallerMotos
{
    public partial class Empleado : Form
    {
        private readonly string conexionActiva;

        private DataGridView grid;
        private TextBox txtBuscar;
        private Control lblTitulo, btnAgregar, btnEditar, btnEliminar, btnGuardar;
        private Panel indicadorMenu;
        private readonly Dictionary<string, Control> botonesMenu = new Dictionary<string, Control>();

        private SqlDataAdapter adaptador;
        private DataTable tabla;
        private string seccionActual = "Clientes";
        private string columnaIdActual = "idCliente";

        public Empleado(string conexionDesdeLogin)
        {
            InitializeComponent();
            this.conexionActiva = conexionDesdeLogin;
        }

        private void Empleado_Load(object sender, EventArgs e)
        {
            grid = Todos(this).OfType<DataGridView>().FirstOrDefault();
            txtBuscar = Todos(this).OfType<TextBox>().FirstOrDefault();
            lblTitulo = ControlPorTexto("Panel Principal");
            btnAgregar = ControlPorTexto("AGREGAR");
            btnEditar = ControlPorTexto("EDITAR");
            btnEliminar = ControlPorTexto("ELIMINAR");
            btnGuardar = ControlPorTexto("GUARDAR");

            if (grid == null) return;

            grid.AutoGenerateColumns = true;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.DataError += (s, a) => { a.ThrowException = false; };
            grid.DefaultValuesNeeded += (s, a) =>
            {
                if (seccionActual == "Orden servicio")
                {
                    if (grid.Columns.Contains("fechaIngreso")) a.Row.Cells["fechaIngreso"].Value = DateTime.Now;
                    if (grid.Columns.Contains("estado")) a.Row.Cells["estado"].Value = "En revisión";
                }
                else if (seccionActual == "Trazabilidad" && grid.Columns.Contains("fechaHora"))
                    a.Row.Cells["fechaHora"].Value = DateTime.Now;
            };

            if (btnAgregar != null) btnAgregar.Click += (s, a) => IniciarEdicion(true);
            if (btnEditar != null) btnEditar.Click += (s, a) => IniciarEdicion(false);
            if (btnEliminar != null) btnEliminar.Click += (s, a) => MessageBox.Show("Solo el Administrador puede eliminar registros.", "Permiso restringido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (btnGuardar != null) btnGuardar.Click += (s, a) => Guardar();

            Control btnBuscar = ControlPorTexto("Buscar");
            Control btnLimpiar = ControlPorTexto("Limpiar");
            Control btnSalir = ControlPorTexto("Salir");
            if (btnBuscar != null) btnBuscar.Click += (s, a) => Buscar();
            if (btnLimpiar != null) btnLimpiar.Click += (s, a) => { txtBuscar?.Clear(); CargarSeccion(seccionActual); };
            if (btnSalir != null) btnSalir.Click += (s, a) => Application.Exit();

            if (txtBuscar != null)
                txtBuscar.KeyDown += (s, a) => { if (a.KeyCode == Keys.Enter) { Buscar(); a.SuppressKeyPress = true; } };

            indicadorMenu = new Panel { Size = new Size(4, 44), BackColor = Color.FromArgb(110, 231, 183) };

            foreach (string sec in new[] { "Clientes", "Motos", "Refacciones", "Orden servicio", "Trazabilidad" })
            {
                Control b = ControlPorTexto(sec);
                if (b == null) continue;
                if (b is Button btn)
                {
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 75, 58);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(8, 150, 106);
                }
                botonesMenu[sec] = b;
                string copia = sec;
                b.Click += (s, a) => CambiarSeccion(copia);
            }

            CargarSeccion("Clientes");
        }

        private SqlCommand CrearSP(string nombreSP, params (string param, SqlDbType tipo, string col, bool orig, bool nulo)[] parametros)
        {
            SqlCommand cmd = new SqlCommand(nombreSP, new SqlConnection(conexionActiva)) { CommandType = CommandType.StoredProcedure };
            foreach (var x in parametros)
            {
                SqlParameter p = new SqlParameter(x.param, x.tipo)
                {
                    SourceColumn = x.col,
                    SourceVersion = x.orig ? DataRowVersion.Original : DataRowVersion.Current,
                    IsNullable = x.nulo
                };
                if (x.tipo == SqlDbType.Decimal) { p.Precision = 10; p.Scale = 2; }
                cmd.Parameters.Add(p);
            }
            return cmd;
        }

        private void CambiarSeccion(string sec)
        {
            if (tabla != null && tabla.GetChanges() != null &&
                MessageBox.Show("Tienes cambios sin guardar. ¿Quieres descartarlos?", "Cambios sin guardar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            CargarSeccion(sec);
        }

        private void CargarSeccion(string sec)
        {
            var config = new Dictionary<string, (string titulo, string spSel, string idCol)>
            {
                ["Clientes"] = ("Clientes", "sp_ConsultarClientes", "idCliente"),
                ["Motos"] = ("Motos", "sp_ConsultarMotos", "idMoto"),
                ["Refacciones"] = ("Refacciones", "sp_ConsultarRefacciones", "idRefaccion"),
                ["Orden servicio"] = ("Orden de servicio", "sp_ConsultarOrdenes", "idOrden"),
                ["Trazabilidad"] = ("Trazabilidad", "sp_ConsultarTrazabilidad", "idTrazabilidad")
            };

            if (!config.TryGetValue(sec, out var cfg)) return;

            try
            {
                adaptador = new SqlDataAdapter(CrearSP(cfg.spSel));
                ConfigurarProcedures(sec);

                tabla = new DataTable();
                adaptador.Fill(tabla);

                foreach (DataColumn c in tabla.Columns)
                    if (c.DataType == typeof(string)) c.MaxLength = -1;

                if (tabla.Columns.Contains(cfg.idCol))
                {
                    tabla.PrimaryKey = new[] { tabla.Columns[cfg.idCol] };
                    tabla.Columns[cfg.idCol].AutoIncrement = true;
                    tabla.Columns[cfg.idCol].AutoIncrementSeed = -1;
                    tabla.Columns[cfg.idCol].AutoIncrementStep = -1;
                }
                if (tabla.Columns.Contains("folio")) { tabla.Columns["folio"].AllowDBNull = true; tabla.Columns["folio"].ReadOnly = true; }
                if (tabla.Columns.Contains("fechaSalida")) tabla.Columns["fechaSalida"].AllowDBNull = true;
                if (tabla.Columns.Contains("fechaHora")) tabla.Columns["fechaHora"].AllowDBNull = true;

                seccionActual = sec;
                columnaIdActual = cfg.idCol;

                grid.DataSource = null;
                grid.Columns.Clear();
                grid.DataSource = tabla;
                EstilizarTablaOscura();

                if (grid.Columns.Contains("idOrden")) grid.Columns["idOrden"].Visible = false;
                foreach (DataGridViewColumn col in grid.Columns)
                    col.HeaderText = col.HeaderText.Replace("_", " ");

                bool soloLectura = sec == "Clientes";
                grid.ReadOnly = true;
                grid.AllowUserToAddRows = false;
                if (btnAgregar != null) btnAgregar.Enabled = !soloLectura;
                if (btnEditar != null) btnEditar.Enabled = !soloLectura;
                if (btnGuardar != null) btnGuardar.Enabled = !soloLectura;
                if (btnEliminar != null) btnEliminar.Enabled = false;

                txtBuscar?.Clear();
                if (lblTitulo != null) lblTitulo.Text = cfg.titulo;
                Resaltar(sec);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"No se pudo cargar \"{cfg.titulo}\":\n{ex.Message}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarProcedures(string sec)
        {
            if (sec == "Motos")
            {
                adaptador.InsertCommand = CrearSP("sp_InsertarMoto", ("@idCliente", SqlDbType.Int, "idCliente", false, false), ("@placa", SqlDbType.VarChar, "placa", false, false), ("@marca", SqlDbType.VarChar, "marca", false, false), ("@modelo", SqlDbType.VarChar, "modelo", false, false), ("@año", SqlDbType.Int, "año", false, false), ("@color", SqlDbType.VarChar, "color", false, false));
                adaptador.UpdateCommand = CrearSP("sp_ActualizarMoto", ("@idMoto", SqlDbType.Int, "idMoto", true, false), ("@idCliente", SqlDbType.Int, "idCliente", false, false), ("@placa", SqlDbType.VarChar, "placa", false, false), ("@marca", SqlDbType.VarChar, "marca", false, false), ("@modelo", SqlDbType.VarChar, "modelo", false, false), ("@año", SqlDbType.Int, "año", false, false), ("@color", SqlDbType.VarChar, "color", false, false));
            }
            else if (sec == "Refacciones")
            {
                adaptador.InsertCommand = CrearSP("sp_InsertarRefaccion", ("@idProveedor", SqlDbType.Int, "idProveedor", false, false), ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@marca", SqlDbType.VarChar, "marca", false, false), ("@existencia", SqlDbType.Int, "existencia", false, false), ("@PrecioUnitario", SqlDbType.Decimal, "PrecioUnitario", false, false));
                adaptador.UpdateCommand = CrearSP("sp_ActualizarRefaccion", ("@idRefaccion", SqlDbType.Int, "idRefaccion", true, false), ("@idProveedor", SqlDbType.Int, "idProveedor", false, false), ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@marca", SqlDbType.VarChar, "marca", false, false), ("@existencia", SqlDbType.Int, "existencia", false, false), ("@PrecioUnitario", SqlDbType.Decimal, "PrecioUnitario", false, false));
            }
            else if (sec == "Orden servicio")
            {
                adaptador.InsertCommand = CrearSP("sp_InsertarOrden", ("@idMoto", SqlDbType.Int, "idMoto", false, false), ("@idEmpleado", SqlDbType.Int, "idEmpleado", false, false), ("@fechaIngreso", SqlDbType.DateTime, "fechaIngreso", false, false), ("@fechaSalida", SqlDbType.DateTime, "fechaSalida", false, true), ("@diagnostico", SqlDbType.VarChar, "diagnostico", false, false), ("@estado", SqlDbType.VarChar, "estado", false, false));
                adaptador.UpdateCommand = CrearSP("sp_ActualizarOrden", ("@idOrden", SqlDbType.Int, "idOrden", true, false), ("@idMoto", SqlDbType.Int, "idMoto", false, false), ("@idEmpleado", SqlDbType.Int, "idEmpleado", false, false), ("@fechaIngreso", SqlDbType.DateTime, "fechaIngreso", false, false), ("@fechaSalida", SqlDbType.DateTime, "fechaSalida", false, true), ("@diagnostico", SqlDbType.VarChar, "diagnostico", false, false), ("@estado", SqlDbType.VarChar, "estado", false, false));
            }
            else if (sec == "Trazabilidad")
            {
                adaptador.InsertCommand = CrearSP("sp_InsertarTrazabilidad", ("@folioOrden", SqlDbType.Int, "folioOrden", false, false), ("@estadoNuevo", SqlDbType.VarChar, "estadoNuevo", false, false), ("@descripcion", SqlDbType.VarChar, "descripcion", false, false), ("@fechaHora", SqlDbType.DateTime, "fechaHora", false, true));
                adaptador.UpdateCommand = CrearSP("sp_ActualizarTrazabilidad", ("@idTrazabilidad", SqlDbType.Int, "idTrazabilidad", true, false), ("@folioOrden", SqlDbType.Int, "folioOrden", false, false), ("@estadoNuevo", SqlDbType.VarChar, "estadoNuevo", false, false), ("@descripcion", SqlDbType.VarChar, "descripcion", false, false), ("@fechaHora", SqlDbType.DateTime, "fechaHora", false, false));
            }
        }

        private void Buscar()
        {
            if (tabla == null) return;
            string filtro = txtBuscar?.Text.Trim() ?? "";
            if (filtro == "") { CargarSeccion(seccionActual); return; }

            var spBusquedas = new Dictionary<string, string>
            {
                ["Clientes"] = "sp_BuscarCliente",
                ["Motos"] = "sp_BuscarMoto",
                ["Refacciones"] = "sp_BuscarRefaccion",
                ["Orden servicio"] = "sp_BuscarOrden",
                ["Trazabilidad"] = "sp_BuscarTrazabilidad"
            };

            try
            {
                SqlCommand cmd = CrearSP(spBusquedas[seccionActual]);
                cmd.Parameters.AddWithValue("@filtro", filtro);
                tabla.Clear();
                new SqlDataAdapter(cmd).Fill(tabla);
            }
            catch (SqlException ex) { MessageBox.Show("Error al buscar:\n" + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void IniciarEdicion(bool esNuevo)
        {
            if (tabla == null || seccionActual == "Clientes") return;
            if (!esNuevo && (grid.CurrentRow == null || grid.CurrentRow.IsNewRow))
            {
                MessageBox.Show("Selecciona primero el registro que quieres editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            grid.ReadOnly = false;
            grid.AllowUserToAddRows = esNuevo;
            if (grid.Columns.Contains(columnaIdActual)) grid.Columns[columnaIdActual].ReadOnly = true;

            DataGridViewColumn col = grid.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.Visible && !c.ReadOnly);
            int rowIdx = esNuevo ? grid.NewRowIndex : grid.CurrentRow.Index;
            if (col == null || rowIdx < 0) return;

            grid.CurrentCell = grid.Rows[rowIdx].Cells[col.Index];
            grid.BeginEdit(true);
        }

        private void Guardar()
        {
            if (tabla == null || adaptador == null) return;
            try
            {
                grid.EndEdit();
                BindingContext[tabla].EndCurrentEdit();

                if (tabla.GetChanges() == null)
                {
                    grid.ReadOnly = true;
                    grid.AllowUserToAddRows = false;
                    MessageBox.Show("No hay cambios por guardar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                adaptador.Update(tabla);
                CargarSeccion(seccionActual);
                MessageBox.Show("Cambios guardados correctamente.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                string msg = (ex.Number == 229 || ex.Number == 230) ? "Tu usuario no tiene permiso para ejecutar esta acción."
                           : ex.Number == 547 ? "Verifica que los ID relacionados existan."
                           : ex.Message;
                MessageBox.Show("No se pudieron guardar los cambios:\n" + msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EstilizarTablaOscura()
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.FromArgb(24, 26, 32);
            grid.GridColor = Color.FromArgb(45, 50, 62);
            grid.BorderStyle = BorderStyle.None;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowTemplate.Height = 30;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 42, 52);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;
            grid.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 42, 52);
            grid.RowHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.DefaultCellStyle.BackColor = Color.FromArgb(28, 31, 38);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 56, 94);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        }

        private void Resaltar(string activo)
        {
            foreach (var par in botonesMenu)
            {
                bool esActivo = par.Key == activo;
                par.Value.BackColor = esActivo ? Color.FromArgb(8, 150, 106) : Color.FromArgb(24, 26, 32);
                par.Value.ForeColor = esActivo ? Color.White : Color.FromArgb(203, 213, 225);
                par.Value.Font = new Font(par.Value.Font.FontFamily, par.Value.Font.Size, esActivo ? FontStyle.Bold : FontStyle.Regular);

                if (par.Value is Button btn)
                {
                    btn.FlatAppearance.MouseOverBackColor = esActivo ? Color.FromArgb(8, 150, 106) : Color.FromArgb(20, 75, 58);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(8, 150, 106);
                }

                if (par.Value is IconButton ib)
                    ib.IconColor = esActivo ? Color.White : Color.FromArgb(203, 213, 225);

                if (esActivo && par.Value.Parent != null)
                {
                    if (indicadorMenu.Parent != par.Value.Parent) par.Value.Parent.Controls.Add(indicadorMenu);
                    indicadorMenu.BackColor = Color.FromArgb(110, 231, 183);
                    indicadorMenu.Height = par.Value.Height;
                    indicadorMenu.Top = par.Value.Top;
                    indicadorMenu.Left = 0;
                    indicadorMenu.BringToFront();
                }
            }
        }

        private IEnumerable<Control> Todos(Control raiz)
        {
            foreach (Control c in raiz.Controls)
            {
                yield return c;
                foreach (Control h in Todos(c)) yield return h;
            }
        }

        private Control ControlPorTexto(string texto)
        {
            string buscado = Normalizar(texto);
            return Todos(this).Where(c => !(c is TextBox) && !(c is DataGridView) && Normalizar(c.Text) == buscado).OrderBy(c => c is Button ? 0 : 1).FirstOrDefault();
        }

        private static string Normalizar(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            StringBuilder sb = new StringBuilder();
            foreach (char c in s.Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
                    sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }

        private void button3_Click(object sender, EventArgs e) { }
        private void button7_Click(object sender, EventArgs e) { }
        private void button11_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
    }
}