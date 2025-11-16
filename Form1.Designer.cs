namespace archivosPlanos
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            this.grpOperaciones = new System.Windows.Forms.GroupBox();
            this.btnSeleccion = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnSobreEscribir = new System.Windows.Forms.Button();
            this.btbCrear = new System.Windows.Forms.Button();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.txtApellidoII = new System.Windows.Forms.TextBox();
            this.txtApellidoI = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblTotalRegistros = new System.Windows.Forms.Label();
            this.lblApellidoII = new System.Windows.Forms.Label();
            this.lblApellidoI = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.grpContenedor = new System.Windows.Forms.GroupBox();
            this.lsvContenido = new System.Windows.Forms.ListView();
            this.clhNOMBRE = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clhAPELLIDOI = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clhAPELLIDOII = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblNombreArchivo = new System.Windows.Forms.Label();
            this.txtNombreArchivo = new System.Windows.Forms.TextBox();
            this.grpOperaciones.SuspendLayout();
            this.grpDatos.SuspendLayout();
            this.grpContenedor.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpOperaciones
            // 
            this.grpOperaciones.Controls.Add(this.btnSeleccion);
            this.grpOperaciones.Controls.Add(this.btnEliminar);
            this.grpOperaciones.Controls.Add(this.btnGuardar);
            this.grpOperaciones.Controls.Add(this.btnSobreEscribir);
            this.grpOperaciones.Controls.Add(this.btbCrear);
            this.grpOperaciones.Location = new System.Drawing.Point(12, 12);
            this.grpOperaciones.Name = "grpOperaciones";
            this.grpOperaciones.Size = new System.Drawing.Size(1053, 130);
            this.grpOperaciones.TabIndex = 0;
            this.grpOperaciones.TabStop = false;
            this.grpOperaciones.Text = "Operaciones";
            // 
            // btnSeleccion
            // 
            this.btnSeleccion.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSeleccion.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSeleccion.BackgroundImage")));
            this.btnSeleccion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnSeleccion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSeleccion.Location = new System.Drawing.Point(897, 48);
            this.btnSeleccion.Name = "btnSeleccion";
            this.btnSeleccion.Size = new System.Drawing.Size(100, 62);
            this.btnSeleccion.TabIndex = 4;
            this.btnSeleccion.Text = "Seleccionar";
            this.btnSeleccion.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSeleccion.UseVisualStyleBackColor = false;
            this.btnSeleccion.Click += new System.EventHandler(this.btnSeleccion_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnEliminar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnEliminar.BackgroundImage")));
            this.btnEliminar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.Location = new System.Drawing.Point(701, 47);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 62);
            this.btnEliminar.TabIndex = 3;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnGuardar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnGuardar.BackgroundImage")));
            this.btnGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(497, 47);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 62);
            this.btnGuardar.TabIndex = 2;
            this.btnGuardar.Text = "&Guardar Agregar";
            this.btnGuardar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnSobreEscribir
            // 
            this.btnSobreEscribir.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSobreEscribir.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSobreEscribir.BackgroundImage")));
            this.btnSobreEscribir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnSobreEscribir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSobreEscribir.Location = new System.Drawing.Point(268, 47);
            this.btnSobreEscribir.Name = "btnSobreEscribir";
            this.btnSobreEscribir.Size = new System.Drawing.Size(77, 62);
            this.btnSobreEscribir.TabIndex = 1;
            this.btnSobreEscribir.Text = "Sobre Escribir";
            this.btnSobreEscribir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSobreEscribir.UseVisualStyleBackColor = false;
            this.btnSobreEscribir.Click += new System.EventHandler(this.btnSobreEscribir_Click);
            // 
            // btbCrear
            // 
            this.btbCrear.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btbCrear.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btbCrear.BackgroundImage")));
            this.btbCrear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btbCrear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbCrear.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btbCrear.Location = new System.Drawing.Point(87, 47);
            this.btbCrear.Name = "btbCrear";
            this.btbCrear.Size = new System.Drawing.Size(75, 62);
            this.btbCrear.TabIndex = 0;
            this.btbCrear.Text = "Crear";
            this.btbCrear.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btbCrear.UseVisualStyleBackColor = false;
            this.btbCrear.Click += new System.EventHandler(this.btbCrear_Click);
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.txtApellidoII);
            this.grpDatos.Controls.Add(this.txtApellidoI);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.lblCantidad);
            this.grpDatos.Controls.Add(this.lblTotalRegistros);
            this.grpDatos.Controls.Add(this.lblApellidoII);
            this.grpDatos.Controls.Add(this.lblApellidoI);
            this.grpDatos.Controls.Add(this.lblNombre);
            this.grpDatos.Location = new System.Drawing.Point(12, 172);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(1053, 137);
            this.grpDatos.TabIndex = 1;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del Cliente";
            // 
            // txtApellidoII
            // 
            this.txtApellidoII.Location = new System.Drawing.Point(805, 37);
            this.txtApellidoII.Name = "txtApellidoII";
            this.txtApellidoII.Size = new System.Drawing.Size(192, 20);
            this.txtApellidoII.TabIndex = 7;
            // 
            // txtApellidoI
            // 
            this.txtApellidoI.Location = new System.Drawing.Point(458, 37);
            this.txtApellidoI.Name = "txtApellidoI";
            this.txtApellidoI.Size = new System.Drawing.Size(189, 20);
            this.txtApellidoI.TabIndex = 6;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(133, 37);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 20);
            this.txtNombre.TabIndex = 5;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(207, 92);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(29, 20);
            this.lblCantidad.TabIndex = 4;
            this.lblCantidad.Text = "00";
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRegistros.Location = new System.Drawing.Point(42, 92);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(159, 20);
            this.lblTotalRegistros.TabIndex = 3;
            this.lblTotalRegistros.Text = "Total de registros: ";
            // 
            // lblApellidoII
            // 
            this.lblApellidoII.AutoSize = true;
            this.lblApellidoII.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApellidoII.Location = new System.Drawing.Point(696, 32);
            this.lblApellidoII.Name = "lblApellidoII";
            this.lblApellidoII.Size = new System.Drawing.Size(103, 24);
            this.lblApellidoII.TabIndex = 2;
            this.lblApellidoII.Text = "Apellido II";
            // 
            // lblApellidoI
            // 
            this.lblApellidoI.AutoSize = true;
            this.lblApellidoI.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApellidoI.Location = new System.Drawing.Point(354, 32);
            this.lblApellidoI.Name = "lblApellidoI";
            this.lblApellidoI.Size = new System.Drawing.Size(98, 24);
            this.lblApellidoI.TabIndex = 1;
            this.lblApellidoI.Text = "Apellido I";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(42, 32);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(85, 24);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre";
            // 
            // grpContenedor
            // 
            this.grpContenedor.Controls.Add(this.lsvContenido);
            this.grpContenedor.Location = new System.Drawing.Point(238, 461);
            this.grpContenedor.Name = "grpContenedor";
            this.grpContenedor.Size = new System.Drawing.Size(612, 245);
            this.grpContenedor.TabIndex = 2;
            this.grpContenedor.TabStop = false;
            this.grpContenedor.Text = "Contenido del Archivo";
            // 
            // lsvContenido
            // 
            this.lsvContenido.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clhNOMBRE,
            this.clhAPELLIDOI,
            this.clhAPELLIDOII});
            this.lsvContenido.FullRowSelect = true;
            this.lsvContenido.GridLines = true;
            this.lsvContenido.HideSelection = false;
            this.lsvContenido.Location = new System.Drawing.Point(45, 34);
            this.lsvContenido.Name = "lsvContenido";
            this.lsvContenido.Size = new System.Drawing.Size(522, 182);
            this.lsvContenido.TabIndex = 0;
            this.lsvContenido.UseCompatibleStateImageBehavior = false;
            this.lsvContenido.View = System.Windows.Forms.View.Details;
            // 
            // clhNOMBRE
            // 
            this.clhNOMBRE.Text = "NOMBRE";
            this.clhNOMBRE.Width = 210;
            // 
            // clhAPELLIDOI
            // 
            this.clhAPELLIDOI.Text = "APELLIDO I";
            this.clhAPELLIDOI.Width = 185;
            // 
            // clhAPELLIDOII
            // 
            this.clhAPELLIDOII.Text = "APELLIDO II";
            this.clhAPELLIDOII.Width = 180;
            // 
            // btnSalir
            // 
            this.btnSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.Image = ((System.Drawing.Image)(resources.GetObject("btnSalir.Image")));
            this.btnSalir.Location = new System.Drawing.Point(961, 698);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(91, 74);
            this.btnSalir.TabIndex = 7;
            this.btnSalir.Text = "Salir";
            this.btnSalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLimpiar.BackgroundImage")));
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(116, 698);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(97, 74);
            this.btnLimpiar.TabIndex = 8;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblNombreArchivo
            // 
            this.lblNombreArchivo.AutoSize = true;
            this.lblNombreArchivo.Location = new System.Drawing.Point(347, 759);
            this.lblNombreArchivo.Name = "lblNombreArchivo";
            this.lblNombreArchivo.Size = new System.Drawing.Size(98, 13);
            this.lblNombreArchivo.TabIndex = 5;
            this.lblNombreArchivo.Text = "Nombre de Archivo";
            // 
            // txtNombreArchivo
            // 
            this.txtNombreArchivo.Location = new System.Drawing.Point(463, 752);
            this.txtNombreArchivo.Name = "txtNombreArchivo";
            this.txtNombreArchivo.Size = new System.Drawing.Size(224, 20);
            this.txtNombreArchivo.TabIndex = 8;
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1261, 814);
            this.ControlBox = false;
            this.Controls.Add(this.txtNombreArchivo);
            this.Controls.Add(this.lblNombreArchivo);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.grpContenedor);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.grpOperaciones);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Aplicación Manejode Archivos";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpOperaciones.ResumeLayout(false);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpContenedor.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpOperaciones;
        private System.Windows.Forms.Button btnSeleccion;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnSobreEscribir;
        private System.Windows.Forms.Button btbCrear;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.GroupBox grpContenedor;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.ListView lsvContenido;
        private System.Windows.Forms.ColumnHeader clhNOMBRE;
        private System.Windows.Forms.ColumnHeader clhAPELLIDOI;
        private System.Windows.Forms.ColumnHeader clhAPELLIDOII;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblTotalRegistros;
        private System.Windows.Forms.Label lblApellidoII;
        private System.Windows.Forms.Label lblApellidoI;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblNombreArchivo;
        private System.Windows.Forms.TextBox txtApellidoII;
        private System.Windows.Forms.TextBox txtApellidoI;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtNombreArchivo;
    }
}

