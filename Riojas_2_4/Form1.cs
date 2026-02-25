using System;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Riojas_2_4
{
	public partial class Form1 : Form
	{
		private DataTable dataTable;

		public Form1()
		{
			InitializeComponent();

			dataTable = new DataTable();
			dataTable.Columns.Add("Fecha/Hora");
			dataTable.Columns.Add("Nivel");
			dataTable.Columns.Add("Mensaje");

			btnCargar.Click += BtnCargar_Click;
			btnGuardar.Click += BtnGuardar_Click;
		}

		private void BtnCargar_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog())
			{
				openFileDialog.Filter = "Archivos de texto (*.txt;*.log)|*.txt;*.log|Todos los archivos (*.*)|*.*";
				openFileDialog.Title = "Seleccionar archivo no estructurado";

				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					ProcesarTextoNoEstructurado(openFileDialog.FileName);
				}
			}
		}

		private void BtnGuardar_Click(object sender, EventArgs e)
		{
			if (dataTable.Rows.Count == 0)
			{
				MessageBox.Show("No hay datos extraídos para guardar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (SaveFileDialog saveFileDialog = new SaveFileDialog())
			{
				saveFileDialog.Filter = "Archivo CSV (*.csv)|*.csv";
				saveFileDialog.Title = "Exportar datos extraídos";

				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					ExportarACSV(saveFileDialog.FileName);
				}
			}
		}

		private void ProcesarTextoNoEstructurado(string rutaArchivo)
		{
			try
			{
				dataTable.Rows.Clear();
				string[] lineas = File.ReadAllLines(rutaArchivo);

				string patron = @"^\[(.*?)\]\s*-\s*([A-Z]+)\s*-\s*(.*)$";
				Regex regex = new Regex(patron);

				int lineasIgnoradas = 0;

				foreach (string linea in lineas)
				{
					Match coincidencia = regex.Match(linea.Trim());

					if (coincidencia.Success)
					{
						string fecha = coincidencia.Groups[1].Value;
						string nivel = coincidencia.Groups[2].Value;
						string mensaje = coincidencia.Groups[3].Value;

						dataTable.Rows.Add(fecha, nivel, mensaje);
					}
					else
					{
						lineasIgnoradas++;
					}
				}

				dataGridView1.DataSource = dataTable;

				MessageBox.Show($"Archivo procesado. Se extrajeron {dataTable.Rows.Count} registros válidos.\nSe ignoraron {lineasIgnoradas} líneas de texto irrelevante.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error al procesar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ExportarACSV(string rutaArchivo)
		{
			try
			{
				using (StreamWriter sw = new StreamWriter(rutaArchivo))
				{
					sw.WriteLine("Fecha/Hora,Nivel,Mensaje");
					foreach (DataRow fila in dataTable.Rows)
					{
						sw.WriteLine($"{fila[0]},{fila[1]},{fila[2]}");
					}
				}
				MessageBox.Show("Datos exportados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ocurrió un error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}