namespace GnomeSortForms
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
            btn_Ordenar = new Button();
            textBox_ArrOrdenado = new TextBox();
            textBox_ArrOriginal = new TextBox();
            labelOriginal = new Label();
            labelOrdenado = new Label();
            btn_Llenar = new Button();
            SuspendLayout();
            // 
            // btn_Ordenar
            // 
            btn_Ordenar.Location = new Point(219, 262);
            btn_Ordenar.Name = "btn_Ordenar";
            btn_Ordenar.Size = new Size(75, 23);
            btn_Ordenar.TabIndex = 0;
            btn_Ordenar.Text = "Ordenar";
            btn_Ordenar.UseVisualStyleBackColor = true;
            btn_Ordenar.Click += btn_Ordenar_Click;
            // 
            // textBox_ArrOrdenado
            // 
            textBox_ArrOrdenado.Location = new Point(535, 33);
            textBox_ArrOrdenado.Multiline = true;
            textBox_ArrOrdenado.Name = "textBox_ArrOrdenado";
            textBox_ArrOrdenado.Size = new Size(282, 223);
            textBox_ArrOrdenado.TabIndex = 1;
            // 
            // textBox_ArrOriginal
            // 
            textBox_ArrOriginal.Location = new Point(12, 33);
            textBox_ArrOriginal.Multiline = true;
            textBox_ArrOriginal.Name = "textBox_ArrOriginal";
            textBox_ArrOriginal.Size = new Size(282, 223);
            textBox_ArrOriginal.TabIndex = 2;
            // 
            // labelOriginal
            // 
            labelOriginal.AccessibleDescription = "";
            labelOriginal.AccessibleName = "";
            labelOriginal.Location = new Point(87, 7);
            labelOriginal.Name = "labelOriginal";
            labelOriginal.Size = new Size(100, 23);
            labelOriginal.TabIndex = 0;
            labelOriginal.Text = "Arreglo original";
            // 
            // labelOrdenado
            // 
            labelOrdenado.AutoSize = true;
            labelOrdenado.Location = new Point(642, 13);
            labelOrdenado.Name = "labelOrdenado";
            labelOrdenado.Size = new Size(100, 15);
            labelOrdenado.TabIndex = 3;
            labelOrdenado.Text = "Arreglo ordenado";
            // 
            // btn_Llenar
            // 
            btn_Llenar.Location = new Point(12, 262);
            btn_Llenar.Name = "btn_Llenar";
            btn_Llenar.Size = new Size(75, 23);
            btn_Llenar.TabIndex = 4;
            btn_Llenar.Text = "Llenar Arreglo";
            btn_Llenar.UseVisualStyleBackColor = true;
            btn_Llenar.Click += btn_Llenar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 345);
            Controls.Add(btn_Llenar);
            Controls.Add(labelOrdenado);
            Controls.Add(labelOriginal);
            Controls.Add(textBox_ArrOriginal);
            Controls.Add(textBox_ArrOrdenado);
            Controls.Add(btn_Ordenar);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Ordenar;
        private TextBox textBox_ArrOrdenado;
        private TextBox textBox_ArrOriginal;
        private Label labelOriginal;
        private Label labelOrdenado;
        private Button btn_Llenar;
    }
}
