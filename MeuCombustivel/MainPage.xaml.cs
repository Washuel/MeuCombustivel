namespace MeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {


            try
            {
                string marca = txt_marca.Text;
                string modelo = txt_modelo.Text;

                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);

                string msg = "";

                if (etanol <= (gasolina * 0.7))
                {
                    msg = $"O etanol está compensando para seu {marca} {modelo}.";
                }
                else
                {
                    msg = $"A gasolina está compensando para seu {marca} {modelo}.";
                }

                DisplayAlert("Calculado", msg, "Ok");

            }
            catch (Exception ex)
            {
                DisplayAlert("Ops", ex.Message, "Fechar");
            }

        } // Fecha Método

    } // Fecha Class

} // Fecha Namespace
