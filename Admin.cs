using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace LoginTallerMotos
{
    public partial class Admin : Form
    {
        // ==========================================
        // CONEXIÓN SQL (CADENA RECIBIDA DESDE LOGIN)
        // ==========================================
        // Almacena la cadena de conexión autenticada en SQL Server (Server, Database=dbTallerMoto, User Id, Password)
        private readonly string conexionActiva;

        private string moduloActual = "Clientes";
        private SqlDataAdapter adaptadorActual; // Puente ADO.NET entre SQL Server y el DataTable en memoria
        private DataTable tablaActual;
        private string[] columnasSoloAlta = new string[0];
        private bool ejecutandoAccion = false;
        private bool cargandoTabla = false;

        private Panel indicadorMenu;
        private IconButton btnMenuUsuarios;
        private Label lblResultadoFuncion;

        public Admin(string conexionDesdeLogin)
        {
            InitializeComponent();

            // CONEXIÓN SQL: Se recibe y asigna la cadena de conexión activa al abrir el módulo Administrador
            this.conexionActiva = conexionDesdeLogin;

            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.DataError += dataGridView1_DataError;
            dataGridView1.CellBeginEdit += dataGridView1_CellBeginEdit;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            dataGridView1.DefaultValuesNeeded += dataGridView1_DefaultValuesNeeded;

            EstilizarMenuYBarraInferior();
            EstilizarTablaOscura(dataGridView1);
            ConectarBotonesPorTexto();

            MarcarBotonActivo(button1);
            MostrarClientes();
        }

        private void EstilizarMenuYBarraInferior()
        {
            indicadorMenu = new Panel { Size = new Size(4, 44), BackColor = Color.FromArgb(110, 231, 183) };
            panel1.Controls.Add(indicadorMenu);
            indicadorMenu.BringToFront();

            btnMenuUsuarios = new IconButton
            {
                Text = "   Usuarios",
                IconChar = IconChar.UsersCog,
                IconColor = Color.FromArgb(203, 213, 225),
                IconSize = 22,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(24, 26, 32),
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 11F),
                TextAlign = ContentAlignment.MiddleLeft,
                ImageAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Padding = new Padding(14, 0, 0, 0),
                Size = button1.Size,
                Cursor = Cursors.Hand
            };
            btnMenuUsuarios.FlatAppearance.BorderSize = 0;

            int yPos = panel1.Controls.OfType<IconButton>()
                .Where(c => c != button8 && c.Top >= button7.Bottom && c.Top < button7.Bottom + 60)
                .Select(c => c.Bottom + 4)
                .DefaultIfEmpty(button7.Bottom + 4)
                .Max();

            btnMenuUsuarios.Location = new Point(button1.Left, yPos);
            btnMenuUsuarios.Click += (s, e) => CambiarModulo("Usuarios", btnMenuUsuarios, MostrarUsuarios);
            panel1.Controls.Add(btnMenuUsuarios);

            foreach (IconButton b in panel1.Controls.OfType<IconButton>().Where(x => x != button8))
            {
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 75, 58);
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(8, 150, 106);
            }

            Panel panelBarraBD = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                BackColor = Color.FromArgb(24, 26, 32),
                Padding = new Padding(16, 6, 16, 6)
            };
            panelBarraBD.Paint += (s, e) =>
            {
                using (Pen linea = new Pen(Color.FromArgb(45, 50, 62), 1))
                    e.Graphics.DrawLine(linea, 0, 0, panelBarraBD.Width, 0);
            };

            Button btnVerBitacora = new Button
            {
                Text = "Ver Bitácora",
                Dock = DockStyle.Right,
                Width = 130,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(147, 197, 253),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnVerBitacora.FlatAppearance.BorderSize = 1;
            btnVerBitacora.FlatAppearance.BorderColor = Color.FromArgb(59, 130, 246);
            btnVerBitacora.Click += (s, e) => MostrarBitacoraTriggers();

            lblResultadoFuncion = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Selecciona un registro para ver su resumen."
            };

            panelBarraBD.Controls.Add(lblResultadoFuncion);
            panelBarraBD.Controls.Add(btnVerBitacora);
            this.Controls.Add(panelBarraBD);
            panelBarraBD.BringToFront();
        }

        private void EstilizarTablaOscura(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.FromArgb(24, 26, 32);
            grid.GridColor = Color.FromArgb(45, 50, 62);
            grid.BorderStyle = BorderStyle.None;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

        private IEnumerable<Button> ObtenerBotones(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                if (c is Button b) yield return b;
                foreach (Button hijo in ObtenerBotones(c)) yield return hijo;
            }
        }

        private void ConectarBotonesPorTexto()
        {
            foreach (Button b in ObtenerBotones(this))
            {
                string t = b.Text.Trim().ToUpper();
                EventHandler acc = null;

                if (t == "AGREGAR") acc = btnAgregar_Click;
                else if (t == "EDITAR") acc = btnEditar_Click;
                else if (t == "ELIMINAR") acc = btnEliminar_Click;
                else if (t == "GUARDAR") acc = btnGuardar_Click;

                if (acc != null)
                {
                    b.Click -= acc;
                    b.Click += acc;
                }
            }
        }

        // ==========================================
        // CONEXIÓN SQL Y PROCEDIMIENTOS ALMACENADOS (ADO.NET)
        // ==========================================
        // Crea un SqlCommand vinculado a SqlConnection(conexionActiva) para ejecutar Stored Procedures con parámetros tipados
        private SqlCommand CrearSP(string nombreSP, params (string param, SqlDbType tipo, string col, bool orig, bool nulo)[] parametros)
        {
            // CONEXIÓN SQL: Instancia SqlConnection usando la cadena autenticada y configura CommandType.StoredProcedure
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

        // CONEXIÓN SQL: Ejecuta el procedimiento de consulta (SELECT) mediante SqlDataAdapter y enlaza los datos al DataGridView
        private bool CargarTablaConSP(string spConsultar, string columnaId, string nombreModulo, params string[] soloAlta)
        {
            cargandoTabla = true;
            try
            {
                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.ReadOnly = false;
                dataGridView1.AllowUserToAddRows = true;

                columnasSoloAlta = soloAlta;

                // CONEXIÓN SQL: Abre el puente SqlDataAdapter con el procedimiento almacenado de consulta y configura Insert/Update/Delete
                adaptadorActual = new SqlDataAdapter(CrearSP(spConsultar));
                ConfigurarProceduresCRUD();

                tablaActual = new DataTable();
                adaptadorActual.Fill(tablaActual); // Ejecuta la consulta en SQL Server y llena el DataTable en memoria

                foreach (DataColumn col in tablaActual.Columns)
                    if (col.DataType == typeof(string)) col.MaxLength = -1;

                if (tablaActual.Columns.Contains(columnaId))
                {
                    tablaActual.PrimaryKey = new[] { tablaActual.Columns[columnaId] };
                    tablaActual.Columns[columnaId].AutoIncrement = true;
                    tablaActual.Columns[columnaId].AutoIncrementSeed = -1;
                    tablaActual.Columns[columnaId].AutoIncrementStep = -1;
                }

                if (tablaActual.Columns.Contains("folio")) { tablaActual.Columns["folio"].AllowDBNull = true; tablaActual.Columns["folio"].ReadOnly = true; }
                if (tablaActual.Columns.Contains("fechaSalida")) tablaActual.Columns["fechaSalida"].AllowDBNull = true;
                if (tablaActual.Columns.Contains("fechaHora")) tablaActual.Columns["fechaHora"].AllowDBNull = true;

                dataGridView1.DataSource = tablaActual;
                EstilizarTablaOscura(dataGridView1);

                if (dataGridView1.Columns.Contains(columnaId))
                    dataGridView1.Columns[columnaId].ReadOnly = true;

                return true;
            }
            catch (SqlException ex)
            {
                adaptadorActual = null;
                tablaActual = null;
                MessageBox.Show($"Error al cargar {nombreModulo}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                cargandoTabla = false;
                dataGridView1_SelectionChanged(dataGridView1, EventArgs.Empty);
            }
        }

        // CONEXIÓN SQL: Enlaza los comandos InsertCommand, UpdateCommand y DeleteCommand de ADO.NET a los Stored Procedures de SQL Server
        private void ConfigurarProceduresCRUD()
        {
            switch (moduloActual)
            {
                case "Clientes":
                    adaptadorActual.InsertCommand = CrearSP("sp_InsertarCliente", ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@telefono", SqlDbType.VarChar, "telefono", false, false), ("@direccion", SqlDbType.VarChar, "direccion", false, false));
                    adaptadorActual.UpdateCommand = CrearSP("sp_ActualizarCliente", ("@idCliente", SqlDbType.Int, "idCliente", true, false), ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@telefono", SqlDbType.VarChar, "telefono", false, false), ("@direccion", SqlDbType.VarChar, "direccion", false, false));
                    adaptadorActual.DeleteCommand = CrearSP("sp_EliminarCliente", ("@idCliente", SqlDbType.Int, "idCliente", true, false));
                    break;
                case "Motos":
                    adaptadorActual.InsertCommand = CrearSP("sp_InsertarMoto", ("@idCliente", SqlDbType.Int, "idCliente", false, false), ("@placa", SqlDbType.VarChar, "placa", false, false), ("@marca", SqlDbType.VarChar, "marca", false, false), ("@modelo", SqlDbType.VarChar, "modelo", false, false), ("@año", SqlDbType.Int, "año", false, false), ("@color", SqlDbType.VarChar, "color", false, false));
                    adaptadorActual.UpdateCommand = CrearSP("sp_ActualizarMoto", ("@idMoto", SqlDbType.Int, "idMoto", true, false), ("@idCliente", SqlDbType.Int, "idCliente", false, false), ("@placa", SqlDbType.VarChar, "placa", false, false), ("@marca", SqlDbType.VarChar, "marca", false, false), ("@modelo", SqlDbType.VarChar, "modelo", false, false), ("@año", SqlDbType.Int, "año", false, false), ("@color", SqlDbType.VarChar, "color", false, false));
                    adaptadorActual.DeleteCommand = CrearSP("sp_EliminarMoto", ("@idMoto", SqlDbType.Int, "idMoto", true, false));
                    break;
                case "Refacciones":
                    adaptadorActual.InsertCommand = CrearSP("sp_InsertarRefaccion", ("@idProveedor", SqlDbType.Int, "idProveedor", false, false), ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@marca", SqlDbType.VarChar, "marca", false, false), ("@existencia", SqlDbType.Int, "existencia", false, false), ("@PrecioUnitario", SqlDbType.Decimal, "PrecioUnitario", false, false));
                    adaptadorActual.UpdateCommand = CrearSP("sp_ActualizarRefaccion", ("@idRefaccion", SqlDbType.Int, "idRefaccion", true, false), ("@idProveedor", SqlDbType.Int, "idProveedor", false, false), ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@marca", SqlDbType.VarChar, "marca", false, false), ("@existencia", SqlDbType.Int, "existencia", false, false), ("@PrecioUnitario", SqlDbType.Decimal, "PrecioUnitario", false, false));
                    adaptadorActual.DeleteCommand = CrearSP("sp_EliminarRefaccion", ("@idRefaccion", SqlDbType.Int, "idRefaccion", true, false));
                    break;
                case "Proveedores":
                    adaptadorActual.InsertCommand = CrearSP("sp_InsertarProveedor", ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@direccion", SqlDbType.VarChar, "direccion", false, false), ("@telefono", SqlDbType.VarChar, "telefono", false, false));
                    adaptadorActual.UpdateCommand = CrearSP("sp_ActualizarProveedor", ("@idProveedor", SqlDbType.Int, "idProveedor", true, false), ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@direccion", SqlDbType.VarChar, "direccion", false, false), ("@telefono", SqlDbType.VarChar, "telefono", false, false));
                    adaptadorActual.DeleteCommand = CrearSP("sp_EliminarProveedor", ("@idProveedor", SqlDbType.Int, "idProveedor", true, false));
                    break;
                case "Empleados":
                    adaptadorActual.InsertCommand = CrearSP("sp_InsertarEmpleado", ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@especialidad", SqlDbType.VarChar, "especialidad", false, false), ("@puesto", SqlDbType.VarChar, "puesto", false, false), ("@telefono", SqlDbType.VarChar, "telefono", false, false));
                    adaptadorActual.UpdateCommand = CrearSP("sp_ActualizarEmpleado", ("@idEmpleado", SqlDbType.Int, "idEmpleado", true, false), ("@nombre", SqlDbType.VarChar, "nombre", false, false), ("@especialidad", SqlDbType.VarChar, "especialidad", false, false), ("@puesto", SqlDbType.VarChar, "puesto", false, false), ("@telefono", SqlDbType.VarChar, "telefono", false, false));
                    adaptadorActual.DeleteCommand = CrearSP("sp_EliminarEmpleado", ("@idEmpleado", SqlDbType.Int, "idEmpleado", true, false));
                    break;
                case "Ordenes":
                    adaptadorActual.InsertCommand = CrearSP("sp_InsertarOrden", ("@idMoto", SqlDbType.Int, "idMoto", false, false), ("@idEmpleado", SqlDbType.Int, "idEmpleado", false, false), ("@fechaIngreso", SqlDbType.DateTime, "fechaIngreso", false, false), ("@fechaSalida", SqlDbType.DateTime, "fechaSalida", false, true), ("@diagnostico", SqlDbType.VarChar, "diagnostico", false, false), ("@estado", SqlDbType.VarChar, "estado", false, false));
                    adaptadorActual.UpdateCommand = CrearSP("sp_ActualizarOrden", ("@idOrden", SqlDbType.Int, "idOrden", true, false), ("@idMoto", SqlDbType.Int, "idMoto", false, false), ("@idEmpleado", SqlDbType.Int, "idEmpleado", false, false), ("@fechaIngreso", SqlDbType.DateTime, "fechaIngreso", false, false), ("@fechaSalida", SqlDbType.DateTime, "fechaSalida", false, true), ("@diagnostico", SqlDbType.VarChar, "diagnostico", false, false), ("@estado", SqlDbType.VarChar, "estado", false, false));
                    adaptadorActual.DeleteCommand = CrearSP("sp_EliminarOrden", ("@idOrden", SqlDbType.Int, "idOrden", true, false));
                    break;
                case "Trazabilidad":
                    adaptadorActual.InsertCommand = CrearSP("sp_InsertarTrazabilidad", ("@folioOrden", SqlDbType.Int, "folioOrden", false, false), ("@estadoNuevo", SqlDbType.VarChar, "estadoNuevo", false, false), ("@descripcion", SqlDbType.VarChar, "descripcion", false, false), ("@fechaHora", SqlDbType.DateTime, "fechaHora", false, true));
                    adaptadorActual.UpdateCommand = CrearSP("sp_ActualizarTrazabilidad", ("@idTrazabilidad", SqlDbType.Int, "idTrazabilidad", true, false), ("@folioOrden", SqlDbType.Int, "folioOrden", false, false), ("@estadoNuevo", SqlDbType.VarChar, "estadoNuevo", false, false), ("@descripcion", SqlDbType.VarChar, "descripcion", false, false), ("@fechaHora", SqlDbType.DateTime, "fechaHora", false, false));
                    adaptadorActual.DeleteCommand = CrearSP("sp_EliminarTrazabilidad", ("@idTrazabilidad", SqlDbType.Int, "idTrazabilidad", true, false));
                    break;
            }
        }

        private void Encabezados(params (string col, string texto)[] lista)
        {
            foreach (var item in lista)
                if (dataGridView1.Columns.Contains(item.col))
                    dataGridView1.Columns[item.col].HeaderText = item.texto;
        }

        private void MostrarClientes()
        {
            if (CargarTablaConSP("sp_ConsultarClientes", "idCliente", "clientes", "idCliente"))
                Encabezados(("idCliente", "ID"), ("nombre", "Nombre"), ("telefono", "Teléfono"), ("direccion", "Dirección"));
        }

        private void MostrarMotos()
        {
            if (CargarTablaConSP("sp_ConsultarMotos", "idMoto", "motos", "idMoto"))
                Encabezados(("idMoto", "ID"), ("idCliente", "Dueño (ID)"), ("placa", "Placa"), ("marca", "Marca"), ("modelo", "Modelo"), ("año", "Año"), ("color", "Color"));
        }

        private void MostrarRefacciones()
        {
            if (CargarTablaConSP("sp_ConsultarRefacciones", "idRefaccion", "refacciones", "idRefaccion"))
                Encabezados(("idRefaccion", "ID"), ("idProveedor", "ID Proveedor"), ("nombre", "Repuesto"), ("marca", "Marca"), ("existencia", "En Inventario"), ("PrecioUnitario", "Precio"));
        }

        private void MostrarProveedores()
        {
            if (CargarTablaConSP("sp_ConsultarProveedores", "idProveedor", "proveedores", "idProveedor"))
                Encabezados(("idProveedor", "ID"), ("nombre", "Nombre"), ("direccion", "Dirección"), ("telefono", "Teléfono"));
        }

        private void MostrarEmpleados()
        {
            if (CargarTablaConSP("sp_ConsultarEmpleados", "idEmpleado", "empleados", "idEmpleado"))
                Encabezados(("idEmpleado", "ID"), ("nombre", "Nombre"), ("especialidad", "Especialidad"), ("puesto", "Puesto"), ("telefono", "Teléfono"));
        }

        private void MostrarOrdenes()
        {
            if (!CargarTablaConSP("sp_ConsultarOrdenes", "idOrden", "órdenes", "idOrden", "folio")) return;
            if (dataGridView1.Columns.Contains("idOrden")) dataGridView1.Columns["idOrden"].Visible = false;
            Encabezados(("folio", "Folio"), ("idMoto", "ID Moto"), ("idEmpleado", "ID Mecánico"), ("fechaIngreso", "Fecha Ingreso"), ("fechaSalida", "Fecha Salida"), ("diagnostico", "Diagnóstico"), ("estado", "Estado"));
        }

        private void MostrarTrazabilidad()
        {
            if (CargarTablaConSP("sp_ConsultarTrazabilidad", "idTrazabilidad", "trazabilidad", "idTrazabilidad"))
                Encabezados(("idTrazabilidad", "ID"), ("folioOrden", "Folio Orden"), ("estadoNuevo", "Estado"), ("descripcion", "Descripción"), ("fechaHora", "Fecha y Hora"));
        }

        private void MostrarUsuarios()
        {
            if (!CargarTablaConSP("sp_ConsultarUsuariosSistema", "idUsuario", "usuarios", "idUsuario")) return;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            Encabezados(("idUsuario", "ID"), ("usuario", "Usuario"), ("contrasena", "Contraseña"), ("rol", "Rol"), ("clienteVinculado", "Cliente Vinculado"), ("fechaRegistro", "Fecha de Registro"));
            lblResultadoFuncion.Text = "Vista exclusiva de Administrador: listado de usuarios y contraseñas registradas.";
        }

        // ==========================================
        // CONEXIÓN SQL: CONSUMO DE FUNCIONES ESCALARES Y BITÁCORA
        // ==========================================
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (cargandoTabla || lblResultadoFuncion == null || dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow) return;

            DataRowView fila = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
            if (fila == null || fila.Row.RowState == DataRowState.Added || fila.Row.RowState == DataRowState.Detached)
            {
                lblResultadoFuncion.Text = "Fila nueva lista para guardar...";
                return;
            }

            if (moduloActual == "Usuarios")
            {
                if (fila.Row.Table.Columns.Contains("usuario") && fila.Row.Table.Columns.Contains("rol"))
                    lblResultadoFuncion.Text = $"Cuenta seleccionada: {fila.Row["usuario"]}   •   Rol: {fila.Row["rol"]}";
                else
                    lblResultadoFuncion.Text = "Vista exclusiva de Administrador: listado de usuarios registrados.";
                return;
            }

            var funciones = new Dictionary<string, (string fn, string col, string fmt, bool dec)>
            {
                ["Clientes"] = ("dbo.fnTotalMotosCliente", "idCliente", "Motos registradas del cliente: {0}", false),
                ["Motos"] = ("dbo.fnAntiguedadMoto", "idMoto", "Antigüedad de la motocicleta: {0} año(s)", false),
                ["Refacciones"] = ("dbo.fnEstadoStockRefaccion", "idRefaccion", "Estado del inventario: {0}", false),
                ["Proveedores"] = ("dbo.fnValorInventarioProveedor", "idProveedor", "Valor en inventario del proveedor: ${0:N2}", true),
                ["Empleados"] = ("dbo.fnOrdenesActivasEmpleado", "idEmpleado", "Órdenes pendientes del mecánico: {0}", false),
                ["Ordenes"] = ("dbo.fnDiasEnTaller", "idOrden", "Tiempo en taller: {0} día(s)", false),
                ["Trazabilidad"] = ("dbo.fnUltimoEstadoOrden", "folioOrden", "Último estado de la orden: {0}", false)
            };

            if (!funciones.TryGetValue(moduloActual, out var info) || !fila.Row.Table.Columns.Contains(info.col) || fila.Row[info.col] == DBNull.Value)
                return;

            try
            {
                // CONEXIÓN SQL: Apertura directa de SqlConnection y ejecución de función escalar con ExecuteScalar()
                using (SqlConnection cn = new SqlConnection(conexionActiva))
                using (SqlCommand cmd = new SqlCommand($"SELECT {info.fn}(@id)", cn))
                {
                    cn.Open();
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(fila.Row[info.col]));
                    object res = cmd.ExecuteScalar();
                    lblResultadoFuncion.Text = info.dec ? string.Format(info.fmt, Convert.ToDecimal(res)) : string.Format(info.fmt, res);
                }
            }
            catch { lblResultadoFuncion.Text = "Listo."; }
        }

        private void MostrarBitacoraTriggers()
        {
            Form ventana = new Form
            {
                Text = "Bitácora de Auditoría Automática (Triggers - tbBitacora)",
                Size = new Size(920, 460),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(24, 26, 32)
            };
            DataGridView gridBit = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            EstilizarTablaOscura(gridBit);

            try
            {
                // CONEXIÓN SQL: Consulta de registros de auditoría en tbBitacora mediante SqlConnection y SqlDataAdapter
                using (SqlConnection cn = new SqlConnection(conexionActiva))
                {
                    string sql = "SELECT TOP 100 idBitacora AS ID, tabla AS Tabla, idRegistro AS [ID Registro], accion AS Acción, detalle AS Detalle, fechaHora AS [Fecha y Hora], usuarioSistema AS Usuario FROM dbo.tbBitacora ORDER BY idBitacora DESC";
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(sql, cn).Fill(dt);
                    gridBit.DataSource = dt;
                }
                ventana.Controls.Add(gridBit);
                ventana.ShowDialog(this);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al leer la bitácora:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // REPORTE PDF NATIVO
        // ==========================================
        private void button16_Click(object sender, EventArgs e)
        {
            if (tablaActual == null || dataGridView1.Columns.Count == 0) return;
            string colFecha = new[] { "fechaIngreso", "fechaHora", "fechaRegistro" }.FirstOrDefault(c => tablaActual.Columns.Contains(c));

            using (Form modal = new Form { Text = "Exportar Reporte a PDF", Size = new Size(440, 235), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 26, 32), ForeColor = Color.White })
            {
                Label lblTit = new Label { Text = $"Reporte de {moduloActual}", Font = new Font("Segoe UI", 13F, FontStyle.Bold), AutoSize = true, Location = new Point(24, 20) };
                Label lblD = new Label { Text = "Desde la fecha:", ForeColor = Color.FromArgb(203, 213, 225), AutoSize = true, Location = new Point(24, 64) };
                DateTimePicker dtpDesde = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(24, 86), Size = new Size(175, 27), Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1) };
                Label lblH = new Label { Text = "Hasta la fecha:", ForeColor = Color.FromArgb(203, 213, 225), AutoSize = true, Location = new Point(220, 64) };
                DateTimePicker dtpHasta = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(220, 86), Size = new Size(175, 27), Value = DateTime.Now };

                Button btnCancel = new Button { Text = "Cancelar", FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(51, 65, 85), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(165, 138), Size = new Size(105, 38), DialogResult = DialogResult.Cancel };
                Button btnOk = new Button { Text = "Generar PDF", FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(280, 138), Size = new Size(115, 38), DialogResult = DialogResult.OK };
                btnCancel.FlatAppearance.BorderSize = 0;
                btnOk.FlatAppearance.BorderSize = 0;

                modal.Controls.AddRange(new Control[] { lblTit, lblD, dtpDesde, lblH, dtpHasta, btnCancel, btnOk });
                modal.AcceptButton = btnOk;
                modal.CancelButton = btnCancel;

                if (modal.ShowDialog(this) != DialogResult.OK) return;

                DateTime ini = dtpDesde.Value.Date, fin = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);
                if (ini > fin) { MessageBox.Show("La fecha inicial no puede ser mayor que la final.", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                List<DataRow> filas = tablaActual.Rows.Cast<DataRow>()
                    .Where(r => r.RowState != DataRowState.Deleted && (colFecha == null || (r[colFecha] != DBNull.Value && Convert.ToDateTime(r[colFecha]) >= ini && Convert.ToDateTime(r[colFecha]) <= fin)))
                    .ToList();

                if (filas.Count == 0) { MessageBox.Show("No se encontraron registros en ese rango.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Archivo PDF (*.pdf)|*.pdf", FileName = $"Reporte_ControllMotors_{moduloActual}_{DateTime.Now:yyyyMMdd_HHmm}.pdf" })
                {
                    if (sfd.ShowDialog(this) != DialogResult.OK) return;
                    try
                    {
                        CrearDocumentoPdf(sfd.FileName, filas, ini, dtpHasta.Value.Date);
                        if (MessageBox.Show("¡Reporte PDF generado!\n\n¿Deseas abrirlo ahora?", "Listo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                            Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                    catch (Exception ex) { MessageBox.Show("No se pudo generar el PDF:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void CrearDocumentoPdf(string ruta, List<DataRow> filas, DateTime desde, DateTime hasta)
        {
            if (File.Exists(ruta)) File.Delete(ruta);
            var cols = dataGridView1.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible && tablaActual.Columns.Contains(c.DataPropertyName)).ToList();

            using (PrintDocument pd = new PrintDocument())
            {
                pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = ruta;
                pd.PrintController = new StandardPrintController();
                pd.DefaultPageSettings.Landscape = true;

                int idx = 0, pag = 0;
                Font fEmp = new Font("Segoe UI", 15F, FontStyle.Bold), fSub = new Font("Segoe UI", 9.5F), fTh = new Font("Segoe UI", 9F, FontStyle.Bold), fTd = new Font("Segoe UI", 8.5F), fPie = new Font("Segoe UI", 8F);
                StringFormat fmtIzq = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                StringFormat fmtDer = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

                pd.PrintPage += (s, ev) =>
                {
                    pag++;
                    Graphics g = ev.Graphics;
                    int m = 45, ancho = ev.PageBounds.Width - 90, y = m, anchoCol = ancho / Math.Max(1, cols.Count);

                    if (pag == 1)
                    {
                        g.FillRectangle(new SolidBrush(Color.FromArgb(24, 26, 32)), m, y, ancho, 64);
                        g.FillRectangle(new SolidBrush(Color.FromArgb(37, 99, 235)), m, y, 7, 64);
                        g.DrawString($"CONTROLL MOTORS — REPORTE DE {moduloActual.ToUpper()}", fEmp, Brushes.White, new RectangleF(m + 18, y + 8, ancho - 30, 26), fmtIzq);
                        g.DrawString($"Período: {desde:dd/MM/yyyy} al {hasta:dd/MM/yyyy}   |   Generado: {DateTime.Now:dd/MM/yyyy HH:mm}   |   Registros: {filas.Count}", fSub, Brushes.LightGray, new RectangleF(m + 18, y + 36, ancho - 30, 20), fmtIzq);
                        y += 76;
                    }

                    g.FillRectangle(new SolidBrush(Color.FromArgb(37, 42, 52)), m, y, ancho, 28);
                    for (int c = 0; c < cols.Count; c++)
                    {
                        g.DrawRectangle(Pens.LightGray, m + c * anchoCol, y, anchoCol, 28);
                        g.DrawString(cols[c].HeaderText, fTh, Brushes.White, new RectangleF(m + c * anchoCol + 6, y, anchoCol - 12, 28), fmtIzq);
                    }
                    y += 28;

                    while (idx < filas.Count && y + 24 <= ev.PageBounds.Height - m - 28)
                    {
                        if (idx % 2 == 1) g.FillRectangle(new SolidBrush(Color.FromArgb(241, 245, 249)), m, y, ancho, 24);
                        for (int c = 0; c < cols.Count; c++)
                        {
                            int x = m + c * anchoCol;
                            g.DrawRectangle(Pens.LightGray, x, y, anchoCol, 24);
                            string colName = cols[c].DataPropertyName;
                            object val = filas[idx][colName];
                            string txt = val == null || val == DBNull.Value ? "" : val is DateTime dt ? dt.ToString("dd/MM/yyyy HH:mm") : val is decimal dec && colName.ToLower().Contains("precio") ? $"${dec:N2}" : val.ToString();
                            g.DrawString(txt, fTd, Brushes.Black, new RectangleF(x + 6, y, anchoCol - 12, 24), fmtIzq);
                        }
                        y += 24;
                        idx++;
                    }
                    g.DrawString($"CONTROLL MOTORS • Sistema de Gestión de Taller   —   Página {pag}", fPie, Brushes.Gray, new RectangleF(m, ev.PageBounds.Height - m - 16, ancho, 18), fmtDer);
                    ev.HasMorePages = idx < filas.Count;
                };
                pd.Print();
            }
        }

        // ==========================================
        // EVENTOS DE TABLA Y PERSISTENCIA CRUD EN SQL
        // ==========================================
        private void dataGridView1_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            if (moduloActual == "Ordenes")
            {
                if (dataGridView1.Columns.Contains("fechaIngreso")) e.Row.Cells["fechaIngreso"].Value = DateTime.Now;
                if (dataGridView1.Columns.Contains("estado")) e.Row.Cells["estado"].Value = "En revisión";
            }
            else if (moduloActual == "Trazabilidad" && dataGridView1.Columns.Contains("fechaHora"))
                e.Row.Cells["fechaHora"].Value = DateTime.Now;
        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (!columnasSoloAlta.Contains(dataGridView1.Columns[e.ColumnIndex].DataPropertyName)) return;
            DataRowView fila = dataGridView1.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (fila != null && !fila.IsNew && fila.Row.RowState != DataRowState.Added) e.Cancel = true;
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            string col = e.ColumnIndex >= 0 ? dataGridView1.Columns[e.ColumnIndex].HeaderText : "";
            MessageBox.Show($"Revisa el dato en \"{col}\":\n\n{e.Exception?.Message}", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void EjecutarBotonAgregar()
        {
            if (tablaActual == null || moduloActual == "Usuarios")
            {
                if (moduloActual == "Usuarios") MessageBox.Show("Los usuarios de clientes se crean desde REGÍSTRATE en el Login.", "Solo consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int filaNueva = dataGridView1.NewRowIndex;
            DataGridViewColumn col = dataGridView1.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.Visible && !c.ReadOnly && !tablaActual.Columns[c.DataPropertyName].AutoIncrement);
            if (filaNueva < 0 || col == null) return;

            MessageBox.Show("Escribe los datos del nuevo registro en la fila vacía de abajo y presiona GUARDAR.", "Agregar registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dataGridView1.CurrentCell = dataGridView1.Rows[filaNueva].Cells[col.Index];
            dataGridView1.BeginEdit(true);
        }

        private void EjecutarBotonEditar()
        {
            if (moduloActual == "Usuarios") return;
            if (dataGridView1.CurrentCell == null || dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona primero la celda que quieres modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!dataGridView1.BeginEdit(true))
                MessageBox.Show("Esta celda no se puede modificar (ID o folio).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void EjecutarBotonEliminar()
        {
            if (moduloActual == "Usuarios") return;
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un registro válido para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Estás seguro de eliminar este registro?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            DataRowView vista = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
            if (vista == null) return;
            vista.Row.Delete();
            GuardarCambiosDirectos("¡Registro eliminado correctamente de la base de datos!");
        }

        // CONEXIÓN SQL: Sincroniza los cambios del DataTable hacia SQL Server ejecutando los Stored Procedures CRUD
        private void GuardarCambiosDirectos(string mensajePersonalizado = null)
        {
            if (tablaActual == null || adaptadorActual == null) return;

            try
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
                dataGridView1.EndEdit();
                dataGridView1.CurrentCell = null;
                (this.BindingContext[tablaActual] as CurrencyManager)?.EndCurrentEdit();

                DataTable pendientes = tablaActual.GetChanges();
                if (pendientes == null)
                {
                    MessageBox.Show("No hay cambios pendientes por guardar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string[] opcionales = { "folio", "fechaSalida", "fechaHora" };
                foreach (DataRow fila in pendientes.Rows)
                {
                    if (fila.RowState == DataRowState.Deleted) continue;
                    foreach (DataColumn col in pendientes.Columns)
                    {
                        if (col.AutoIncrement || opcionales.Contains(col.ColumnName)) continue;
                        if (fila[col] == null || fila[col] == DBNull.Value || string.IsNullOrWhiteSpace(fila[col].ToString()))
                        {
                            string titulo = dataGridView1.Columns.Contains(col.ColumnName) ? dataGridView1.Columns[col.ColumnName].HeaderText : col.ColumnName;
                            MessageBox.Show($"Falta llenar el campo \"{titulo}\" antes de guardar.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                // CONEXIÓN SQL: Envía Insert, Update y Delete a SQL Server mediante SqlDataAdapter.Update()
                adaptadorActual.Update(tablaActual);
                tablaActual.Clear();
                adaptadorActual.Fill(tablaActual);

                lblResultadoFuncion.Text = "Movimiento registrado automáticamente en la bitácora.";
                MessageBox.Show(mensajePersonalizado ?? "¡Cambios guardados correctamente en la base de datos!", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                string msg = ex.Number == 547 ? "No se puede completar porque hay datos relacionados o falta un ID válido."
                           : (ex.Number == 229 || ex.Number == 230) ? "Tu usuario no tiene permiso para ejecutar este procedimiento."
                           : "Error de SQL Server:\n" + ex.Message;
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                try { tablaActual.Clear(); adaptadorActual.Fill(tablaActual); } catch { }
            }
        }

        // ==========================================
        // CONEXIÓN SQL: BÚSQUEDA PARAMETRIZADA Y NAVEGACIÓN
        // ==========================================
        private void button9_Click(object sender, EventArgs e)
        {
            if (tablaActual == null) return;
            string filtro = textBox1.Text.Trim();
            if (filtro == "") { button11_Click(sender, e); return; }

            var spBusquedas = new Dictionary<string, string>
            {
                ["Clientes"] = "sp_BuscarCliente",
                ["Motos"] = "sp_BuscarMoto",
                ["Refacciones"] = "sp_BuscarRefaccion",
                ["Proveedores"] = "sp_BuscarProveedor",
                ["Empleados"] = "sp_BuscarEmpleado",
                ["Ordenes"] = "sp_BuscarOrden",
                ["Trazabilidad"] = "sp_BuscarTrazabilidad",
                ["Usuarios"] = "sp_BuscarUsuarioSistema"
            };

            try
            {
                // CONEXIÓN SQL: Ejecuta el procedimiento sp_Buscar* pasando el parámetro @filtro a SQL Server
                SqlCommand cmd = CrearSP(spBusquedas[moduloActual]);
                cmd.Parameters.AddWithValue("@filtro", filtro);
                tablaActual.Clear();
                new SqlDataAdapter(cmd).Fill(tablaActual);
                if (tablaActual.Rows.Count == 0)
                    MessageBox.Show("No se encontraron resultados.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { MessageBox.Show("Error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            var acciones = new Dictionary<string, Action>
            {
                ["Clientes"] = MostrarClientes,
                ["Motos"] = MostrarMotos,
                ["Refacciones"] = MostrarRefacciones,
                ["Proveedores"] = MostrarProveedores,
                ["Empleados"] = MostrarEmpleados,
                ["Ordenes"] = MostrarOrdenes,
                ["Trazabilidad"] = MostrarTrazabilidad,
                ["Usuarios"] = MostrarUsuarios
            };
            if (acciones.TryGetValue(moduloActual, out Action cargar)) cargar();
        }

        private void MarcarBotonActivo(Button botonSeleccionado)
        {
            foreach (IconButton b in panel1.Controls.OfType<IconButton>().Where(x => x != button8))
            {
                b.BackColor = Color.FromArgb(24, 26, 32);
                b.ForeColor = Color.FromArgb(203, 213, 225);
                b.IconColor = Color.FromArgb(203, 213, 225);
                b.Font = new Font("Segoe UI", 11F);
            }
            if (botonSeleccionado is IconButton activo)
            {
                activo.BackColor = Color.FromArgb(8, 150, 106);
                activo.ForeColor = Color.White;
                activo.IconColor = Color.White;
                activo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                indicadorMenu.BackColor = Color.FromArgb(110, 231, 183);
                indicadorMenu.Top = activo.Top;
                indicadorMenu.Left = 0;
                indicadorMenu.BringToFront();
            }
        }

        private void CambiarModulo(string modulo, Button boton, Action cargar)
        {
            if (tablaActual != null && tablaActual.GetChanges() != null &&
                MessageBox.Show("Tienes cambios sin guardar. ¿Quieres continuar?", "Cambios sin guardar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            textBox1.Clear();
            moduloActual = modulo;
            MarcarBotonActivo(boton);
            cargar();
        }

        private void EjecutarConSeguro(Action accion)
        {
            if (ejecutandoAccion) return;
            try { ejecutandoAccion = true; accion(); }
            finally { ejecutandoAccion = false; }
        }

        private void button1_Click(object sender, EventArgs e) => CambiarModulo("Clientes", button1, MostrarClientes);
        private void button2_Click(object sender, EventArgs e) => CambiarModulo("Motos", button2, MostrarMotos);
        private void button3_Click(object sender, EventArgs e) => CambiarModulo("Refacciones", button3, MostrarRefacciones);
        private void button4_Click(object sender, EventArgs e) => CambiarModulo("Proveedores", button4, MostrarProveedores);
        private void button5_Click(object sender, EventArgs e) => CambiarModulo("Empleados", button5, MostrarEmpleados);
        private void button6_Click(object sender, EventArgs e) => CambiarModulo("Ordenes", button6, MostrarOrdenes);
        private void button7_Click(object sender, EventArgs e) => CambiarModulo("Trazabilidad", button7, MostrarTrazabilidad);
        private void button8_Click(object sender, EventArgs e) => Application.Exit();

        private void btnAgregar_Click(object sender, EventArgs e) => EjecutarConSeguro(EjecutarBotonAgregar);
        private void btnEditar_Click(object sender, EventArgs e) => EjecutarConSeguro(EjecutarBotonEditar);
        private void btnEliminar_Click(object sender, EventArgs e) => EjecutarConSeguro(EjecutarBotonEliminar);
        private void btnGuardar_Click(object sender, EventArgs e) => EjecutarConSeguro(() => GuardarCambiosDirectos());
        private void button10_Click(object sender, EventArgs e) => EjecutarConSeguro(EjecutarBotonAgregar);
        private void button14_Click(object sender, EventArgs e) => EjecutarConSeguro(EjecutarBotonEditar);
        private void button12_Click(object sender, EventArgs e) => EjecutarConSeguro(EjecutarBotonEliminar);
        private void button13_Click(object sender, EventArgs e) => EjecutarConSeguro(() => GuardarCambiosDirectos());

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void Admin_Load(object sender, EventArgs e) { }
    }
}