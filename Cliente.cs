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
    public partial class Cliente : Form
    {
        private readonly string conexionActiva;
        private DataGridView grid;
        private TextBox txtBuscar;
        private Control lblTitulo;
        private Panel indicadorMenu;
        private DataTable tabla;

        public Cliente(string conexionDesdeLogin)
        {
            InitializeComponent();
            this.conexionActiva = conexionDesdeLogin;
        }

        private void Cliente_Load(object sender, EventArgs e)
        {
            grid = Todos(this).OfType<DataGridView>().FirstOrDefault();
            txtBuscar = Todos(this).OfType<TextBox>().FirstOrDefault();
            lblTitulo = ControlPorTexto("Panel Principal") ?? ControlPorTexto("Mi Panel Principal");

            if (grid == null) return;

            grid.AutoGenerateColumns = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.DataError += (s, a) => { a.ThrowException = false; };

            foreach (string accion in new[] { "AGREGAR", "EDITAR", "ELIMINAR", "GUARDAR" })
            {
                Control btn = ControlPorTexto(accion);
                if (btn != null)
                {
                    btn.Enabled = false;
                    btn.Click += (s, a) => MessageBox.Show("Tu cuenta de cliente es de solo consulta.", "Solo consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            Control btnBuscar = ControlPorTexto("Buscar");
            Control btnLimpiar = ControlPorTexto("Limpiar");
            Control btnSalir = ControlPorTexto("Salir");
            Control btnTrazabilidad = ControlPorTexto("Trazabilidad");

            if (btnBuscar != null) btnBuscar.Click += (s, a) => Filtrar();
            if (btnLimpiar != null) btnLimpiar.Click += (s, a) => CargarTrazabilidad();
            if (btnSalir != null) btnSalir.Click += (s, a) => Application.Exit();
            if (btnTrazabilidad != null) btnTrazabilidad.Click += (s, a) => CargarTrazabilidad();

            if (txtBuscar != null)
                txtBuscar.KeyDown += (s, a) => { if (a.KeyCode == Keys.Enter) { Filtrar(); a.SuppressKeyPress = true; } };

            indicadorMenu = new Panel { Size = new Size(4, 44), BackColor = Color.FromArgb(110, 231, 183) };
            if (btnTrazabilidad != null)
            {
                btnTrazabilidad.BackColor = Color.FromArgb(8, 150, 106);
                btnTrazabilidad.ForeColor = Color.White;
                btnTrazabilidad.Font = new Font(btnTrazabilidad.Font.FontFamily, btnTrazabilidad.Font.Size, FontStyle.Bold);
                if (btnTrazabilidad is Button btnTrz)
                {
                    btnTrz.FlatAppearance.MouseOverBackColor = Color.FromArgb(8, 150, 106);
                    btnTrz.FlatAppearance.MouseDownBackColor = Color.FromArgb(8, 150, 106);
                }
                if (btnTrazabilidad is IconButton ib) ib.IconColor = Color.White;
                if (btnTrazabilidad.Parent != null)
                {
                    btnTrazabilidad.Parent.Controls.Add(indicadorMenu);
                    indicadorMenu.Height = btnTrazabilidad.Height;
                    indicadorMenu.Top = btnTrazabilidad.Top;
                    indicadorMenu.Left = 0;
                    indicadorMenu.BringToFront();
                }
            }

            CargarTrazabilidad();
        }

        private void CargarTrazabilidad()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(conexionActiva))
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ConsultarMiTrazabilidad", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    tabla = new DataTable();
                    new SqlDataAdapter(cmd).Fill(tabla);

                    grid.DataSource = null;
                    grid.Columns.Clear();
                    grid.DataSource = tabla.DefaultView;
                    EstilizarTablaOscura();

                    foreach (DataGridViewColumn col in grid.Columns)
                        col.HeaderText = col.HeaderText.Replace("_", " ");

                    txtBuscar?.Clear();
                    if (lblTitulo != null) lblTitulo.Text = "Mi Trazabilidad";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo cargar tu trazabilidad:\n" + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void Filtrar()
        {
            if (tabla == null) return;
            string texto = txtBuscar?.Text.Trim().Replace("'", "''") ?? "";
            if (texto.Length == 0) { tabla.DefaultView.RowFilter = ""; return; }

            var filtros = tabla.Columns.Cast<DataColumn>().Select(c => $"Convert([{c.ColumnName}], 'System.String') LIKE '%{texto}%'");
            tabla.DefaultView.RowFilter = string.Join(" OR ", filtros);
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void button7_Click(object sender, EventArgs e) { }
    }
}