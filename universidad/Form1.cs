using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace universidad
{
    public partial class Form1 : Form
    {
        Estudiante[] estudiantesArray;

        Dictionary<int,Estudiante> estudiantesDictionary;
        public Form1()
        {
            InitializeComponent();

            GenerarEstudiantes();
        }

        private void GenerarEstudiantes()
        {
            int cantidad = 10000;
            estudiantesArray = new Estudiante[cantidad];
            estudiantesDictionary = new Dictionary<int,Estudiante>();

            string[] nombre =
            {
                "Juan","Pedro","Maria","Luis","Ana",
                "Carlos","Jose","Sofia","Miguel","Fernanda"
            };

            string[] apellidos =
            {
               "Lopez","Perez","Garcia","Martinez","Hernandez",
               "Ramirez","Castillo","Morales","Gomez","Diaz"
            };

            Random r = new Random();
            for (int i = 0; i < cantidad; i++)
            {
                Estudiante e = new Estudiante();
                e.Id = i + 1;
                e.Nombre =
                    nombre[r.Next(nombre.Length)] +
                    " " +
                    apellidos[r.Next(apellidos.Length)];
                estudiantesArray[i] = e;
                estudiantesDictionary.Add(e.Id, e);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int idBuscar))
            {
                return;
            }
            Stopwatch swArray = new Stopwatch();
            swArray.Start();

            Estudiante encontradoArray = null;

            foreach (Estudiante e1 in estudiantesArray)
            {
                if (e1.Id == idBuscar)
                {
                    encontradoArray = e1;
                    break;
                }
            }

            swArray.Stop();
            long tiempoArray = swArray.ElapsedTicks;

            Stopwatch swDictionary = new Stopwatch();
            swDictionary.Start();

            estudiantesDictionary.TryGetValue(idBuscar, out Estudiante encontradoDictionary);

            swDictionary.Stop();
            long tiempoDictionary = swDictionary.ElapsedTicks;

            txtArray.Text = tiempoArray + " ticks";
            txtDictionary.Text = tiempoDictionary + " ticks";

            if (encontradoDictionary != null)
            {
                txtNombre.Text = encontradoDictionary.Nombre;
                txtResultado.Text = "Encontrado";
            }
            else
            {
                txtNombre.Text = "No existe";
                txtResultado.Text = "No encontrado";
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
