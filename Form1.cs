using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListasdDinamicas_Objetos
{
    public partial class Form1 : Form
    {
        //Lista para guardar varias personas
        List<Persona> personas = new List<Persona>();

        

        public Form1()
        {
            InitializeComponent();
        }

        private void Mostrar()
        {
            //Muestra los datos de la lista en el gridview
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = personas;
            //Muestra los datos de la lista en el combobox
            comboBox1.DataSource = null;
            comboBox1.ValueMember = "Nombre";
            comboBox1.SelectedValue = "Dpi";
            comboBox1.DataSource = personas;
        }

        private void buttonIngreso_Click(object sender, EventArgs e)
        {            
            //Agregar datos a una persona
            Persona persona = new Persona();
            persona.Dpi = textBoxDpi.Text;
            persona.Nombre = textBoxNombre.Text;
            persona.Apellido = textBoxApellido.Text;
            persona.FechaNacimiento = monthCalendar1.SelectionStart;

            //Guardar la persona en la lista de personas
            personas.Add(persona);

        }

        private void buttonMostrar_Click(object sender, EventArgs e)
        {
            Mostrar();
        }

        private void buttonBorrar_Click(object sender, EventArgs e)
        {
            string dpiBorrar = textBoxBorrar.Text;

            personas.RemoveAll(p => p.Dpi  == dpiBorrar);
        }

        private void buttonOrdenar_Click(object sender, EventArgs e)
        {
            personas = personas.OrderBy(p => p.Apellido).ToList();
        }

        private void buttonGrabar_Click(object sender, EventArgs e)
        {
            FileStream stream = new FileStream("Personas.txt", FileMode.OpenOrCreate, FileAccess.Write);           
            StreamWriter writer = new StreamWriter(stream);

            foreach (var persona in personas)
            {
                writer.WriteLine(persona.Dpi);
                writer.WriteLine(persona.Nombre);
                writer.WriteLine(persona.Apellido);
                writer.WriteLine(persona.FechaNacimiento);
            }

            //Con ciclo for en lugar de foreach
            //for (int i = 0; i < personas.Count; i++)
            //{
            //    writer.WriteLine(personas[i].Dpi);
            //    writer.WriteLine(personas[i].Nombre);
            //    writer.WriteLine(personas[i].Apellido);
            //    writer.WriteLine(personas[i].FechaNacimiento);
            //}

            writer.Close();
            MessageBox.Show("Archivo Guardado");
        }

        private void Form1_Load(object sender, EventArgs e)
        {                       
            FileStream stream = new FileStream("Personas.txt", FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);

            while (reader.Peek() > -1)
            {
                //Lee 1 persona del archivo de texto
                Persona persona = new Persona();
                persona.Dpi = reader.ReadLine();
                persona.Nombre = reader.ReadLine();
                persona.Apellido = reader.ReadLine();
                persona.FechaNacimiento = Convert.ToDateTime(reader.ReadLine());

                //Guardar la persona en la lista de personas   
                personas.Add(persona);
            }            
            reader.Close();

            Mostrar();
        }

        private void buttonBuscar_Click(object sender, EventArgs e)
        {
            string dpiBuscar = textBoxBorrar.Text;
            Persona personaEncontrada = personas.Find(p => p.Dpi == dpiBuscar);

            if (personaEncontrada == null)
            {
                MessageBox.Show("No existe esa persona");
            }
            else {
                MessageBox.Show("La persona si existe");
            }
        }
    }
}
