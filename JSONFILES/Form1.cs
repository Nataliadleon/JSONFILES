using System.Text.Json;
using System.IO;

namespace JSONFILES
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Archivo JSON|*.json" };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var listaDatos = new List<Dictionary<string, string>>();

                // 1. Recorremos las filas del DataGridView
                foreach (DataGridViewRow fila in dgvDatos.Rows)
                {
                    if (!fila.IsNewRow)
                    {
                        var dictFila = new Dictionary<string, string>();
                        foreach (DataGridViewColumn col in dgvDatos.Columns)
                        {
                            dictFila[col.HeaderText] = fila.Cells[col.Index].Value?.ToString() ?? "";
                        }
                        listaDatos.Add(dictFila);
                    }
                }

                // 2. Serializar con "WriteIndented" para que el JSON se vea ordenado
                var opciones = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(listaDatos, opciones);

                File.WriteAllText(sfd.FileName, jsonString);
                MessageBox.Show("¡Archivo JSON creado con éxito!");
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Archivo JSON|*.json" };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string jsonString = File.ReadAllText(ofd.FileName);

                // Deserializamos a una lista de diccionarios
                var listaDatos = JsonSerializer.Deserialize<List<Dictionary<string, string>>>(jsonString);

                if (listaDatos != null && listaDatos.Count > 0)
                {
                    dgvDatos.Columns.Clear();
                    dgvDatos.Rows.Clear();

                    // 1. Crear columnas basadas en las llaves del primer objeto
                    foreach (var columna in listaDatos[0].Keys)
                    {
                        dgvDatos.Columns.Add(columna, columna);
                    }

                    // 2. Llenar filas
                    foreach (var item in listaDatos)
                    {
                        dgvDatos.Rows.Add(item.Values.ToArray());
                    }
                }
            }
        }

        private void btnColumna_Click(object sender, EventArgs e)
        {
            // 1. Limpiamos el texto (quitamos espacios al inicio y final)
            string nombreCol = txtColumna.Text.Trim();

            // 2. Validaciones de seguridad
            if (string.IsNullOrEmpty(nombreCol))
            {
                MessageBox.Show("Escribe un nombre para la columna.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // JSON prefiere nombres sin espacios para evitar problemas en programación
            if (nombreCol.Contains(" "))
            {
                MessageBox.Show("El nombre no debe contener espacios (usa guiones bajos como 'Precio_Venta').", "Formato JSON");
                return;
            }

            // 3. Verificar si la columna ya existe para no duplicar datos
            if (dgvDatos.Columns.Contains(nombreCol))
            {
                MessageBox.Show("Esta columna ya existe.");
                return;
            }

            // 4. Añadir la columna al DataGridView
            // El primer parámetro es el Name (ID interno) y el segundo el Header (lo que se ve)
            dgvDatos.Columns.Add(nombreCol, nombreCol);

            // 5. Limpiar y enfocar para la siguiente
            txtColumna.Clear();
            txtColumna.Focus();
        }

        private void txtColumna_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnColumna.PerformClick(); // Simula el clic del botón
                e.Handled = true; // Evita el sonido de 'ding' de Windows
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (ofdJson.ShowDialog() == DialogResult.OK)
            {
                string ruta = ofdJson.FileName;
                var confirmacion = MessageBox.Show($"¿Borrar permanentemente {Path.GetFileName(ruta)}?",
                                                   "Eliminar", MessageBoxButtons.YesNo);

                if (confirmacion == DialogResult.Yes)
                {
                    File.Delete(ruta);
                    dgvDatos.Columns.Clear(); // Opcional: limpiar la tabla tras borrar
                    MessageBox.Show("Archivo eliminado.");
                }
            }
        }

       
        
    }
}
