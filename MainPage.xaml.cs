namespace AppMeuIMC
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
                double peso = Convert.ToDouble(txt_peso.Text);
                double altura = Convert.ToDouble(txt_altura.Text);

                double imc = peso / (altura * altura);

                string msg = "";
                if (imc <= 18.5)
                {
                    msg = "Baixo peso.";
                }
                else
                {
                    if (imc <= 24.9)
                    {
                        msg = "Peso normal.";
                    }
                    else
                    {
                        if (imc <= 29.9)
                        {
                            msg = "Sobrepeso.";
                        }
                        else
                        {
                            if (imc >= 30)
                            {
                                msg = "Obesidade .";
                            }
                        }
                    }
                }

                DisplayAlert("calculated", msg, "awesome");
            }
            catch (Exception ex)
            {
                DisplayAlert("you fucked up dud", ex.Message, "LEAVE");
            }
        }
    }
}
