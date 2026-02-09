namespace lb2_1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

       

        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            // Проверка
            if (sportPicker.SelectedIndex == -1 ||
                computerPicker.SelectedIndex == -1 ||
                platformPicker.SelectedIndex == -1 ||
                experiencePicker.SelectedIndex == -1)
            {
                await DisplayAlert("Внимание", "Пожалуйста, ответьте на все вопросы!", "OK");
                return;
            }
            
            // Сбор ответов
            string sportAnswer = sportPicker.SelectedItem.ToString();
            string computerAnswer = computerPicker.SelectedItem.ToString();
            string platformAnswer = platformPicker.SelectedItem.ToString();
            string experienceAnswer = experiencePicker.SelectedItem.ToString();
            
            // Формирование результатов
            string results = $"Спасибо за участие в опросе!\n\n" +
                            $"Ваши ответы:\n" +
                            $"1. Спорт: {sportAnswer}\n" +
                            $"2. Компьютер: {computerAnswer}\n" +
                            $"3. Платформа: {platformAnswer}\n" +
                            $"4. Опыт с MAUI: {experienceAnswer}";
            
            // Показ результатов
            resultLabel.Text = results;
            resultLabel.IsVisible = true;
    
            
            await DisplayAlert("Успешно", "Ваши ответы сохранены!", "OK");
        }
    }
}
