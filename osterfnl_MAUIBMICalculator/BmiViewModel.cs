using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace osterfnl_MAUIBMICalculator;

public class BmiViewModel : INotifyPropertyChanged
{
    private string _selectedGender = string.Empty;
    private double _heightInches = 50.0;
    private double _weightPounds = 90.0;
    private bool _isMaleSelected;
    private bool _isFemaleSelected;

    public event PropertyChangedEventHandler? PropertyChanged;

    public BmiViewModel()
    {
        CalculateBmiCommand = new Command(ExecuteCalculateBmi);
        SelectGenderCommand = new Command<string>(ExecuteSelectGender);
    }

    public ICommand CalculateBmiCommand { get; }
    public ICommand SelectGenderCommand { get; }

    public double HeightInches
    {
        get => _heightInches;
        set
        {
            if (Math.Abs(_heightInches - value) > 0.01)
            {
                _heightInches = Math.Round(value);
                OnPropertyChanged();
            }
        }
    }

    public double WeightPounds
    {
        get => _weightPounds;
        set
        {
            if (Math.Abs(_weightPounds - value) > 0.01)
            {
                _weightPounds = Math.Round(value);
                OnPropertyChanged();
            }
        }
    }

    public bool IsMaleSelected
    {
        get => _isMaleSelected;
        set
        {
            if (_isMaleSelected != value)
            {
                _isMaleSelected = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsFemaleSelected
    {
        get => _isFemaleSelected;
        set
        {
            if (_isFemaleSelected != value)
            {
                _isFemaleSelected = value;
                OnPropertyChanged();
            }
        }
    }

    private void ExecuteSelectGender(string gender)
    {
        _selectedGender = gender;
        IsMaleSelected = gender.Equals("Male", StringComparison.OrdinalIgnoreCase);
        IsFemaleSelected = gender.Equals("Female", StringComparison.OrdinalIgnoreCase);
    }

    private async void ExecuteCalculateBmi()
    {
        if (string.IsNullOrEmpty(_selectedGender))
        {
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please select a gender before calculating.", "OK");
            }
            return;
        }

        if (_heightInches <= 0)
        {
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Height must be greater than 0 inches.", "OK");
            }
            return;
        }

        double bmi = (_weightPounds / Math.Pow(_heightInches, 2)) * 703;
        double roundedBmi = Math.Round(bmi, 1);

        string status = GetHealthStatus(_selectedGender, roundedBmi);
        string recommendations = GetRecommendations(status);

        string message = $"Gender: {_selectedGender}\n" +
                         $"BMI: {roundedBmi}\n" +
                         $"Health Status: {status}\n\n" +
                         $"Recommendations:\n{recommendations}";

        if (Application.Current?.MainPage != null)
        {
            await Application.Current.MainPage.DisplayAlert("Your calculated BMI results are:", message, "Ok");
        }
    }

    private string GetHealthStatus(string gender, double bmi)
    {
        bool isMale = gender.Equals("Male", StringComparison.OrdinalIgnoreCase);

        if (isMale)
        {
            if (bmi < 18.5) return "Underweight";
            if (bmi < 25.0) return "Normal weight";
            if (bmi < 30.0) return "Overweight";
            return "Obese";
        }
        else
        {
            if (bmi < 18.0) return "Underweight";
            if (bmi < 24.0) return "Normal weight";
            if (bmi < 29.0) return "Overweight";
            return "Obese";
        }
    }

    private string GetRecommendations(string status)
    {
        return status switch
        {
            "Underweight" => "-Increase calorie intake with nutrient-rich foods (e.g., nuts, lean protein, whole grains).\n-Incorporate strength training to build muscle mass.\n-Consult a nutritionist if needed.",
            "Normal weight" => "-Maintain a balanced diet with proteins, healthy fats, and fiber.\n-Stay physically active with at least 150 minutes of exercise per week.\n-Keep regular check-ups to monitor overall health.",
            "Overweight" => "-Reduce processed foods and focus on portion control.\n-Engage in regular aerobic exercises (e.g., jogging, swimming) and strength training.\n-Drink plenty of water and track your progress.",
            "Obese" => "-Consult a doctor for personalized guidance.\n-Start with low-impact exercises (e.g., walking, cycling).\n-Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes.\n-Avoid sugary drinks and maintain a consistent sleep schedule.",
            _ => string.Empty
        };
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}