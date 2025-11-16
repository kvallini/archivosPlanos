using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Linq.Expressions;

namespace archivosPlanos
{
    public partial class frmPrincipal : Form
    {
        //variables globales
        public string ruta = @"C:\Archivos\";
        public string archivo;
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            salir();
        }
        private void salir()
        {
            Application.Exit();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }
        private void limpiar()
        {
            txtNombre.Clear();
            txtApellidoI.Clear();
            txtApellidoII.Clear();
            txtNombreArchivo.Clear();
            //lblCantidad Cantidad en su propiedad 00
            lblCantidad.Text = "00";
            //limpiar lvsContenido
            lsvContenido.Clear();
            //para crear el lsv
            lsvContenido.Columns.Add("Nombre").Width = 210;
            lsvContenido.Columns.Add("Apellido I").Width = 185;
            lsvContenido.Columns.Add("Apellido II").Width = 180;
            txtNombreArchivo.Focus();
        }

        private void btbCrear_Click(object sender, EventArgs e)
        {
            crear();
        }
        private void crear()
        {
            try
            {
                FileStream flujo;

                archivo = txtNombreArchivo.Text + ".txt";
                if (txtNombreArchivo.Text.Equals(""))
                {
                    MessageBox.Show("No ha indicado un nombre para el archivo", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    txtNombreArchivo.Focus();
                }
                else
                {
                    Directory.CreateDirectory(@ruta);
                    flujo = File.Create(ruta + archivo);
                    flujo.Close();
                    MessageBox.Show("Archivo creado correctamente en el directorio ", "Creación del Archivo", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    limpiar();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un problema con:" + "la creación del archivo: 001" +
                    ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombreArchivo.Focus();
            }

        }

        private void btnSobreEscribir_Click(object sender, EventArgs e)
        {
            sobreescribir();
        }
        public void sobreescribir()
        {
            archivo = txtNombreArchivo.Text + ".txt";
            try
            {
                archivo = txtNombreArchivo.Text + ".txt";
                if (txtNombreArchivo.Text.Equals(""))
                {
                    MessageBox.Show("No ha indicado un nombre para el archivo", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    txtNombreArchivo.Focus();
                }
                else
                {
                    //validamos si el archivo existe
                    if (File.Exists(@ruta + archivo))
                    {
                        StreamWriter escribir = new StreamWriter(ruta + archivo);

                        // || operador lógico OR es teclado 124

                        if (txtNombre.Text.Equals("") || txtApellidoI.Text.Equals("") || txtApellidoII.Text.Equals(""))
                        {
                            MessageBox.Show("No ha ingresado los datos del Cliente", "Ingreso de datos", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                            txtNombre.Focus();

                        }
                        else
                        {
                            // enviamos los datos concatenados
                            escribir.WriteLine(txtNombre.Text + "," + txtApellidoI.Text + "," + txtApellidoII.Text);
                            escribir.Close();
                            MessageBox.Show("Registro guardado correctamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            limpiar();
                            //leer el archivo para mostrar su contenido
                            leerArchivo();


                        }

                    }
                    else
                    {
                        MessageBox.Show("Ruta y archivo no han sido creados", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        File.Delete(ruta + archivo);// para borrar la memoria

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un problema con:" + "la sobreescritura del archivo: 002" +
                    ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombreArchivo.Focus();
            }

        }
        public void leerArchivo()
        {
            //creamos flujo de lectura
            StreamReader lectura = new StreamReader(ruta + archivo);

            archivo = txtNombreArchivo.Text + ".txt";

            try
            {



                //creamos variable para almacenar
                string nombre, apellidoI, apellidoII;

                //limpiar lvsContenido
                lsvContenido.Clear();
                //para crear el lsv
                lsvContenido.Columns.Add("Nombre").Width = 210;
                lsvContenido.Columns.Add("Apellido I").Width = 185;
                lsvContenido.Columns.Add("Apellido II").Width = 180;

                //recorremos el archivo Peek, mientras no sea el ultimo != -1
                while (lectura.Peek() != -1)
                {
                    //leemos linea a linea
                    string linea = lectura.ReadLine();

                    //separamos los datos por la coma
                    string[] separador = linea.Split(',');

                    //asignamos los datos a las variables
                    nombre = separador[0];
                    apellidoI = separador[1];
                    apellidoII = separador[2];

                    if (string.IsNullOrEmpty(linea)) //indicamos que continue para este error
                    {
                        continue;
                    }


                    //agregamos los datos al lsvContenido

                    lsvContenido.Items.Add(nombre);// primero en el inicio
                    lsvContenido.Items[lsvContenido.Items.Count - 1].SubItems.Add(apellidoI);// subindice
                    lsvContenido.Items[lsvContenido.Items.Count - 1].SubItems.Add(apellidoII);// subindice
                }
                lectura.Close();
                lblCantidad.Text = lsvContenido.Items.Count.ToString();//ir sumando registros
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un problema con:" + "la lectura del archivo: 003" +
                    ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            eliminar();
        }
        public void eliminar()
        {

            archivo = txtNombreArchivo.Text + ".txt";

            //creamos variables tipo string

            string archivotemporal = "temp.txt";
            string linea; //para leer archivo actual

            //creamos flujo de lectura y otro de escritura
            StreamReader lectura = new StreamReader(ruta + archivo);
            StreamWriter temporal = new StreamWriter(ruta + archivotemporal);

            while (lectura.Peek() != -1)
            {
                linea = lectura.ReadLine();
                string[] separador = linea.Split(',');

                if (separador[0] != txtNombre.Text)
                {
                    //mientras no sea diferente escriba el temporal
                    temporal.WriteLine(linea);
                }


            }
            MessageBox.Show("Registro eliminado correctamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lectura.Close();
            temporal.Close();

            //tenemos dos archivos y vamos a mover el temporal renombrando a ruta + archivo
            File.Delete(ruta + archivo);//borramos el archivo original
            File.Move(ruta + archivotemporal, ruta + archivo);//renombramos el temporal

            leerArchivo();
            txtNombre.Clear();


        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }
        public void guardar()
        {
            //copiamos nuestro método sobreescribir y vamos a realiar un unico cambio para agregar registros
            archivo = txtNombreArchivo.Text + ".txt";
            try
            {
                archivo = txtNombreArchivo.Text + ".txt";
                if (txtNombreArchivo.Text.Equals(""))
                {
                    MessageBox.Show("No ha indicado un nombre para el archivo", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    txtNombreArchivo.Focus();
                }
                else
                {
                    //validamos si el archivo existe
                    if (File.Exists(@ruta + archivo))
                    {
                        StreamWriter escribir = new StreamWriter(ruta + archivo, true);// solo se agrega true para agregar registros

                        // || operador lógico OR es teclado 124

                        if (txtNombre.Text.Equals("") || txtApellidoI.Text.Equals("") || txtApellidoII.Text.Equals(""))
                        {
                            MessageBox.Show("No ha ingresado los datos del Cliente", "Ingreso de datos", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                            txtNombre.Focus();

                        }
                        else
                        {
                            // enviamos los datos concatenados
                            escribir.WriteLine(txtNombre.Text + "," + txtApellidoI.Text + "," + txtApellidoII.Text);
                            escribir.Close();
                            MessageBox.Show("Registro guardado correctamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            limpiar();
                            //leer el archivo para mostrar su contenido
                            leerArchivo();


                        }

                    }
                    else
                    {
                        MessageBox.Show("Ruta y archivo no han sido creados", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        File.Delete(ruta + archivo);// para borrar la memoria

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un problema con:" + "la sobreescritura del archivo: 002" +
                    ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombreArchivo.Focus();
            }
        }

        private void btnSeleccion_Click(object sender, EventArgs e)
        {

        }
    }
}
