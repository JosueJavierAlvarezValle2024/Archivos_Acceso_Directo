using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Ejercicio_3
{
    public partial class Form1 : Form
    {

        string rutaDatos = "datos_directos.dat";


        int tamanoRegistro = 24;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int numRegistro = int.Parse(txtNumeroRegistro.Text);
                if (numRegistro < 1) throw new Exception("El número de registro debe ser 1 o mayor.");


                long posicionByte = (numRegistro - 1) * tamanoRegistro;


                using (FileStream fs = new FileStream(rutaDatos, FileMode.OpenOrCreate, FileAccess.Write))
                {

                    fs.Seek(posicionByte, SeekOrigin.Begin);

                    using (BinaryWriter escritor = new BinaryWriter(fs))
                    {

                        string nombreFijo = txtNombre.Text.PadRight(20).Substring(0, 20);
                        escritor.Write(Encoding.ASCII.GetBytes(nombreFijo));


                        int edad = int.Parse(txtEdad.Text);
                        escritor.Write(edad);
                    }
                }

                MessageBox.Show($"Guardado directo en la posición {posicionByte} (Registro {numRegistro})");
                txtNombre.Clear(); txtEdad.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: Verifica que la edad y el registro sean números. " + ex.Message);
            }
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            try
            {
                int numRegistro = int.Parse(txtNumeroRegistro.Text);
                long posicionByte = (numRegistro - 1) * tamanoRegistro;

                using (FileStream fs = new FileStream(rutaDatos, FileMode.Open, FileAccess.Read))
                {
                    
                    if (posicionByte >= fs.Length)
                    {
                        MessageBox.Show("Ese casillero/registro todavía está vacío.");
                        return;
                    }

                    
                    fs.Seek(posicionByte, SeekOrigin.Begin);

                    using (BinaryReader lector = new BinaryReader(fs))
                    {
                        
                        byte[] bytesNombre = lector.ReadBytes(20);
                        string nombre = Encoding.ASCII.GetString(bytesNombre).Trim();

                       
                        int edad = lector.ReadInt32();

                        lblResultado.Text = $"Datos del Registro {numRegistro}:\nNombre: {nombre}\nEdad: {edad}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error o el archivo aún no existe: " + ex.Message);
            }
        }
    }
}
