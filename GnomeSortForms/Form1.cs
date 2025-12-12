namespace GnomeSortForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private int[] Array;
        public static void Gnomesort(int[] array)
        {
            int index = 0;
            while (index < array.Length)
            {
                if (index == 0 || array[index] >= array[index - 1])
                {
                    index++;
                }
                else
                {
                    int temp = array[index];
                    array[index] = array[index - 1];
                    array[index - 1] = temp;
                    index--;
                }
            }

        }
        public static int[] GenerarArray()
        {
            Random rnd = new Random();
            int[] Array = new int[rnd.Next(1, 100)];
            for (int i = 0; i < Array.Length; i++)
            {
                Array[i] = rnd.Next(0, 1000);
            }
            return Array;
        }
        public static string MostrarArray(int[] Array)
        {
            string cadenaArray = "";
            for (int i = 0; i < Array.Length; i++)
            {
                cadenaArray = cadenaArray + "[" + Array[i] + "] ";
            }
            return cadenaArray;
        }

        private void btn_Llenar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox_ArrOrdenado.Text))
            {
                textBox_ArrOrdenado.Clear();
            }
            Array = GenerarArray();
            textBox_ArrOriginal.Text = MostrarArray(Array);
        }

        private void btn_Ordenar_Click(object sender, EventArgs e)
        {
            if (Array == null)
            {
                MessageBox.Show("No se puede ordenar un arreglo vacio",
                "Advertencia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            Gnomesort(Array);
            textBox_ArrOrdenado.Text = MostrarArray(Array);
        }
    }
}
