namespace Vistas.Formularios
{
    partial class frmMantenimientoZapatos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAñadirImagen = new System.Windows.Forms.Button();
            this.gbProductos = new System.Windows.Forms.GroupBox();
            this.dgvProductosAlmacen = new System.Windows.Forms.DataGridView();
            this.pcbImagen = new System.Windows.Forms.PictureBox();
            this.gbInfoZapato = new System.Windows.Forms.GroupBox();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.dtpFechaRegistro = new System.Windows.Forms.DateTimePicker();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtNombreZapato = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblFechaRegistro = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblNombreZapato = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnActualizarRegistro = new System.Windows.Forms.Button();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvProductosAlmacen2 = new System.Windows.Forms.DataGridView();
            this.gbInfoZapato2 = new System.Windows.Forms.GroupBox();
            this.cmbCategoria2 = new System.Windows.Forms.ComboBox();
            this.dtpFechaRegistro2 = new System.Windows.Forms.DateTimePicker();
            this.txtPrecio2 = new System.Windows.Forms.TextBox();
            this.txtNombreZapato2 = new System.Windows.Forms.TextBox();
            this.lblCategoria2 = new System.Windows.Forms.Label();
            this.lblFechaRegistro2 = new System.Windows.Forms.Label();
            this.lblPrecio2 = new System.Windows.Forms.Label();
            this.lblNombreZapato2 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.gbProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosAlmacen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbImagen)).BeginInit();
            this.gbInfoZapato.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosAlmacen2)).BeginInit();
            this.gbInfoZapato2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1067, 704);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.AccessibleName = "pagRegistrarZapatos ";
            this.tabPage1.Controls.Add(this.btnEliminar);
            this.tabPage1.Controls.Add(this.btnRegistrar);
            this.tabPage1.Controls.Add(this.btnAñadirImagen);
            this.tabPage1.Controls.Add(this.gbProductos);
            this.tabPage1.Controls.Add(this.pcbImagen);
            this.tabPage1.Controls.Add(this.gbInfoZapato);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1059, 678);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Registrar Zapatos ";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(822, 296);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(125, 40);
            this.btnEliminar.TabIndex = 5;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(822, 250);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(125, 40);
            this.btnRegistrar.TabIndex = 4;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAñadirImagen
            // 
            this.btnAñadirImagen.Location = new System.Drawing.Point(822, 203);
            this.btnAñadirImagen.Name = "btnAñadirImagen";
            this.btnAñadirImagen.Size = new System.Drawing.Size(125, 41);
            this.btnAñadirImagen.TabIndex = 3;
            this.btnAñadirImagen.Text = "Añadir imagen";
            this.btnAñadirImagen.UseVisualStyleBackColor = true;
            // 
            // gbProductos
            // 
            this.gbProductos.Controls.Add(this.dgvProductosAlmacen);
            this.gbProductos.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbProductos.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbProductos.Location = new System.Drawing.Point(3, 349);
            this.gbProductos.Name = "gbProductos";
            this.gbProductos.Size = new System.Drawing.Size(1053, 326);
            this.gbProductos.TabIndex = 2;
            this.gbProductos.TabStop = false;
            this.gbProductos.Text = "Productos de Almacen";
            // 
            // dgvProductosAlmacen
            // 
            this.dgvProductosAlmacen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductosAlmacen.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgvProductosAlmacen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductosAlmacen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductosAlmacen.Location = new System.Drawing.Point(3, 25);
            this.dgvProductosAlmacen.Name = "dgvProductosAlmacen";
            this.dgvProductosAlmacen.Size = new System.Drawing.Size(1047, 298);
            this.dgvProductosAlmacen.TabIndex = 0;
            // 
            // pcbImagen
            // 
            this.pcbImagen.Location = new System.Drawing.Point(737, 28);
            this.pcbImagen.Name = "pcbImagen";
            this.pcbImagen.Size = new System.Drawing.Size(275, 160);
            this.pcbImagen.TabIndex = 1;
            this.pcbImagen.TabStop = false;
            // 
            // gbInfoZapato
            // 
            this.gbInfoZapato.Controls.Add(this.cmbCategoria);
            this.gbInfoZapato.Controls.Add(this.dtpFechaRegistro);
            this.gbInfoZapato.Controls.Add(this.txtPrecio);
            this.gbInfoZapato.Controls.Add(this.txtNombreZapato);
            this.gbInfoZapato.Controls.Add(this.lblCategoria);
            this.gbInfoZapato.Controls.Add(this.lblFechaRegistro);
            this.gbInfoZapato.Controls.Add(this.lblPrecio);
            this.gbInfoZapato.Controls.Add(this.lblNombreZapato);
            this.gbInfoZapato.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbInfoZapato.Location = new System.Drawing.Point(8, 6);
            this.gbInfoZapato.Name = "gbInfoZapato";
            this.gbInfoZapato.Size = new System.Drawing.Size(681, 337);
            this.gbInfoZapato.TabIndex = 0;
            this.gbInfoZapato.TabStop = false;
            this.gbInfoZapato.Text = "Info. Zapato";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(255, 231);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(345, 30);
            this.cmbCategoria.TabIndex = 7;
            // 
            // dtpFechaRegistro
            // 
            this.dtpFechaRegistro.Location = new System.Drawing.Point(255, 177);
            this.dtpFechaRegistro.Name = "dtpFechaRegistro";
            this.dtpFechaRegistro.Size = new System.Drawing.Size(345, 29);
            this.dtpFechaRegistro.TabIndex = 6;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(255, 120);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(345, 29);
            this.txtPrecio.TabIndex = 5;
            // 
            // txtNombreZapato
            // 
            this.txtNombreZapato.Location = new System.Drawing.Point(255, 62);
            this.txtNombreZapato.Name = "txtNombreZapato";
            this.txtNombreZapato.Size = new System.Drawing.Size(345, 29);
            this.txtNombreZapato.TabIndex = 4;
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(48, 234);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(94, 22);
            this.lblCategoria.TabIndex = 3;
            this.lblCategoria.Text = "Categoría:";
            // 
            // lblFechaRegistro
            // 
            this.lblFechaRegistro.AutoSize = true;
            this.lblFechaRegistro.Location = new System.Drawing.Point(48, 182);
            this.lblFechaRegistro.Name = "lblFechaRegistro";
            this.lblFechaRegistro.Size = new System.Drawing.Size(159, 22);
            this.lblFechaRegistro.TabIndex = 2;
            this.lblFechaRegistro.Text = "Fecha de Registro:";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(48, 127);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(66, 22);
            this.lblPrecio.TabIndex = 1;
            this.lblPrecio.Text = "Precio:";
            // 
            // lblNombreZapato
            // 
            this.lblNombreZapato.AutoSize = true;
            this.lblNombreZapato.Location = new System.Drawing.Point(48, 60);
            this.lblNombreZapato.Name = "lblNombreZapato";
            this.lblNombreZapato.Size = new System.Drawing.Size(175, 22);
            this.lblNombreZapato.TabIndex = 0;
            this.lblNombreZapato.Text = "Nombre del Zapato:";
            // 
            // tabPage2
            // 
            this.tabPage2.AccessibleName = "pagActualizarInformacion";
            this.tabPage2.Controls.Add(this.btnBuscar);
            this.tabPage2.Controls.Add(this.btnActualizarRegistro);
            this.tabPage2.Controls.Add(this.txtBuscar);
            this.tabPage2.Controls.Add(this.lblBuscar);
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Controls.Add(this.gbInfoZapato2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1059, 678);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Actualizar Informacion                                         ";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(945, 74);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(88, 33);
            this.btnBuscar.TabIndex = 10;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnActualizarRegistro
            // 
            this.btnActualizarRegistro.Location = new System.Drawing.Point(722, 290);
            this.btnActualizarRegistro.Name = "btnActualizarRegistro";
            this.btnActualizarRegistro.Size = new System.Drawing.Size(296, 44);
            this.btnActualizarRegistro.TabIndex = 9;
            this.btnActualizarRegistro.Text = "Actualizar Registro";
            this.btnActualizarRegistro.UseVisualStyleBackColor = true;
            this.btnActualizarRegistro.Click += new System.EventHandler(this.btnActualizarRegistro_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(666, 74);
            this.txtBuscar.Multiline = true;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(273, 33);
            this.txtBuscar.TabIndex = 8;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscar.Location = new System.Drawing.Point(662, 37);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(68, 22);
            this.lblBuscar.TabIndex = 8;
            this.lblBuscar.Text = "Buscar:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvProductosAlmacen2);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(3, 349);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1053, 326);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Productos de Almacen";
            // 
            // dgvProductosAlmacen2
            // 
            this.dgvProductosAlmacen2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductosAlmacen2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductosAlmacen2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductosAlmacen2.Location = new System.Drawing.Point(3, 25);
            this.dgvProductosAlmacen2.Name = "dgvProductosAlmacen2";
            this.dgvProductosAlmacen2.Size = new System.Drawing.Size(1047, 298);
            this.dgvProductosAlmacen2.TabIndex = 0;
            this.dgvProductosAlmacen2.DoubleClick += new System.EventHandler(this.dgvProductosAlmacen2_DoubleClick);
            // 
            // gbInfoZapato2
            // 
            this.gbInfoZapato2.Controls.Add(this.cmbCategoria2);
            this.gbInfoZapato2.Controls.Add(this.dtpFechaRegistro2);
            this.gbInfoZapato2.Controls.Add(this.txtPrecio2);
            this.gbInfoZapato2.Controls.Add(this.txtNombreZapato2);
            this.gbInfoZapato2.Controls.Add(this.lblCategoria2);
            this.gbInfoZapato2.Controls.Add(this.lblFechaRegistro2);
            this.gbInfoZapato2.Controls.Add(this.lblPrecio2);
            this.gbInfoZapato2.Controls.Add(this.lblNombreZapato2);
            this.gbInfoZapato2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbInfoZapato2.Location = new System.Drawing.Point(8, 6);
            this.gbInfoZapato2.Name = "gbInfoZapato2";
            this.gbInfoZapato2.Size = new System.Drawing.Size(641, 337);
            this.gbInfoZapato2.TabIndex = 1;
            this.gbInfoZapato2.TabStop = false;
            this.gbInfoZapato2.Text = "Info. Zapato";
            // 
            // cmbCategoria2
            // 
            this.cmbCategoria2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria2.FormattingEnabled = true;
            this.cmbCategoria2.Location = new System.Drawing.Point(255, 231);
            this.cmbCategoria2.Name = "cmbCategoria2";
            this.cmbCategoria2.Size = new System.Drawing.Size(345, 30);
            this.cmbCategoria2.TabIndex = 7;
            // 
            // dtpFechaRegistro2
            // 
            this.dtpFechaRegistro2.Location = new System.Drawing.Point(255, 177);
            this.dtpFechaRegistro2.Name = "dtpFechaRegistro2";
            this.dtpFechaRegistro2.Size = new System.Drawing.Size(345, 29);
            this.dtpFechaRegistro2.TabIndex = 6;
            // 
            // txtPrecio2
            // 
            this.txtPrecio2.Location = new System.Drawing.Point(255, 120);
            this.txtPrecio2.Name = "txtPrecio2";
            this.txtPrecio2.Size = new System.Drawing.Size(345, 29);
            this.txtPrecio2.TabIndex = 5;
            // 
            // txtNombreZapato2
            // 
            this.txtNombreZapato2.Location = new System.Drawing.Point(255, 62);
            this.txtNombreZapato2.Name = "txtNombreZapato2";
            this.txtNombreZapato2.Size = new System.Drawing.Size(345, 29);
            this.txtNombreZapato2.TabIndex = 4;
            // 
            // lblCategoria2
            // 
            this.lblCategoria2.AutoSize = true;
            this.lblCategoria2.Location = new System.Drawing.Point(48, 234);
            this.lblCategoria2.Name = "lblCategoria2";
            this.lblCategoria2.Size = new System.Drawing.Size(94, 22);
            this.lblCategoria2.TabIndex = 3;
            this.lblCategoria2.Text = "Categoría:";
            // 
            // lblFechaRegistro2
            // 
            this.lblFechaRegistro2.AutoSize = true;
            this.lblFechaRegistro2.Location = new System.Drawing.Point(48, 182);
            this.lblFechaRegistro2.Name = "lblFechaRegistro2";
            this.lblFechaRegistro2.Size = new System.Drawing.Size(159, 22);
            this.lblFechaRegistro2.TabIndex = 2;
            this.lblFechaRegistro2.Text = "Fecha de Registro:";
            // 
            // lblPrecio2
            // 
            this.lblPrecio2.AutoSize = true;
            this.lblPrecio2.Location = new System.Drawing.Point(48, 127);
            this.lblPrecio2.Name = "lblPrecio2";
            this.lblPrecio2.Size = new System.Drawing.Size(66, 22);
            this.lblPrecio2.TabIndex = 1;
            this.lblPrecio2.Text = "Precio:";
            // 
            // lblNombreZapato2
            // 
            this.lblNombreZapato2.AutoSize = true;
            this.lblNombreZapato2.Location = new System.Drawing.Point(48, 60);
            this.lblNombreZapato2.Name = "lblNombreZapato2";
            this.lblNombreZapato2.Size = new System.Drawing.Size(175, 22);
            this.lblNombreZapato2.TabIndex = 0;
            this.lblNombreZapato2.Text = "Nombre del Zapato:";
            // 
            // frmMantenimientoZapatos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 704);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmMantenimientoZapatos";
            this.Text = "frmMantenimientoZapatos";
            this.Load += new System.EventHandler(this.frmMantenimientoZapatos_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.gbProductos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosAlmacen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbImagen)).EndInit();
            this.gbInfoZapato.ResumeLayout(false);
            this.gbInfoZapato.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosAlmacen2)).EndInit();
            this.gbInfoZapato2.ResumeLayout(false);
            this.gbInfoZapato2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox gbInfoZapato;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblFechaRegistro;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblNombreZapato;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.DateTimePicker dtpFechaRegistro;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtNombreZapato;
        private System.Windows.Forms.PictureBox pcbImagen;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAñadirImagen;
        private System.Windows.Forms.GroupBox gbProductos;
        private System.Windows.Forms.DataGridView dgvProductosAlmacen;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvProductosAlmacen2;
        private System.Windows.Forms.GroupBox gbInfoZapato2;
        private System.Windows.Forms.ComboBox cmbCategoria2;
        private System.Windows.Forms.DateTimePicker dtpFechaRegistro2;
        private System.Windows.Forms.TextBox txtPrecio2;
        private System.Windows.Forms.TextBox txtNombreZapato2;
        private System.Windows.Forms.Label lblCategoria2;
        private System.Windows.Forms.Label lblFechaRegistro2;
        private System.Windows.Forms.Label lblPrecio2;
        private System.Windows.Forms.Label lblNombreZapato2;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnActualizarRegistro;
    }
}