namespace IntegracionFacturacion
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtIdFactura = new TextBox();
            txtTotal = new TextBox();
            txtIdCliente = new TextBox();
            cmbTipoVenta = new ComboBox();
            btnGuardar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 62);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 0;
            label1.Text = "ID Factura";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 139);
            label2.Name = "label2";
            label2.Size = new Size(88, 25);
            label2.TabIndex = 1;
            label2.Text = "ID Cliente";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 226);
            label3.Name = "label3";
            label3.Size = new Size(49, 25);
            label3.TabIndex = 2;
            label3.Text = "Total";
            // 
            // txtIdFactura
            // 
            txtIdFactura.Location = new Point(55, 90);
            txtIdFactura.Name = "txtIdFactura";
            txtIdFactura.Size = new Size(150, 31);
            txtIdFactura.TabIndex = 3;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(55, 254);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(150, 31);
            txtTotal.TabIndex = 4;
            // 
            // txtIdCliente
            // 
            txtIdCliente.Location = new Point(55, 167);
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.Size = new Size(150, 31);
            txtIdCliente.TabIndex = 5;
            // 
            // cmbTipoVenta
            // 
            cmbTipoVenta.FormattingEnabled = true;
            cmbTipoVenta.Items.AddRange(new object[] { "CREDITO", "", "CONTADO" });
            cmbTipoVenta.Location = new Point(55, 312);
            cmbTipoVenta.Name = "cmbTipoVenta";
            cmbTipoVenta.Size = new Size(182, 33);
            cmbTipoVenta.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(355, 157);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(215, 69);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar Factura";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGuardar);
            Controls.Add(cmbTipoVenta);
            Controls.Add(txtIdCliente);
            Controls.Add(txtTotal);
            Controls.Add(txtIdFactura);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtIdFactura;
        private TextBox txtTotal;
        private TextBox txtIdCliente;
        private ComboBox cmbTipoVenta;
        private Button btnGuardar;
    }
}
